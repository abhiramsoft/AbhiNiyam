using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.HR;
using AbhiRam.ERP.Domain.Payroll;
using AbhiRam.ERP.Domain.Projects;
using AbhiRam.ERP.Web.Controllers;

namespace AbhiRam.ERP.Tests;

public class PayCalculatorTests
{
    [Fact] public void Intern_joining_on_the_3rd_of_January_is_paid_29_of_31_days() =>
        Assert.Equal(29, PayCalculator.PayableDays(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 3), null));

    [Fact] public void Intern_joining_on_the_6th_is_paid_26_days() =>
        Assert.Equal(26, PayCalculator.PayableDays(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 6), null));

    [Fact] public void Full_month_is_paid_in_full() => Assert.Equal(10000m, PayCalculator.Gross(10000m, 28, 28, prorate: true));

    [Fact] public void Part_month_is_prorated_by_calendar_days_and_rounded() => Assert.Equal(9355m, PayCalculator.Gross(10000m, 29, 31, prorate: true));

    [Fact] public void Proration_can_be_switched_off() => Assert.Equal(10000m, PayCalculator.Gross(10000m, 26, 31, prorate: false));

    [Fact] public void Nobody_is_paid_before_joining_or_after_leaving()
    {
        Assert.Equal(0, PayCalculator.PayableDays(new DateOnly(2026, 12, 1), new DateOnly(2027, 1, 3), null));
        Assert.Equal(15, PayCalculator.PayableDays(new DateOnly(2027, 6, 1), new DateOnly(2027, 1, 3), new DateOnly(2027, 6, 15)));
    }

    [Fact] public void Statutory_rule_applies_only_when_enabled_and_in_range()
    {
        var pt = new StatutoryRule { Name = "PT", FixedAmount = 200, MinGross = 15000, Enabled = true, EffectiveFrom = new DateOnly(2026, 4, 1) };
        Assert.False(pt.AppliesTo(10000, isIntern: true, new DateOnly(2027, 1, 1)));
        Assert.True(pt.AppliesTo(20000, isIntern: false, new DateOnly(2027, 1, 1)));
        Assert.Equal(200m, pt.Amount(20000));
    }
}

public class TimesheetRuleTests
{
    private static readonly DateOnly Today = new(2027, 1, 20);

    [Fact] public void Week_starts_on_monday() => Assert.Equal(new DateOnly(2027, 1, 4), TimesheetWeek.WeekStartOf(new DateOnly(2027, 1, 10)));
    [Fact] public void Quarter_hours_only() => Assert.Throws<BusinessRuleException>(() => TimesheetRules.Validate(Today, 1.1m, null, Today, 0));
    [Fact] public void No_future_time() => Assert.Throws<BusinessRuleException>(() => TimesheetRules.Validate(Today.AddDays(1), 1, null, Today, 0));
    [Fact] public void No_time_before_joining() => Assert.Throws<BusinessRuleException>(() => TimesheetRules.Validate(new DateOnly(2027, 1, 2), 1, new DateOnly(2027, 1, 3), Today, 0));
    [Fact] public void At_most_24_hours_a_day() => Assert.Throws<BusinessRuleException>(() => TimesheetRules.Validate(Today, 5, null, Today, 20));
    [Fact] public void Valid_entry_passes() => TimesheetRules.Validate(Today, 4.5m, new DateOnly(2027, 1, 3), Today, 0);
}

public class WorkItemTests
{
    [Fact] public void Allowed_move_changes_status_and_stamps_completion()
    {
        var w = new WorkItem { Status = WorkItemStatus.InProgress };
        w.MoveTo(WorkItemStatus.Completed, DateTime.UtcNow);
        Assert.Equal(WorkItemStatus.Completed, w.Status);
        Assert.NotNull(w.CompletedAtUtc);
    }

    [Fact] public void New_task_cannot_jump_to_completed() =>
        Assert.Throws<BusinessRuleException>(() => new WorkItem { Status = WorkItemStatus.New }.MoveTo(WorkItemStatus.Completed, DateTime.UtcNow));
}

public class FinanceRuleTests
{
    private static JournalLine L(decimal dr, decimal cr) => new() { BaseDebit = dr, BaseCredit = cr, Debit = dr, Credit = cr };

    [Fact] public void Balanced_entry_passes() => new JournalEntry { Lines = [L(100, 0), L(0, 100)] }.EnsureBalanced();
    [Fact] public void Unbalanced_entry_fails() => Assert.Throws<BusinessRuleException>(() => new JournalEntry { Lines = [L(100, 0), L(0, 90)] }.EnsureBalanced());
    [Fact] public void Line_with_both_sides_fails() => Assert.Throws<BusinessRuleException>(() => new JournalEntry { Lines = [L(100, 100), L(0, 0)] }.EnsureBalanced());
    [Fact] public void Usd_converts_to_inr_at_given_rate() => Assert.Equal(8350.50m, FxMath.ToBase(100m, "USD", "INR", 83.505m));
    [Fact] public void Foreign_currency_needs_a_rate() => Assert.Throws<BusinessRuleException>(() => FxMath.ToBase(100m, "USD", "INR", 0));
    [Fact] public void Maker_cannot_approve_own_work() => Assert.Throws<BusinessRuleException>(() => MakerChecker.EnsureDifferent("u1", "u1"));
    [Fact] public void Different_checker_may_approve() => MakerChecker.EnsureDifferent("u1", "u2");
}

public class OfferLetterTests
{
    private static OfferLetter Letter() => new()
    {
        CandidateName = "A <b>Candidate</b>", Designation = "Intern", Currency = "INR", Body = OfferLetter.InternTemplate, JoiningDate = new DateOnly(2027, 1, 4), DurationMonths = 6,
        Lines = [new() { Kind = PayLineKind.Earning, Name = "Stipend", MonthlyAmount = 10000 }, new() { Kind = PayLineKind.Deduction, Name = "Professional tax", MonthlyAmount = 200 },
                 new() { Kind = PayLineKind.EmployerContribution, Name = "Employer PF", MonthlyAmount = 500 }],
    };

    [Fact] public void Totals_separate_deductions_and_employer_contributions()
    {
        var l = Letter();
        Assert.Equal(9800m, l.NetMonthly);
        Assert.Equal(126000m, l.AnnualCtc);
    }

    [Fact] public void Rendering_fills_placeholders_and_escapes_html()
    {
        var html = OfferLettersController.Render(Letter(), null);
        Assert.DoesNotContain("{{CandidateName}}", html);
        Assert.Contains("&lt;b&gt;Candidate", html);
        Assert.Contains("9,800.00", html);
        Assert.Contains("<mark>[CompanyName]</mark>", html);
    }
}
