/* =====================================================================================
   Setu: team task plan, 4 Jan to 5 Jul 2027 (version 2, simple startup plan)

   One goal for the whole team for six months:
     understand CareConnect -> find US leads -> win the first US client -> connect CareConnect
     to that client and go live.

   Who does what (one main task per working day, Mon to Fri, Telangana holidays skipped,
   plus one weekly growth task of about 1 hour in the product it is about):
     * Upender (founder)        142 tasks: product, US sales and leads, money, the interns
     * QA manager (2nd founder) 142 tasks: testing, guiding the interns, LinkedIn and demo content
     * Summith (Intern 1)       142 tasks: CareConnect development (4 to 5 hours a day)
     * Sricharan (Intern 2)     141 tasks: CareConnect testing, US lead research, small coding
   All four people also do marketing, learn our products, sell and advertise: every week each
   person gets one growth task (Product, Market, Sales or Advertise) inside the product's own project, for example
   learning VisionCare, LinkedIn posts, finding US leads, a small paid ad test and a free
   online demo session. Marketing is part of every product: CareConnect growth tasks are in CC,
   VisionCare ones in VC and Government AMS ones in AMS. There is no separate marketing project.
   Interns get no Government AMS tasks; the QA manager assigns AMS work to them in the ERP if needed.
   Every task title starts with its type: Learn, Setup, Build, Test, Product, Market, Sales,
   Advertise, Money, Team or Review. CareConnect work goes to project CC; money, team and review
   tasks of the founders go to project OPS. VisionCare and Government AMS
   development is paused until CareConnect has a client.

   WHAT THIS SCRIPT DOES (one transaction, all or nothing)
     1. DELETES every task loaded by an earlier task-plan script (the old 485-task plan, and
        this plan if it was loaded before), and retires the old MKT project if nothing else uses it. Only tasks created by these scripts are touched;
        tasks you typed into the ERP yourself stay. Timesheet hours already logged against
        a deleted task are kept (they stay on the project, just not linked to the task).
     2. INSERTS the new plan above, with task keys starting again from CC-001 / OPS-001 / VC-001 / AMS-001
        (or after the highest key still in use).
   So running it again simply replaces the plan with a fresh copy.

   HOW TO RUN
     1. Finish the ERP setup wizard first (company + Upender's login), and create the QA
        manager as an employee (Employment type: Founder) under HR > Employees.
     2. Check the four names below. Missing interns are created as employees (status Onboarding);
        give them logins later under Administration > Users.
     3. Run the whole script in SSMS / Azure Data Studio against the ERP database.
   ===================================================================================== */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET XACT_ABORT ON;

DECLARE @FounderFirstName nvarchar(100) = N'Upender';
DECLARE @QaFirstName      nvarchar(100) = NULL;        -- first name of the QA manager; NULL = the other founder on file
DECLARE @Intern1FirstName nvarchar(100) = N'Summith';  -- CareConnect development, joins 4 Jan 2027
DECLARE @Intern2FirstName nvarchar(100) = N'Sricharan';-- CareConnect testing and leads, joins 6 Jan 2027
DECLARE @By nvarchar(100) = N'sql:team-task-plan-2027-v3';
DECLARE @Now datetime2 = SYSUTCDATETIME();

IF OBJECT_ID('tempdb..#Plan') IS NOT NULL DROP TABLE #Plan;
CREATE TABLE #Plan (
    Seq int IDENTITY(1,1) PRIMARY KEY, Person varchar(10) NOT NULL, ProjectCode nvarchar(20) NOT NULL,
    Title nvarchar(450) NOT NULL, Description nvarchar(max) NULL, AcceptanceCriteria nvarchar(450) NULL,
    TaskDate date NOT NULL, EstimatedHours decimal(18,4) NOT NULL, Priority int NOT NULL);

INSERT INTO #Plan (Person, ProjectCode, Title, Description, AcceptanceCriteria, TaskDate, EstimatedHours, Priority) VALUES
(N'FOUNDER', N'OPS', N'Team: Welcome Summith and set up logins', N'What to do: Give Summith email, GitHub, ERP logins and the agreement and NDA. Explain the company and CareConnect in plain words.

Done when: Summith has every login and signed papers.

Week 1 · Team · This month: January: understand CareConnect and who our US buyers are', N'Summith has every login and signed papers.', '2027-01-04', 3.0, 2),
(N'INTERN1', N'CC', N'Setup: Day 1: Meet the team and get your logins', N'What to do: Meet Upender and the QA founder. Hear in plain words what we do: CareConnect helps US clinics, labs and health apps send patient data to each other. Get your email, GitHub and ERP logins. Read the working hours and leave rules. Sign the internship agreement and NDA.

Done when: You can log in to email, GitHub and the ERP, the papers are signed, and today''s hours are in your timesheet.

Week 1 · Setup · This month: January: understand CareConnect and who our US buyers are', N'You can log in to email, GitHub and the ERP, the papers are signed, and today''s hours are in your timesheet.', '2027-01-04', 4.5, 2),
(N'QA', N'OPS', N'Team: Run Summith''s first day with Upender', N'What to do: Help with setup and tools. Agree a daily 15-minute check-in time.

Done when: Summith set up and the check-in time fixed.

Week 1 · Team · This month: January: understand CareConnect and who our US buyers are', N'Summith set up and the check-in time fixed.', '2027-01-04', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Teach the team our 3 products', N'What to do: Give a 30-minute talk to the whole team: CareConnect, VisionCare and Government AMS. What each one does, who buys it, why it matters.

Done when: Talk done; everyone has the notes.

Week 1 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Talk done; everyone has the notes.', '2027-01-05', 1.0, 2),
(N'FOUNDER', N'CC', N'Learn: Write CareConnect in one line', N'What to do: Finish this line: "CareConnect helps [who] in the US to [do what] so that [result]." Try 5 versions, pick one with the QA founder.

Done when: One line chosen and pinned in the ERP.

Week 1 · Learn · This month: January: understand CareConnect and who our US buyers are', N'One line chosen and pinned in the ERP.', '2027-01-05', 3.0, 2),
(N'INTERN1', N'CC', N'Product: Write your 30-second CareConnect pitch', N'What to do: Write how you would explain CareConnect to a friend in 30 seconds. Practise it once with the team.

Done when: Pitch written and practised.

Week 1 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Pitch written and practised.', '2027-01-05', 1.0, 2),
(N'INTERN1', N'CC', N'Setup: Install your tools and run a small app', N'What to do: Install Visual Studio, the .NET SDK, SQL Server with SSMS, Git, VS Code and Postman. Make a tiny "Hello" web app and run it. Ask for help if you are stuck for more than 30 minutes.

Done when: The Hello app runs and you sent a screenshot to the QA founder.

Week 1 · Setup · This month: January: understand CareConnect and who our US buyers are', N'The Hello app runs and you sent a screenshot to the QA founder.', '2027-01-05', 3.5, 2),
(N'QA', N'CC', N'Product: Write your 30-second CareConnect pitch', N'What to do: Write how you would explain CareConnect to a stranger in 30 seconds. Say it out loud to Upender.

Done when: Pitch written and practised.

Week 1 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Pitch written and practised.', '2027-01-05', 1.0, 2),
(N'QA', N'CC', N'Learn: Learn CareConnect yourself', N'What to do: Click through every screen. Send a sample message through it. Write what each part does.

Done when: Your own notes saved.

Week 1 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Your own notes saved.', '2027-01-05', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Welcome Sricharan', N'What to do: Same as Summith: logins, papers, a simple intro.

Done when: Sricharan has every login and signed papers.

Week 1 · Team · This month: January: understand CareConnect and who our US buyers are', N'Sricharan has every login and signed papers.', '2027-01-06', 3.0, 2),
(N'INTERN1', N'CC', N'Learn: Why do hospitals need "integration"?', N'What to do: Watch 2 or 3 short videos on healthcare data integration (search "what is HL7", "what is FHIR"). In the US, a clinic, a lab and a hospital all use different software. They must share patient details, lab orders and results. CareConnect is the bridge. Write half a page in your own words.

Done when: Half-page note shared; Upender says it is right.

Week 1 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Half-page note shared; Upender says it is right.', '2027-01-06', 4.5, 2),
(N'INTERN2', N'CC', N'Setup: Day 1: Meet the team and get your logins', N'What to do: Meet Upender, the QA founder and Summith. Hear in plain words what we do: CareConnect helps US clinics, labs and health apps send patient data to each other. Get your email, GitHub and ERP logins. Sign the internship agreement and NDA.

Done when: Logins work and the papers are signed.

Week 1 · Setup · This month: January: understand CareConnect and who our US buyers are', N'Logins work and the papers are signed.', '2027-01-06', 4.5, 2),
(N'QA', N'OPS', N'Team: Run Sricharan''s first day', N'What to do: Same as Summith.

Done when: Sricharan set up.

Week 1 · Team · This month: January: understand CareConnect and who our US buyers are', N'Sricharan set up.', '2027-01-06', 3.0, 2),
(N'FOUNDER', N'CC', N'Learn: Pick our first US buyer type', N'What to do: Choose one starting group (example: small labs that send results to clinics, or health-tech startups that need EHR data). Write why.

Done when: Choice written down, agreed with the QA founder.

Week 1 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Choice written down, agreed with the QA founder.', '2027-01-07', 3.0, 2),
(N'INTERN1', N'CC', N'Learn: Click through CareConnect', N'What to do: Open the CareConnect code or running app with Upender. List every screen and what it is for. Write down every word you do not understand.

Done when: Screen list and a "words I don''t know" list shared.

Week 1 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Screen list and a "words I don''t know" list shared.', '2027-01-07', 4.5, 2),
(N'INTERN2', N'CC', N'Product: Write your 30-second CareConnect pitch', N'What to do: Same as Summith: explain CareConnect in 30 seconds and practise it once.

Done when: Pitch written and practised.

Week 1 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Pitch written and practised.', '2027-01-07', 1.0, 2),
(N'INTERN2', N'CC', N'Setup: Install your tools', N'What to do: Install Visual Studio, the .NET SDK, SQL Server with SSMS, Git, VS Code and Postman. Summith did this on Tuesday and can help.

Done when: Tools installed; a "Hello" app runs.

Week 1 · Setup · This month: January: understand CareConnect and who our US buyers are', N'Tools installed; a "Hello" app runs.', '2027-01-07', 3.5, 2),
(N'QA', N'CC', N'Learn: What does a US buyer expect from quality?', N'What to do: Read about how US healthcare companies check a vendor''s testing (test evidence, sign-off sheets). One page.

Done when: Notes shared.

Week 1 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Notes shared.', '2027-01-07', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Friday: money check and December books', N'What to do: Record December bank entries in the ERP and check cash in hand.

Done when: December books done; cash checked.

Week 1 · Money · This month: January: understand CareConnect and who our US buyers are', N'December books done; cash checked.', '2027-01-08', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show what you learned', N'What to do: Explain to the team in 10 minutes what CareConnect does. Write 3 things you learned and 3 questions.

Done when: Weekly note posted in the ERP.

Week 1 · Review · This month: January: understand CareConnect and who our US buyers are', N'Weekly note posted in the ERP.', '2027-01-08', 4.5, 2),
(N'INTERN2', N'CC', N'Learn: Friday: why do hospitals need integration?', N'What to do: Watch 2 or 3 short videos ("what is HL7", "what is FHIR"). Write half a page in your own words on what CareConnect does. Show the team what you learned this week.

Done when: Half-page note shared and weekly note posted.

Week 1 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Half-page note shared and weekly note posted.', '2027-01-08', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: first weekly review with the interns', N'What to do: 30 minutes: each intern shows the week; you give 1 good point and 1 thing to improve.

Done when: Weekly notes saved.

Week 1 · Review · This month: January: understand CareConnect and who our US buyers are', N'Weekly notes saved.', '2027-01-08', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Make the LinkedIn company page and fix your own profile', N'What to do: Company page with logo, one line and the website link. Update your profile to say what you help US healthcare do.

Done when: Both pages live.

Week 2 · Market · This month: January: understand CareConnect and who our US buyers are', N'Both pages live.', '2027-01-11', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Run CareConnect on your laptop', N'What to do: Get CareConnect building and running with a local database. Write down every problem and how you fixed it. This becomes our setup guide.

Done when: CareConnect runs locally and your setup notes are saved in the repo.

Week 2 · Build · This month: January: understand CareConnect and who our US buyers are', N'CareConnect runs locally and your setup notes are saved in the repo.', '2027-01-11', 4.5, 2),
(N'INTERN2', N'CC', N'Learn: Click through CareConnect', N'What to do: Open CareConnect with Summith. List every screen and what it is for. Write every word you do not understand.

Done when: Screen list and word list shared.

Week 2 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Screen list and word list shared.', '2027-01-11', 4.5, 2),
(N'QA', N'CC', N'Test: Set up the bug list in the ERP', N'What to do: Decide how bugs are logged (title, steps, expected, actual, severity). Show the interns.

Done when: Bug rules shared; first bug logged.

Week 2 · Test · This month: January: understand CareConnect and who our US buyers are', N'Bug rules shared; first bug logged.', '2027-01-11', 3.0, 2),
(N'FOUNDER', N'VC', N'Product: Explain VisionCare to the team', N'What to do: 20 minutes: what VisionCare does, who uses it (eye clinics, optical shops), what is built.

Done when: Talk done.

Week 2 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Talk done.', '2027-01-12', 1.0, 2),
(N'FOUNDER', N'OPS', N'Money: Set up how US clients will pay us', N'What to do: Check with the bank how foreign payments come in (SWIFT, or Wise, Payoneer, Skydo). Compare fees. Pick one.

Done when: One way chosen and the account opened or applied for.

Week 2 · Money · This month: January: understand CareConnect and who our US buyers are', N'One way chosen and the account opened or applied for.', '2027-01-12', 3.0, 3),
(N'INTERN1', N'VC', N'Product: Learn VisionCare and write its 30-second pitch', N'What to do: After Upender''s talk, write a 30-second pitch for VisionCare.

Done when: Pitch written.

Week 2 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Pitch written.', '2027-01-12', 1.0, 2),
(N'INTERN1', N'CC', N'Learn: Read your first HL7 message', N'What to do: An HL7 message is a text block with lines like MSH, PID, PV1. Take 3 sample messages (made-up data) and mark what each part means: who sent it, patient name, date of birth, visit.

Done when: 3 messages explained line by line, shared with Upender.

Week 2 · Learn · This month: January: understand CareConnect and who our US buyers are', N'3 messages explained line by line, shared with Upender.', '2027-01-12', 3.5, 2),
(N'INTERN2', N'VC', N'Product: Learn VisionCare and write its 30-second pitch', N'What to do: After Upender''s talk, write a 30-second pitch for VisionCare.

Done when: Pitch written.

Week 2 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Pitch written.', '2027-01-12', 1.0, 2),
(N'INTERN2', N'CC', N'Learn: Read your first HL7 message', N'What to do: Take 3 made-up sample messages and mark what each line means.

Done when: 3 messages explained, shared with Upender.

Week 2 · Learn · This month: January: understand CareConnect and who our US buyers are', N'3 messages explained, shared with Upender.', '2027-01-12', 3.5, 2),
(N'QA', N'VC', N'Product: Learn VisionCare and write its 30-second pitch', N'What to do: Listen to Upender''s talk and write a 30-second pitch for VisionCare.

Done when: Pitch written.

Week 2 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Pitch written.', '2027-01-12', 1.0, 2),
(N'QA', N'CC', N'Learn: Learn HL7 and FHIR basics alongside the interns', N'What to do: Same videos and samples. You need this to test well.

Done when: You can read a simple HL7 message.

Week 2 · Learn · This month: January: understand CareConnect and who our US buyers are', N'You can read a simple HL7 message.', '2027-01-12', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Short week: founders'' check-in', N'What to do: 30 minutes with the QA founder: what went well, what to change.

Done when: Notes saved.

Week 2 · Review · This month: January: understand CareConnect and who our US buyers are', N'Notes saved.', '2027-01-13', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Short week: show and tell', N'What to do: Show your setup notes and the explained messages.

Done when: Weekly note posted.

Week 2 · Review · This month: January: understand CareConnect and who our US buyers are', N'Weekly note posted.', '2027-01-13', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Short week: show and tell', N'What to do: Show what you learned.

Done when: Weekly note posted.

Week 2 · Review · This month: January: understand CareConnect and who our US buyers are', N'Weekly note posted.', '2027-01-13', 4.5, 2),
(N'QA', N'OPS', N'Review: Short week: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 2 · Review · This month: January: understand CareConnect and who our US buyers are', N'Notes saved.', '2027-01-13', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: File the LUT for export of services on the GST portal', N'What to do: Selling to US clients is "export of services". With an LUT you do not charge GST on those invoices. File it (a tax helper can do it for a small fee).

Done when: LUT filed and acknowledgement saved.

Week 3 · Money · This month: January: understand CareConnect and who our US buyers are', N'LUT filed and acknowledgement saved.', '2027-01-18', 3.0, 3),
(N'INTERN1', N'CC', N'Learn: Git the way our team uses it', N'What to do: Practise branch, commit, push, pull request and answering review comments in a practice repo.

Done when: One practice pull request merged.

Week 3 · Learn · This month: January: understand CareConnect and who our US buyers are', N'One practice pull request merged.', '2027-01-18', 4.5, 2),
(N'INTERN2', N'CC', N'Learn: Your role: testing and finding leads', N'What to do: Sit with both founders. You will test CareConnect and help find US leads, plus some coding. Agree how you will log bugs and leads in the ERP.

Done when: You know where bugs and leads go in the ERP.

Week 3 · Learn · This month: January: understand CareConnect and who our US buyers are', N'You know where bugs and leads go in the ERP.', '2027-01-18', 4.5, 2),
(N'QA', N'CC', N'Test: Write the first CareConnect test checklist', N'What to do: 15 checks for receiving, viewing and sending a message.

Done when: Checklist saved.

Week 3 · Test · This month: January: understand CareConnect and who our US buyers are', N'Checklist saved.', '2027-01-18', 3.0, 2),
(N'FOUNDER', N'AMS', N'Product: Explain Government AMS to the team', N'What to do: 20 minutes: what AMS does (government asset and advertisement management), who buys it, how government buying works (GeM, tenders).

Done when: Talk done.

Week 3 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Talk done.', '2027-01-19', 1.0, 2),
(N'FOUNDER', N'CC', N'Market: Website: one simple page for CareConnect', N'What to do: One page: problem, what CareConnect does, 3 screenshots, "Book a call" button. Keep it simple; better live than perfect.

Done when: Page live.

Week 3 · Market · This month: January: understand CareConnect and who our US buyers are', N'Page live.', '2027-01-19', 3.0, 2),
(N'INTERN1', N'CC', N'Market: Find 3 CareConnect competitors and how they sell', N'What to do: Find 3 companies that sell HL7/FHIR integration to US clinics. Note their price (if shown), who they target and one thing we do better.

Done when: 3 competitors noted in a shared doc.

Week 3 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'3 competitors noted in a shared doc.', '2027-01-19', 1.0, 2),
(N'INTERN1', N'CC', N'Learn: FHIR in one day', N'What to do: FHIR is the newer, web-style way to share health data (JSON). Use Postman to read a Patient and an Observation from a free public FHIR test server.

Done when: Postman collection with 5 working requests shared.

Week 3 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Postman collection with 5 working requests shared.', '2027-01-19', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Find 3 CareConnect competitors and how they sell', N'What to do: Find 3 companies that sell HL7/FHIR integration to US clinics. Note their price (if shown), who they target and one thing we do better.

Done when: 3 competitors noted in a shared doc.

Week 3 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'3 competitors noted in a shared doc.', '2027-01-19', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Testing basics', N'What to do: Learn the basics: test case, expected vs actual, steps to repeat, severity. Write 10 test cases for receiving a message.

Done when: 10 test cases saved.

Week 3 · Test · This month: January: understand CareConnect and who our US buyers are', N'10 test cases saved.', '2027-01-19', 3.5, 2),
(N'QA', N'AMS', N'Product: Learn Government AMS and write its 30-second pitch', N'What to do: Write a 30-second pitch for AMS.

Done when: Pitch written.

Week 3 · Product · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Pitch written.', '2027-01-19', 1.0, 2),
(N'QA', N'CC', N'Market: Plan our LinkedIn posts', N'What to do: A simple plan: 1 post a week for 3 months, with topics.

Done when: Topic list agreed with Upender.

Week 3 · Market · This month: January: understand CareConnect and who our US buyers are', N'Topic list agreed with Upender.', '2027-01-19', 3.0, 2),
(N'FOUNDER', N'CC', N'Learn: Learn how US healthcare buys software', N'What to do: Read about how small US labs and clinics choose vendors, what they ask (HIPAA, BAA, security questions). One page of notes.

Done when: Notes shared with the team.

Week 3 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Notes shared with the team.', '2027-01-20', 3.0, 2),
(N'INTERN1', N'CC', N'Learn: Follow one message through CareConnect', N'What to do: Send a sample HL7 message into CareConnect and follow it: where it is received, stored, changed and sent out. Draw the path.

Done when: A simple drawing of the message path shared with Upender.

Week 3 · Learn · This month: January: understand CareConnect and who our US buyers are', N'A simple drawing of the message path shared with Upender.', '2027-01-20', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Try to break CareConnect', N'What to do: Send odd messages: missing fields, wrong dates, very long names, empty message. Log each problem with steps.

Done when: Problems logged as bugs in the ERP.

Week 3 · Test · This month: January: understand CareConnect and who our US buyers are', N'Problems logged as bugs in the ERP.', '2027-01-20', 4.5, 2),
(N'QA', N'CC', N'Test: Set up a clean test environment', N'What to do: A separate database and copy of CareConnect only for testing.

Done when: Test environment ready.

Week 3 · Test · This month: January: understand CareConnect and who our US buyers are', N'Test environment ready.', '2027-01-20', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Book a calendar link for US calls', N'What to do: Make a free calendar link with slots in US mornings (our evening, about 7:30 to 10:30 pm IST).

Done when: Link on the website and LinkedIn.

Week 3 · Sales · This month: January: understand CareConnect and who our US buyers are', N'Link on the website and LinkedIn.', '2027-01-21', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Your first small fix', N'What to do: Take a small task from the QA founder (a label, a validation message, a log line). Fix it on a branch and open a pull request.

Done when: First real pull request merged.

Week 3 · Build · This month: January: understand CareConnect and who our US buyers are', N'First real pull request merged.', '2027-01-21', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Who would buy CareConnect in the US?', N'What to do: With Upender, list 5 kinds of buyers: small labs, imaging centres, clinics, telehealth apps, health-tech startups. For each: what data they need to share.

Done when: One-page buyer list shared.

Week 3 · Market · This month: January: understand CareConnect and who our US buyers are', N'One-page buyer list shared.', '2027-01-21', 4.5, 2),
(N'QA', N'OPS', N'Team: Check Sricharan''s first bugs', N'What to do: Review the bugs logged; teach how to write them better.

Done when: Feedback given.

Week 3 · Team · This month: January: understand CareConnect and who our US buyers are', N'Feedback given.', '2027-01-21', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Friday: weekly money check', N'What to do: Record bank entries; check spend against ₹35,000 a month.

Done when: Books up to date.

Week 3 · Money · This month: January: understand CareConnect and who our US buyers are', N'Books up to date.', '2027-01-22', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show the message path drawing and your first fix.

Done when: Weekly note posted.

Week 3 · Review · This month: January: understand CareConnect and who our US buyers are', N'Weekly note posted.', '2027-01-22', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Show your bugs and buyer list.

Done when: Weekly note posted.

Week 3 · Review · This month: January: understand CareConnect and who our US buyers are', N'Weekly note posted.', '2027-01-22', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 3 · Review · This month: January: understand CareConnect and who our US buyers are', N'Notes saved.', '2027-01-22', 3.0, 2),
(N'FOUNDER', N'CC', N'Learn: Make a simple security and HIPAA sheet for buyers', N'What to do: One page: how we keep data safe, where it is stored, who can see it, that we sign a BAA.

Done when: Sheet ready to send to leads.

Week 4 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Sheet ready to send to leads.', '2027-01-25', 3.0, 2),
(N'INTERN1', N'CC', N'Learn: Words list: healthcare integration glossary', N'What to do: Make a glossary of 30 words with one simple line each: HL7, FHIR, ADT, ORU, ORM, ACK, MLLP, EHR, EMR, LIS, PHI, HIPAA and so on.

Done when: Glossary saved in the shared folder for the whole team.

Week 4 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Glossary saved in the shared folder for the whole team.', '2027-01-25', 4.5, 2),
(N'INTERN2', N'CC', N'Learn: Healthcare integration glossary (with Summith)', N'What to do: Add 15 words to the team glossary, focusing on business words: EHR, LIS, RIS, PHI, HIPAA, BAA, interface, go-live.

Done when: Glossary updated.

Week 4 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Glossary updated.', '2027-01-25', 4.5, 2),
(N'QA', N'CC', N'Market: Help Upender with the website page', N'What to do: Screenshots, simple words, check it on a phone.

Done when: Page checked and fixed.

Week 4 · Market · This month: January: understand CareConnect and who our US buyers are', N'Page checked and fixed.', '2027-01-25', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Fix your LinkedIn profile for US healthcare buyers', N'What to do: Headline that says what we help with, a clear photo, company page linked, a short "about".

Done when: Profile updated.

Week 4 · Market · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Profile updated.', '2027-01-27', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Write the first outreach messages', N'What to do: 3 short LinkedIn messages and 1 email. Friendly, about their problem, no hard selling.

Done when: Messages ready, saved in the shared folder.

Week 4 · Sales · This month: January: understand CareConnect and who our US buyers are', N'Messages ready, saved in the shared folder.', '2027-01-27', 3.0, 3),
(N'INTERN1', N'CC', N'Market: Make or fix your LinkedIn profile', N'What to do: Add your internship, a photo, and follow the company page.

Done when: Profile updated.

Week 4 · Market · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Profile updated.', '2027-01-27', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Fix 2 bugs from the bug list', N'What to do: Pick 2 bugs the QA founder or Sricharan logged. Fix and test them.

Done when: 2 pull requests merged; bugs closed in the ERP.

Week 4 · Build · This month: January: understand CareConnect and who our US buyers are', N'2 pull requests merged; bugs closed in the ERP.', '2027-01-27', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Make or fix your LinkedIn profile', N'What to do: Add your internship, a photo, and follow the company page.

Done when: Profile updated.

Week 4 · Market · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Profile updated.', '2027-01-27', 1.0, 2),
(N'INTERN2', N'CC', N'Market: Find 25 US leads', N'What to do: Use LinkedIn and Google to find 25 small US labs, clinics or health-tech startups. Note name, website, city, size, the person to contact and why they may need us.

Done when: 25 leads entered in the ERP CRM.

Week 4 · Market · This month: January: understand CareConnect and who our US buyers are', N'25 leads entered in the ERP CRM.', '2027-01-27', 3.5, 2),
(N'QA', N'CC', N'Market: Fix your LinkedIn profile', N'What to do: Headline with your role at Abhi Ram Software Solutions, photo, company page linked.

Done when: Profile updated.

Week 4 · Market · Weekly growth task (about 1 hour) · This month: January: understand CareConnect and who our US buyers are', N'Profile updated.', '2027-01-27', 1.0, 2),
(N'QA', N'CC', N'Test: Test the website and calendar link', N'What to do: Book a test call; check forms work.

Done when: All links and forms work.

Week 4 · Test · This month: January: understand CareConnect and who our US buyers are', N'All links and forms work.', '2027-01-27', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Check Sricharan''s first 25 leads', N'What to do: Are they the right buyer type? Pick the 10 best to contact first.

Done when: Top 10 marked in the CRM.

Week 4 · Sales · This month: January: understand CareConnect and who our US buyers are', N'Top 10 marked in the CRM.', '2027-01-28', 3.0, 3),
(N'INTERN1', N'CC', N'Learn: Learn what US clients worry about: HIPAA in simple words', N'What to do: Read a beginner guide to HIPAA. Write 10 do and don''t rules for our team (example: never use real patient data on laptops).

Done when: 10 rules shared and agreed with Upender.

Week 4 · Learn · This month: January: understand CareConnect and who our US buyers are', N'10 rules shared and agreed with Upender.', '2027-01-28', 4.5, 2),
(N'INTERN2', N'CC', N'Learn: HIPAA in simple words', N'What to do: Read a beginner guide. Note what a BAA is and why US clients ask for it.

Done when: Short note shared with Upender.

Week 4 · Learn · This month: January: understand CareConnect and who our US buyers are', N'Short note shared with Upender.', '2027-01-28', 4.5, 2),
(N'QA', N'CC', N'Test: Log every open problem from month 1', N'What to do: Go through notes and make sure every known problem is a bug in the ERP with an owner.

Done when: Bug list complete.

Week 4 · Test · This month: January: understand CareConnect and who our US buyers are', N'Bug list complete.', '2027-01-28', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Month 1 reviews with both interns', N'What to do: 20 minutes each: what they learned, what was hard, what to change.

Done when: Notes saved in the ERP.

Week 4 · Team · This month: January: understand CareConnect and who our US buyers are', N'Notes saved in the ERP.', '2027-01-29', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Month 1 review: explain CareConnect without notes', N'What to do: Explain CareConnect end to end to both founders in 15 minutes. Talk about what was hard.

Done when: Month 1 review notes saved in the ERP.

Week 4 · Review · This month: January: understand CareConnect and who our US buyers are', N'Month 1 review notes saved in the ERP.', '2027-01-29', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Month 1 review', N'What to do: Explain CareConnect and our buyers to both founders without notes.

Done when: Month 1 review notes saved.

Week 4 · Review · This month: January: understand CareConnect and who our US buyers are', N'Month 1 review notes saved.', '2027-01-29', 4.5, 2),
(N'QA', N'OPS', N'Team: Month 1 reviews with both interns (with Upender)', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 4 · Team · This month: January: understand CareConnect and who our US buyers are', N'Notes saved.', '2027-01-29', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Pay January stipends and file the GST return', N'What to do: Pay both interns ₹10,000 by the 5th and record it in the ERP. File the GST return (nil if no sales) with the tax helper.

Done when: Stipends paid and recorded; GST filed.

Week 5 · Money · This month: February: make the demo and start finding US leads', N'Stipends paid and recorded; GST filed.', '2027-02-01', 3.0, 3),
(N'INTERN1', N'CC', N'Learn: Agree the demo with Upender', N'What to do: We need a demo for US leads by March. Agree the demo story: a lab sends results (HL7), CareConnect turns them into FHIR and sends them to a clinic app. List what works and what is missing.

Done when: Missing pieces added as tasks in the ERP.

Week 5 · Learn · This month: February: make the demo and start finding US leads', N'Missing pieces added as tasks in the ERP.', '2027-02-01', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Make a test plan for the demo', N'What to do: List every step of the demo story and what should happen.

Done when: Demo test plan saved.

Week 5 · Test · This month: February: make the demo and start finding US leads', N'Demo test plan saved.', '2027-02-01', 4.5, 2),
(N'QA', N'CC', N'Test: Review the demo task list', N'What to do: Add "done when" to every demo task.

Done when: Every demo task has a clear done line.

Week 5 · Test · This month: February: make the demo and start finding US leads', N'Every demo task has a clear done line.', '2027-02-01', 3.0, 2),
(N'FOUNDER', N'CC', N'Advertise: Decide our look and words', N'What to do: One page: logo, 2 colours, one line, and 5 words we always use. Share with everyone.

Done when: Brand page shared.

Week 5 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Brand page shared.', '2027-02-02', 1.0, 2),
(N'FOUNDER', N'CC', N'Product: Agree the demo story with Summith', N'What to do: Demo: a lab sends results (HL7), CareConnect turns them into FHIR and sends them to a clinic app. List what''s missing.

Done when: Demo task list in the ERP.

Week 5 · Product · This month: February: make the demo and start finding US leads', N'Demo task list in the ERP.', '2027-02-02', 3.0, 2),
(N'INTERN1', N'CC', N'Advertise: Share the company page with your network', N'What to do: Invite 30 friends, classmates and teachers to follow the company page.

Done when: 30 invites sent.

Week 5 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'30 invites sent.', '2027-02-02', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Demo piece 1: receive an HL7 message and show it nicely', N'What to do: A screen that shows the received message as a readable table, not raw text.

Done when: Works with 5 sample messages; merged.

Week 5 · Build · This month: February: make the demo and start finding US leads', N'Works with 5 sample messages; merged.', '2027-02-02', 3.5, 2),
(N'INTERN2', N'CC', N'Advertise: Share the company page with your network', N'What to do: Invite 30 friends, classmates and teachers to follow the company page.

Done when: 30 invites sent.

Week 5 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'30 invites sent.', '2027-02-02', 1.0, 2),
(N'INTERN2', N'CC', N'Market: Find 25 more US leads', N'What to do: Focus on one type (example: small labs in Texas). Same details as before.

Done when: 50 leads total in the CRM.

Week 5 · Market · This month: February: make the demo and start finding US leads', N'50 leads total in the CRM.', '2027-02-02', 3.5, 2),
(N'QA', N'CC', N'Advertise: Make 3 post templates in Canva', N'What to do: Simple templates with our logo and colours for tips, product screens and news.

Done when: 3 templates ready.

Week 5 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'3 templates ready.', '2027-02-02', 1.0, 2),
(N'QA', N'CC', N'Market: Make the first LinkedIn post graphic', N'What to do: Simple image with our one line. Free tools (Canva) are fine.

Done when: Graphic ready.

Week 5 · Market · This month: February: make the demo and start finding US leads', N'Graphic ready.', '2027-02-02', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Send 10 LinkedIn connection requests to leads', N'What to do: Use Sricharan''s lead list. Personal note, no selling.

Done when: 10 sent; logged in the CRM.

Week 5 · Sales · This month: February: make the demo and start finding US leads', N'10 sent; logged in the CRM.', '2027-02-03', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Demo piece 2: send back an ACK', N'What to do: When a message arrives, CareConnect replies "got it" (ACK) or "error" with a reason.

Done when: ACK and error replies work; merged.

Week 5 · Build · This month: February: make the demo and start finding US leads', N'ACK and error replies work; merged.', '2027-02-03', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Small coding task: sample message tool', N'What to do: Write a small tool or script that sends a folder of sample messages to CareConnect.

Done when: Tool saved in the repo; Summith can use it.

Week 5 · Build · This month: February: make the demo and start finding US leads', N'Tool saved in the repo; Summith can use it.', '2027-02-03', 4.5, 2),
(N'QA', N'CC', N'Test: Test Summith''s demo pieces', N'What to do: Run them; log bugs.

Done when: Bugs logged.

Week 5 · Test · This month: February: make the demo and start finding US leads', N'Bugs logged.', '2027-02-03', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Write your first LinkedIn post', N'What to do: Simple post: why healthcare data still moves by fax and files, and what we are building.

Done when: Post published.

Week 5 · Market · This month: February: make the demo and start finding US leads', N'Post published.', '2027-02-04', 3.0, 2),
(N'INTERN1', N'CC', N'Test: Make a set of 20 sample messages', N'What to do: Make 20 made-up HL7 messages (patients, visits, lab results), including 5 with mistakes on purpose.

Done when: Sample set saved in the repo for testing and demos.

Week 5 · Test · This month: February: make the demo and start finding US leads', N'Sample set saved in the repo for testing and demos.', '2027-02-04', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test Summith''s new screens', N'What to do: Test the message view and ACK replies. Log problems.

Done when: Bugs logged.

Week 5 · Test · This month: February: make the demo and start finding US leads', N'Bugs logged.', '2027-02-04', 4.5, 2),
(N'QA', N'OPS', N'Team: Check Sricharan''s lead list quality', N'What to do: Are the leads real and the right type? Give feedback.

Done when: Feedback given.

Week 5 · Team · This month: February: make the demo and start finding US leads', N'Feedback given.', '2027-02-04', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: lead review', N'What to do: Look at the CRM: who replied, who to follow up.

Done when: Next steps noted for each lead.

Week 5 · Sales · This month: February: make the demo and start finding US leads', N'Next steps noted for each lead.', '2027-02-05', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: demo what works', N'What to do: Show the demo pieces.

Done when: Weekly note posted.

Week 5 · Review · This month: February: make the demo and start finding US leads', N'Weekly note posted.', '2027-02-05', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Show the test plan and leads.

Done when: Weekly note posted.

Week 5 · Review · This month: February: make the demo and start finding US leads', N'Weekly note posted.', '2027-02-05', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 5 · Review · This month: February: make the demo and start finding US leads', N'Notes saved.', '2027-02-05', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Make a free Upwork profile for integration work', N'What to do: Many US healthcare companies hire HL7 and FHIR help on Upwork. Set up a profile for the company with CareConnect as proof.

Done when: Profile live.

Week 6 · Sales · This month: February: make the demo and start finding US leads', N'Profile live.', '2027-02-08', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Demo piece 3: HL7 patient to FHIR Patient', N'What to do: Turn the PID part of an HL7 message into a FHIR Patient (name, birth date, gender, phone, address).

Done when: Output checked on a FHIR validator; merged.

Week 6 · Build · This month: February: make the demo and start finding US leads', N'Output checked on a FHIR validator; merged.', '2027-02-08', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test HL7 to FHIR conversion', N'What to do: Check each converted field against the sample message. Use a free FHIR validator.

Done when: Results sheet shared; bugs logged.

Week 6 · Test · This month: February: make the demo and start finding US leads', N'Results sheet shared; bugs logged.', '2027-02-08', 4.5, 2),
(N'QA', N'CC', N'Test: Test HL7 to FHIR conversion with Sricharan', N'What to do: Field by field check.

Done when: Results sheet; bugs logged.

Week 6 · Test · This month: February: make the demo and start finding US leads', N'Results sheet; bugs logged.', '2027-02-08', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Write a LinkedIn post: why we started', N'What to do: A short honest post on why we started the company.

Done when: Post published.

Week 6 · Market · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Post published.', '2027-02-09', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Send 10 more LinkedIn requests', N'What to do: Same as last week.

Done when: 10 sent; logged.

Week 6 · Sales · This month: February: make the demo and start finding US leads', N'10 sent; logged.', '2027-02-09', 3.0, 3),
(N'INTERN1', N'CC', N'Market: Write a LinkedIn post: my first month as an intern', N'What to do: What you learned about healthcare data. Upender checks before posting.

Done when: Post published.

Week 6 · Market · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Post published.', '2027-02-09', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Demo piece 4: lab result to FHIR Observation', N'What to do: Turn a lab result (ORU message) into FHIR Observations with value and unit.

Done when: Works with 5 sample results; merged.

Week 6 · Build · This month: February: make the demo and start finding US leads', N'Works with 5 sample results; merged.', '2027-02-09', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Write a LinkedIn post: my first month as an intern', N'What to do: What you learned about testing and US healthcare. Upender checks before posting.

Done when: Post published.

Week 6 · Market · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Post published.', '2027-02-09', 1.0, 2),
(N'INTERN2', N'CC', N'Market: Study 5 competitors', N'What to do: Find 5 integration products (example: Mirth Connect, Redox, Health Gorilla and others). Note price if shown, who they sell to, what they do well.

Done when: Comparison table shared.

Week 6 · Market · This month: February: make the demo and start finding US leads', N'Comparison table shared.', '2027-02-09', 3.5, 2),
(N'QA', N'CC', N'Market: Write a LinkedIn post: how we test', N'What to do: A short post on how a small team checks quality.

Done when: Post published.

Week 6 · Market · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Post published.', '2027-02-09', 1.0, 2),
(N'QA', N'CC', N'Market: Write the second LinkedIn post with Upender', N'What to do: Plain words, one idea.

Done when: Post ready.

Week 6 · Market · This month: February: make the demo and start finding US leads', N'Post ready.', '2027-02-09', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Review Summith''s HL7 to FHIR code', N'What to do: Review pull requests; explain one thing to learn.

Done when: Reviews done.

Week 6 · Product · This month: February: make the demo and start finding US leads', N'Reviews done.', '2027-02-10', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Send the FHIR result to a test server', N'What to do: Post the converted data to a free public FHIR test server and show it came through.

Done when: End-to-end works once on screen; merged.

Week 6 · Build · This month: February: make the demo and start finding US leads', N'End-to-end works once on screen; merged.', '2027-02-10', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Find 25 more US leads', N'What to do: Same details. Mark the 10 best ones.

Done when: 75 leads in the CRM; top 10 marked.

Week 6 · Market · This month: February: make the demo and start finding US leads', N'75 leads in the CRM; top 10 marked.', '2027-02-10', 4.5, 2),
(N'QA', N'CC', N'Test: Bad message tests', N'What to do: Make sure broken messages give clear errors.

Done when: Results logged.

Week 6 · Test · This month: February: make the demo and start finding US leads', N'Results logged.', '2027-02-10', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Second LinkedIn post', N'What to do: Share one thing we learned about HL7 or FHIR, in plain words.

Done when: Post published.

Week 6 · Market · This month: February: make the demo and start finding US leads', N'Post published.', '2027-02-11', 3.0, 2),
(N'INTERN1', N'CC', N'Test: Test the conversion with the bad messages', N'What to do: Run the 5 broken messages. CareConnect must show a clear error, not crash.

Done when: No crashes; problems logged.

Week 6 · Test · This month: February: make the demo and start finding US leads', N'No crashes; problems logged.', '2027-02-11', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Re-test fixed bugs', N'What to do: Check bugs marked fixed are really fixed.

Done when: Bugs closed or reopened with notes.

Week 6 · Test · This month: February: make the demo and start finding US leads', N'Bugs closed or reopened with notes.', '2027-02-11', 4.5, 2),
(N'QA', N'OPS', N'Team: One-on-one with each intern', N'What to do: 15 minutes each: how is it going, any blockers?

Done when: Notes saved.

Week 6 · Team · This month: February: make the demo and start finding US leads', N'Notes saved.', '2027-02-11', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: lead review', N'What to do: Update every lead in the CRM.

Done when: CRM up to date.

Week 6 · Sales · This month: February: make the demo and start finding US leads', N'CRM up to date.', '2027-02-12', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show HL7 in, FHIR out.

Done when: Weekly note posted.

Week 6 · Review · This month: February: make the demo and start finding US leads', N'Weekly note posted.', '2027-02-12', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Show the competitor table.

Done when: Weekly note posted.

Week 6 · Review · This month: February: make the demo and start finding US leads', N'Weekly note posted.', '2027-02-12', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 6 · Review · This month: February: make the demo and start finding US leads', N'Notes saved.', '2027-02-12', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Apply to 5 Upwork integration jobs', N'What to do: Use Sricharan''s job list. Short, specific proposals.

Done when: 5 proposals sent.

Week 7 · Sales · This month: February: make the demo and start finding US leads', N'5 proposals sent.', '2027-02-15', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Message dashboard: received, done, failed', N'What to do: One screen with counts for today: received, sent, failed, and a list of failed ones with the reason.

Done when: Dashboard shows correct counts; merged.

Week 7 · Build · This month: February: make the demo and start finding US leads', N'Dashboard shows correct counts; merged.', '2027-02-15', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test the dashboard and resend', N'What to do: Check counts are right and resend works.

Done when: Bugs logged.

Week 7 · Test · This month: February: make the demo and start finding US leads', N'Bugs logged.', '2027-02-15', 4.5, 2),
(N'QA', N'CC', N'Market: Make the one-page CareConnect sheet', N'What to do: With Sricharan: what it does, who it is for, screenshots, contact.

Done when: PDF ready.

Week 7 · Market · This month: February: make the demo and start finding US leads', N'PDF ready.', '2027-02-15', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Find 10 US leads yourself', N'What to do: Small labs, clinics or health-tech startups. Add them to the CRM.

Done when: 10 leads in the CRM.

Week 7 · Sales · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'10 leads in the CRM.', '2027-02-16', 1.0, 3),
(N'FOUNDER', N'CC', N'Sales: Send 10 more LinkedIn requests and follow up replies', N'What to do: Reply within a day to anyone who responds.

Done when: 10 sent; replies answered.

Week 7 · Sales · This month: February: make the demo and start finding US leads', N'10 sent; replies answered.', '2027-02-16', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: Find 10 US leads', N'What to do: Search LinkedIn and Google. Add them to the CRM with the reason they may need us.

Done when: 10 leads in the CRM.

Week 7 · Sales · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'10 leads in the CRM.', '2027-02-16', 1.0, 3),
(N'INTERN1', N'CC', N'Build: Resend a failed message', N'What to do: Button to fix and resend a failed message, with a note of who did it.

Done when: Resend works and is recorded; merged.

Week 7 · Build · This month: February: make the demo and start finding US leads', N'Resend works and is recorded; merged.', '2027-02-16', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Find 10 US leads in a new area', N'What to do: A type of buyer nobody has tried yet.

Done when: 10 leads in the CRM.

Week 7 · Sales · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'10 leads in the CRM.', '2027-02-16', 1.0, 3),
(N'INTERN2', N'CC', N'Market: Write simple LinkedIn messages for leads', N'What to do: With the QA founder, write 3 short, friendly connect messages. No hard selling.

Done when: 3 message drafts approved by Upender.

Week 7 · Market · This month: February: make the demo and start finding US leads', N'3 message drafts approved by Upender.', '2027-02-16', 3.5, 2),
(N'QA', N'CC', N'Sales: Find 10 US leads', N'What to do: Same as Upender. Add to the CRM.

Done when: 10 leads in the CRM.

Week 7 · Sales · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'10 leads in the CRM.', '2027-02-16', 1.0, 3),
(N'QA', N'CC', N'Test: Test the dashboard and resend', N'What to do: Log bugs.

Done when: Bugs logged.

Week 7 · Test · This month: February: make the demo and start finding US leads', N'Bugs logged.', '2027-02-16', 3.0, 2),
(N'FOUNDER', N'CC', N'Learn: Practise a 15-minute discovery call', N'What to do: Write 8 questions to ask a lead about their data problem (what systems, what is painful, who decides, budget). Practise with the QA founder.

Done when: Question list ready; practised once.

Week 7 · Learn · This month: February: make the demo and start finding US leads', N'Question list ready; practised once.', '2027-02-17', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Simple login with roles', N'What to do: Admin can change settings; Viewer can only look.

Done when: Roles work; merged.

Week 7 · Build · This month: February: make the demo and start finding US leads', N'Roles work; merged.', '2027-02-17', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Small coding task: fix 1 or 2 easy bugs', N'What to do: Pick easy bugs and fix them with Summith''s help.

Done when: Fixes merged.

Week 7 · Build · This month: February: make the demo and start finding US leads', N'Fixes merged.', '2027-02-17', 4.5, 2),
(N'QA', N'CC', N'Learn: Learn to run a demo', N'What to do: Practise the demo story yourself so either founder can demo.

Done when: You can run the demo alone.

Week 7 · Learn · This month: February: make the demo and start finding US leads', N'You can run the demo alone.', '2027-02-17', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Third LinkedIn post', N'What to do: A short screen video of the demo in progress.

Done when: Post published.

Week 7 · Market · This month: February: make the demo and start finding US leads', N'Post published.', '2027-02-18', 3.0, 2),
(N'INTERN1', N'CC', N'Test: Fix bugs found by Sricharan this week', N'What to do: Clear the bugs Sricharan logged on the demo.

Done when: Bugs fixed and closed.

Week 7 · Test · This month: February: make the demo and start finding US leads', N'Bugs fixed and closed.', '2027-02-18', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Find 25 more US leads', N'What to do: Same details.

Done when: 100 leads in the CRM.

Week 7 · Market · This month: February: make the demo and start finding US leads', N'100 leads in the CRM.', '2027-02-18', 4.5, 2),
(N'QA', N'CC', N'Market: Prepare 4 weeks of LinkedIn posts', N'What to do: Draft 4 posts for Upender to approve.

Done when: 4 drafts ready.

Week 7 · Market · This month: February: make the demo and start finding US leads', N'4 drafts ready.', '2027-02-18', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: lead review', N'What to do: Count: contacted, replied, calls booked.

Done when: Numbers in the weekly note.

Week 7 · Sales · This month: February: make the demo and start finding US leads', N'Numbers in the weekly note.', '2027-02-19', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show the dashboard.

Done when: Weekly note posted.

Week 7 · Review · This month: February: make the demo and start finding US leads', N'Weekly note posted.', '2027-02-19', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Show what you did.

Done when: Weekly note posted.

Week 7 · Review · This month: February: make the demo and start finding US leads', N'Weekly note posted.', '2027-02-19', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 7 · Review · This month: February: make the demo and start finding US leads', N'Notes saved.', '2027-02-19', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Approve the demo', N'What to do: Run the full demo story. Note last fixes.

Done when: Demo approved for leads.

Week 8 · Product · This month: February: make the demo and start finding US leads', N'Demo approved for leads.', '2027-02-22', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Make the demo look clean', N'What to do: Clear labels, our logo, tidy pages, no debug text. Use only made-up data.

Done when: Upender approves the look.

Week 8 · Build · This month: February: make the demo and start finding US leads', N'Upender approves the look.', '2027-02-22', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Full demo test, 3 times', N'What to do: Run the demo test plan 3 times.

Done when: All steps pass or bugs logged.

Week 8 · Test · This month: February: make the demo and start finding US leads', N'All steps pass or bugs logged.', '2027-02-22', 4.5, 2),
(N'QA', N'CC', N'Test: Full demo test before leads see it', N'What to do: Run the demo story 3 times end to end.

Done when: Demo passes.

Week 8 · Test · This month: February: make the demo and start finding US leads', N'Demo passes.', '2027-02-22', 3.0, 2),
(N'FOUNDER', N'CC', N'Advertise: Share the demo video everywhere', N'What to do: Company page, your profile, and 3 groups where US health-tech people talk.

Done when: Shared in 5 places.

Week 8 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Shared in 5 places.', '2027-02-23', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Send 10 more LinkedIn requests', N'What to do: Same as before.

Done when: 10 sent; logged.

Week 8 · Sales · This month: February: make the demo and start finding US leads', N'10 sent; logged.', '2027-02-23', 3.0, 3),
(N'INTERN1', N'CC', N'Advertise: Share the demo video', N'What to do: Share on your profile with 2 lines about what you built.

Done when: Shared.

Week 8 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Shared.', '2027-02-23', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Demo data in one click', N'What to do: A script that loads the 20 sample messages and resets the demo.

Done when: Demo resets in one step.

Week 8 · Build · This month: February: make the demo and start finding US leads', N'Demo resets in one step.', '2027-02-23', 3.5, 2),
(N'INTERN2', N'CC', N'Advertise: Share the demo video', N'What to do: Share on your profile with 2 lines about what you tested.

Done when: Shared.

Week 8 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Shared.', '2027-02-23', 1.0, 2),
(N'INTERN2', N'CC', N'Market: Find each top lead''s tech', N'What to do: For the top 20 leads, find which EHR or lab system they use (website, job posts, case studies).

Done when: Tech column filled in the CRM.

Week 8 · Market · This month: February: make the demo and start finding US leads', N'Tech column filled in the CRM.', '2027-02-23', 3.5, 2),
(N'QA', N'CC', N'Advertise: Make a 30-second cut of the demo video', N'What to do: Short version for LinkedIn with captions.

Done when: Short video ready.

Week 8 · Advertise · Weekly growth task (about 1 hour) · This month: February: make the demo and start finding US leads', N'Short video ready.', '2027-02-23', 1.0, 2),
(N'QA', N'CC', N'Market: Edit the demo video', N'What to do: Trim Summith''s recording, add a title and our logo.

Done when: Final video in the marketing folder.

Week 8 · Market · This month: February: make the demo and start finding US leads', N'Final video in the marketing folder.', '2027-02-23', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Email 10 top leads with the demo video', N'What to do: Short email with the 3-minute video and calendar link.

Done when: 10 emails sent.

Week 8 · Sales · This month: February: make the demo and start finding US leads', N'10 emails sent.', '2027-02-24', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Run the demo end to end 5 times', N'What to do: Run the full demo story 5 times. Note anything slow or broken.

Done when: Demo runs 5 times without a problem.

Week 8 · Test · This month: February: make the demo and start finding US leads', N'Demo runs 5 times without a problem.', '2027-02-24', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Help make a one-page CareConnect sheet', N'What to do: With the QA founder: what it does, who it is for, 3 screenshots, contact.

Done when: One-page PDF in the marketing folder.

Week 8 · Market · This month: February: make the demo and start finding US leads', N'One-page PDF in the marketing folder.', '2027-02-24', 4.5, 2),
(N'QA', N'CC', N'Test: Write the release checklist', N'What to do: What must pass before any version goes to a lead or client.

Done when: Release checklist saved.

Week 8 · Test · This month: February: make the demo and start finding US leads', N'Release checklist saved.', '2027-02-24', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Month-end: close February books and check cash', N'What to do: Record all bank entries; compare spend with budget.

Done when: February books done.

Week 8 · Money · This month: February: make the demo and start finding US leads', N'February books done.', '2027-02-25', 3.0, 3),
(N'INTERN1', N'CC', N'Market: Record a 3-minute demo video', N'What to do: Record the screen while you walk through the demo story. Speak slowly and simply in English.

Done when: Video in the marketing folder.

Week 8 · Market · This month: February: make the demo and start finding US leads', N'Video in the marketing folder.', '2027-02-25', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Re-test fixed bugs', N'What to do: Close or reopen bugs.

Done when: Bug list up to date.

Week 8 · Test · This month: February: make the demo and start finding US leads', N'Bug list up to date.', '2027-02-25', 4.5, 2),
(N'QA', N'OPS', N'Team: Month 2 reviews with both interns (with Upender)', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 8 · Team · This month: February: make the demo and start finding US leads', N'Notes saved.', '2027-02-25', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Month 2 reviews with both interns', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 8 · Team · This month: February: make the demo and start finding US leads', N'Notes saved.', '2027-02-26', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Month 2 review: the demo works', N'What to do: Show the demo to both founders.

Done when: Month 2 review notes saved.

Week 8 · Review · This month: February: make the demo and start finding US leads', N'Month 2 review notes saved.', '2027-02-26', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Month 2 review', N'What to do: Show the leads and testing work.

Done when: Month 2 review notes saved.

Week 8 · Review · This month: February: make the demo and start finding US leads', N'Month 2 review notes saved.', '2027-02-26', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 8 · Review · This month: February: make the demo and start finding US leads', N'Notes saved.', '2027-02-26', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Pay February stipends and file GST', N'What to do: Pay by the 5th, record in the ERP; file GST with the tax helper.

Done when: Done and recorded.

Week 9 · Money · This month: March: talk to US leads and offer a small paid pilot', N'Done and recorded.', '2027-03-01', 3.0, 3),
(N'INTERN1', N'CC', N'Learn: Join a US lead call with Upender (listen only)', N'What to do: Sit in on a call (US morning is our evening). Write every question the lead asks and every system they mention.

Done when: Call notes shared the same day.

Week 9 · Learn · This month: March: talk to US leads and offer a small paid pilot', N'Call notes shared the same day.', '2027-03-01', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Regular checklist run', N'What to do: Run the CareConnect test checklist on the latest build.

Done when: Results shared.

Week 9 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Results shared.', '2027-03-01', 4.5, 2),
(N'QA', N'CC', N'Test: Test MLLP and SFTP receiving', N'What to do: With Sricharan.

Done when: Results logged.

Week 9 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Results logged.', '2027-03-01', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Send 10 LinkedIn connection requests', N'What to do: To leads in the CRM. Short personal note.

Done when: 10 sent.

Week 9 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'10 sent.', '2027-03-02', 1.0, 3),
(N'FOUNDER', N'CC', N'Sales: First discovery calls', N'What to do: Aim for 2 calls this week with US leads (evenings). Take notes; Summith or Sricharan listen in.

Done when: Call notes in the CRM.

Week 9 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'Call notes in the CRM.', '2027-03-02', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: Send 10 LinkedIn connection requests', N'What to do: To the leads you found. Use the approved message.

Done when: 10 sent.

Week 9 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'10 sent.', '2027-03-02', 1.0, 3),
(N'INTERN1', N'CC', N'Build: Fix things leads asked about', N'What to do: Make small changes from call notes (a field, a label, an export).

Done when: Fixes merged.

Week 9 · Build · This month: March: talk to US leads and offer a small paid pilot', N'Fixes merged.', '2027-03-02', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Send 10 LinkedIn connection requests', N'What to do: To the leads you found. Use the approved message.

Done when: 10 sent.

Week 9 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'10 sent.', '2027-03-02', 1.0, 3),
(N'INTERN2', N'CC', N'Market: Upwork and freelance boards: find integration jobs', N'What to do: Search Upwork and similar sites for HL7, FHIR, Mirth and EHR integration jobs. List 10 with budget and needs.

Done when: List shared with Upender for proposals.

Week 9 · Market · This month: March: talk to US leads and offer a small paid pilot', N'List shared with Upender for proposals.', '2027-03-02', 3.5, 2),
(N'QA', N'CC', N'Sales: Send 10 LinkedIn connection requests', N'What to do: To leads in the CRM. Short personal note.

Done when: 10 sent.

Week 9 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'10 sent.', '2027-03-02', 1.0, 3),
(N'QA', N'CC', N'Sales: Help with LinkedIn follow-ups', N'What to do: Answer simple replies; pass serious ones to Upender.

Done when: Replies answered within a day.

Week 9 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'Replies answered within a day.', '2027-03-02', 3.0, 3),
(N'FOUNDER', N'CC', N'Sales: Apply to 5 more Upwork jobs', N'What to do: Same approach as before.

Done when: 5 sent.

Week 9 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'5 sent.', '2027-03-03', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Receive messages over MLLP (the usual hospital way)', N'What to do: Add or finish the MLLP listener so CareConnect can receive HL7 the way most US hospital systems send it.

Done when: A test tool sends a message over MLLP and gets an ACK; merged.

Week 9 · Build · This month: March: talk to US leads and offer a small paid pilot', N'A test tool sends a message over MLLP and gets an ACK; merged.', '2027-03-03', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Follow up on lead replies', N'What to do: Note every reply and next step in the CRM. Pass hot leads to Upender.

Done when: CRM up to date.

Week 9 · Market · This month: March: talk to US leads and offer a small paid pilot', N'CRM up to date.', '2027-03-03', 4.5, 2),
(N'QA', N'CC', N'Test: Run the release checklist on the latest build', N'What to do: Before any lead demo.

Done when: Checklist passes.

Week 9 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Checklist passes.', '2027-03-03', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: LinkedIn post: what US leads are telling us', N'What to do: Share one common problem you heard (no names).

Done when: Post published.

Week 9 · Market · This month: March: talk to US leads and offer a small paid pilot', N'Post published.', '2027-03-04', 3.0, 2),
(N'INTERN1', N'CC', N'Test: Write a simple test checklist for CareConnect', N'What to do: List each step and what should happen. We run it before every demo and release.

Done when: Checklist saved; QA founder agrees.

Week 9 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Checklist saved; QA founder agrees.', '2027-03-04', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test MLLP and SFTP receiving', N'What to do: Send messages both ways. Check ACKs and file moves.

Done when: Bugs logged.

Week 9 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Bugs logged.', '2027-03-04', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the approved drafts.

Done when: Post published.

Week 9 · Market · This month: March: talk to US leads and offer a small paid pilot', N'Post published.', '2027-03-04', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: lead review', N'What to do: Contacted, replied, calls, next steps.

Done when: CRM up to date.

Week 9 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'CRM up to date.', '2027-03-05', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show MLLP working.

Done when: Weekly note posted.

Week 9 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-05', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share lead and job findings.

Done when: Weekly note posted.

Week 9 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-05', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 9 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Notes saved.', '2027-03-05', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Discovery calls and follow-ups', N'What to do: Calls booked from outreach; send a short thank-you and next step after each.

Done when: Follow-ups sent within a day.

Week 10 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'Follow-ups sent within a day.', '2027-03-08', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Pick up files from SFTP', N'What to do: Many labs drop files on an SFTP server. Make CareConnect pick them up, process them and move them to "done" or "error". Use a local test SFTP server.

Done when: Files picked up end to end; merged.

Week 10 · Build · This month: March: talk to US leads and offer a small paid pilot', N'Files picked up end to end; merged.', '2027-03-08', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Find 25 new leads in a new area', N'What to do: Pick a new type (example: imaging centres or telehealth apps).

Done when: 25 more leads in the CRM.

Week 10 · Market · This month: March: talk to US leads and offer a small paid pilot', N'25 more leads in the CRM.', '2027-03-08', 4.5, 2),
(N'QA', N'CC', N'Test: Test SFTP with bad files', N'What to do: With Sricharan.

Done when: Results logged.

Week 10 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Results logged.', '2027-03-08', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Write a short article: HL7 vs FHIR in plain words', N'What to do: 500 words for the website and LinkedIn.

Done when: Article published.

Week 10 · Market · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Article published.', '2027-03-09', 1.0, 2),
(N'FOUNDER', N'CC', N'Product: Decide what to add from call feedback', N'What to do: Pick the top 3 requests leads asked for. Add to Summith''s tasks.

Done when: 3 tasks in the ERP.

Week 10 · Product · This month: March: talk to US leads and offer a small paid pilot', N'3 tasks in the ERP.', '2027-03-09', 3.0, 2),
(N'INTERN1', N'CC', N'Market: Check the article for technical mistakes', N'What to do: Read Upender''s article and fix any wrong details.

Done when: Comments shared.

Week 10 · Market · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Comments shared.', '2027-03-09', 1.0, 2),
(N'INTERN1', N'CC', N'Learn: Common systems our US clients use', N'What to do: Find out what Epic, Oracle Health (Cerner), athenahealth and eClinicalWorks are, and how they share data (HL7, FHIR APIs). One page.

Done when: One-page note shared.

Week 10 · Learn · This month: March: talk to US leads and offer a small paid pilot', N'One-page note shared.', '2027-03-09', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Share the article in 2 groups', N'What to do: Post it where US health-tech people talk.

Done when: Shared in 2 groups.

Week 10 · Market · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Shared in 2 groups.', '2027-03-09', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Test the SFTP pickup with bad files', N'What to do: Empty files, wrong format, huge files.

Done when: Bugs logged.

Week 10 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Bugs logged.', '2027-03-09', 3.5, 2),
(N'QA', N'CC', N'Market: Turn the article into a 5-slide post', N'What to do: Carousel post made from Upender''s article.

Done when: Carousel ready.

Week 10 · Market · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Carousel ready.', '2027-03-09', 1.0, 2),
(N'QA', N'CC', N'Market: Write the lead FAQ with Sricharan', N'What to do: 10 common questions and simple answers.

Done when: FAQ ready.

Week 10 · Market · This month: March: talk to US leads and offer a small paid pilot', N'FAQ ready.', '2027-03-09', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Short week: founders'' check-in', N'What to do: What is working in sales, what is not. Change one thing.

Done when: Notes saved.

Week 10 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Notes saved.', '2027-03-12', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Short week: show and tell', N'What to do: Show SFTP pickup.

Done when: Weekly note posted.

Week 10 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-12', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Short week: show and tell', N'What to do: Share findings.

Done when: Weekly note posted.

Week 10 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-12', 4.5, 2),
(N'QA', N'OPS', N'Review: Short week: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 10 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Notes saved.', '2027-03-12', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Offer a small paid pilot', N'What to do: Make a simple pilot offer: one integration, fixed price, 4 to 6 weeks. Keep the price low to get the first logo.

Done when: One-page pilot offer ready.

Week 11 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'One-page pilot offer ready.', '2027-03-15', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Mapping settings without code changes', N'What to do: Let an admin change simple mapping rules (example: which HL7 field goes to which FHIR field) from a screen.

Done when: One rule changed from the screen changes the output; merged.

Week 11 · Build · This month: March: talk to US leads and offer a small paid pilot', N'One rule changed from the screen changes the output; merged.', '2027-03-15', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Help with the load test', N'What to do: Run the 1,000-message test with Summith and record results.

Done when: Numbers recorded.

Week 11 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Numbers recorded.', '2027-03-15', 4.5, 2),
(N'QA', N'CC', N'Test: Review the load test numbers', N'What to do: Are the numbers good enough for a small lab? Agree fixes with Upender.

Done when: Decision noted.

Week 11 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Decision noted.', '2027-03-15', 3.0, 2),
(N'FOUNDER', N'CC', N'Advertise: Try a small paid ad', N'What to do: Set a small budget (example ₹3,000) for a LinkedIn or Google ad to US clinic and lab owners. Decide the goal: demo bookings.

Done when: Ad live with budget set.

Week 11 · Advertise · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Ad live with budget set.', '2027-03-16', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Send the pilot offer to the 5 warmest leads', N'What to do: Personal email to each with the offer.

Done when: 5 offers sent.

Week 11 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'5 offers sent.', '2027-03-16', 3.0, 3),
(N'INTERN1', N'CC', N'Advertise: Write 3 ad headlines', N'What to do: Short, simple, about the buyer''s problem.

Done when: 3 headlines shared.

Week 11 · Advertise · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'3 headlines shared.', '2027-03-16', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Audit log', N'What to do: Record who changed settings or resent messages, and when.

Done when: Changes show in the audit list; merged.

Week 11 · Build · This month: March: talk to US leads and offer a small paid pilot', N'Changes show in the audit list; merged.', '2027-03-16', 3.5, 2),
(N'INTERN2', N'CC', N'Advertise: Set up a sheet to track the ad', N'What to do: Views, clicks, demo bookings and cost per day.

Done when: Tracking sheet ready.

Week 11 · Advertise · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Tracking sheet ready.', '2027-03-16', 1.0, 2),
(N'INTERN2', N'CC', N'Market: Draft 3 Upwork proposals', N'What to do: Write simple proposals for the best 3 jobs. Upender checks and sends.

Done when: 3 drafts with Upender.

Week 11 · Market · This month: March: talk to US leads and offer a small paid pilot', N'3 drafts with Upender.', '2027-03-16', 3.5, 2),
(N'QA', N'CC', N'Advertise: Make the ad picture and text', N'What to do: 2 versions of the ad picture and text.

Done when: 2 versions ready.

Week 11 · Advertise · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'2 versions ready.', '2027-03-16', 1.0, 2),
(N'QA', N'CC', N'Market: Check Upwork proposals before Upender sends', N'What to do: Fix spelling and make them clear.

Done when: Proposals checked.

Week 11 · Market · This month: March: talk to US leads and offer a small paid pilot', N'Proposals checked.', '2027-03-16', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Apply to 5 more Upwork jobs', N'What to do: Same as before.

Done when: 5 sent.

Week 11 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'5 sent.', '2027-03-17', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Load test: 1,000 messages', N'What to do: Send 1,000 sample messages. Note time taken and errors.

Done when: Short report with the numbers.

Week 11 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Short report with the numbers.', '2027-03-17', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Small coding task', N'What to do: Take a small task from Summith''s list.

Done when: Merged.

Week 11 · Build · This month: March: talk to US leads and offer a small paid pilot', N'Merged.', '2027-03-17', 4.5, 2),
(N'QA', N'CC', N'Test: Test the mapping settings screen', N'What to do: Change rules and check output.

Done when: Results logged.

Week 11 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Results logged.', '2027-03-17', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: LinkedIn post: the demo video', N'What to do: Post the 3-minute demo.

Done when: Post published.

Week 11 · Market · This month: March: talk to US leads and offer a small paid pilot', N'Post published.', '2027-03-18', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Fix the slowest part', N'What to do: Fix the slowest part found in the load test and measure again.

Done when: Before and after numbers shared.

Week 11 · Build · This month: March: talk to US leads and offer a small paid pilot', N'Before and after numbers shared.', '2027-03-18', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Re-test fixed bugs', N'What to do: Close or reopen bugs.

Done when: Bug list up to date.

Week 11 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Bug list up to date.', '2027-03-18', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 11 · Market · This month: March: talk to US leads and offer a small paid pilot', N'Post published.', '2027-03-18', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: lead review', N'What to do: Update the CRM.

Done when: CRM up to date.

Week 11 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'CRM up to date.', '2027-03-19', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show the mapping screen and the load numbers.

Done when: Weekly note posted.

Week 11 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-19', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Show this week''s work.

Done when: Weekly note posted.

Week 11 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-19', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 11 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Notes saved.', '2027-03-19', 3.0, 2),
(N'FOUNDER', N'CC', N'Learn: Prepare a simple contract and BAA', N'What to do: Find a simple services agreement and a BAA template. Have a lawyer or legal service check them once.

Done when: Templates ready to send.

Week 12 · Learn · This month: March: talk to US leads and offer a small paid pilot', N'Templates ready to send.', '2027-03-22', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Security basics check', N'What to do: Go through a simple checklist: no passwords in code, HTTPS, input checks, logins required, no patient data in logs.

Done when: Checklist done; issues fixed or logged.

Week 12 · Build · This month: March: talk to US leads and offer a small paid pilot', N'Checklist done; issues fixed or logged.', '2027-03-22', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Security check help', N'What to do: Go through the simple security checklist with Summith and test logins and roles.

Done when: Findings logged.

Week 12 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Findings logged.', '2027-03-22', 4.5, 2),
(N'QA', N'CC', N'Test: Security basics check with the interns', N'What to do: Go through the checklist together.

Done when: Checklist done.

Week 12 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Checklist done.', '2027-03-22', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Pitch practice with the whole team', N'What to do: Everyone gives the 2-minute pitch; you play the US buyer and ask hard questions.

Done when: Practice done; notes shared.

Week 12 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Practice done; notes shared.', '2027-03-24', 1.0, 3),
(N'FOUNDER', N'CC', N'Sales: Follow up every open offer', N'What to do: One polite follow-up each.

Done when: Follow-ups sent.

Week 12 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'Follow-ups sent.', '2027-03-24', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: Give your 2-minute pitch', N'What to do: Practise with Upender as the buyer.

Done when: Pitch practised.

Week 12 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Pitch practised.', '2027-03-24', 1.0, 3),
(N'INTERN1', N'CC', N'Build: Fix security issues found', N'What to do: Fix what the check found.

Done when: High issues closed.

Week 12 · Build · This month: March: talk to US leads and offer a small paid pilot', N'High issues closed.', '2027-03-24', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Give your 2-minute pitch', N'What to do: Practise with Upender as the buyer.

Done when: Pitch practised.

Week 12 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Pitch practised.', '2027-03-24', 1.0, 3),
(N'INTERN2', N'CC', N'Market: Update the CRM and weekly lead report', N'What to do: Count leads contacted, replies, calls booked.

Done when: One-line weekly report shared with Upender.

Week 12 · Market · This month: March: talk to US leads and offer a small paid pilot', N'One-line weekly report shared with Upender.', '2027-03-24', 3.5, 2),
(N'QA', N'CC', N'Sales: Give your 2-minute pitch', N'What to do: Practise with Upender as the buyer.

Done when: Pitch practised.

Week 12 · Sales · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Pitch practised.', '2027-03-24', 1.0, 3),
(N'QA', N'OPS', N'Team: One-on-one with each intern', N'What to do: Blockers and growth.

Done when: Notes saved.

Week 12 · Team · This month: March: talk to US leads and offer a small paid pilot', N'Notes saved.', '2027-03-24', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Short week: founders'' check-in', N'What to do: Pipeline and cash check.

Done when: Notes saved.

Week 12 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Notes saved.', '2027-03-25', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Short week: show and tell', N'What to do: Share what you fixed.

Done when: Weekly note posted.

Week 12 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-25', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Short week: show and tell', N'What to do: Share the lead numbers.

Done when: Weekly note posted.

Week 12 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Weekly note posted.', '2027-03-25', 4.5, 2),
(N'QA', N'OPS', N'Review: Short week: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 12 · Review · This month: March: talk to US leads and offer a small paid pilot', N'Notes saved.', '2027-03-25', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Put CareConnect on a cloud test server with Summith', N'What to do: Small Azure server for leads to try. Keep the cost low.

Done when: Test site works.

Week 13 · Product · This month: March: talk to US leads and offer a small paid pilot', N'Test site works.', '2027-03-29', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Each client keeps its own data', N'What to do: Make sure data of client A never shows for client B (separate client accounts).

Done when: A test proves A cannot see B; merged.

Week 13 · Build · This month: March: talk to US leads and offer a small paid pilot', N'A test proves A cannot see B; merged.', '2027-03-29', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test the cloud test server', N'What to do: Run the full checklist on the Azure test server.

Done when: Checklist passes or bugs logged.

Week 13 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Checklist passes or bugs logged.', '2027-03-29', 4.5, 2),
(N'QA', N'CC', N'Test: Test the cloud test server', N'What to do: Run the release checklist there.

Done when: Passes or bugs logged.

Week 13 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Passes or bugs logged.', '2027-03-29', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Present one competitor to the team', N'What to do: Pick one competitor; 5 minutes on what they do better and worse.

Done when: Presented.

Week 13 · Product · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Presented.', '2027-03-30', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: More calls and follow-ups', N'What to do: Aim for 3 calls this week.

Done when: Notes in the CRM.

Week 13 · Sales · This month: March: talk to US leads and offer a small paid pilot', N'Notes in the CRM.', '2027-03-30', 3.0, 3),
(N'INTERN1', N'CC', N'Product: Present one competitor', N'What to do: Different competitor; 5 minutes.

Done when: Presented.

Week 13 · Product · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Presented.', '2027-03-30', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Deploy CareConnect to a cloud test server with Upender', N'What to do: Help Upender put CareConnect on a small Azure test server so US leads can try it.

Done when: Test site opens from a browser; demo works there.

Week 13 · Build · This month: March: talk to US leads and offer a small paid pilot', N'Test site opens from a browser; demo works there.', '2027-03-30', 3.5, 2),
(N'INTERN2', N'CC', N'Product: Present one competitor', N'What to do: Different competitor; 5 minutes.

Done when: Presented.

Week 13 · Product · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Presented.', '2027-03-30', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Test that client data stays separate', N'What to do: Log in as client A and try to see client B''s data.

Done when: Result logged.

Week 13 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Result logged.', '2027-03-30', 3.5, 2),
(N'QA', N'CC', N'Product: Present one competitor', N'What to do: Different competitor; 5 minutes.

Done when: Presented.

Week 13 · Product · Weekly growth task (about 1 hour) · This month: March: talk to US leads and offer a small paid pilot', N'Presented.', '2027-03-30', 1.0, 2),
(N'QA', N'CC', N'Market: Plan the next 4 weeks of LinkedIn posts', N'What to do: Draft 4 posts.

Done when: Drafts ready.

Week 13 · Market · This month: March: talk to US leads and offer a small paid pilot', N'Drafts ready.', '2027-03-30', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Close March and the financial year books', N'What to do: Record every entry up to 31 March in the ERP; keep bank statements.

Done when: FY 2026-27 books closed in the ERP.

Week 13 · Money · This month: March: talk to US leads and offer a small paid pilot', N'FY 2026-27 books closed in the ERP.', '2027-03-31', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Full test on the cloud test server', N'What to do: Run the checklist on the cloud server.

Done when: Checklist passes.

Week 13 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Checklist passes.', '2027-03-31', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Make a FAQ for leads', N'What to do: 10 questions leads ask (from call notes) with simple answers.

Done when: FAQ shared with Upender.

Week 13 · Market · This month: March: talk to US leads and offer a small paid pilot', N'FAQ shared with Upender.', '2027-03-31', 4.5, 2),
(N'QA', N'CC', N'Test: Test client data separation', N'What to do: Make sure client A cannot see client B.

Done when: Result logged.

Week 13 · Test · This month: March: talk to US leads and offer a small paid pilot', N'Result logged.', '2027-03-31', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Apply to 5 more Upwork jobs', N'What to do: Same as before.

Done when: 5 sent.

Week 13 · Sales · This month: April: win the first US client and start the integration', N'5 sent.', '2027-04-01', 3.0, 3),
(N'INTERN1', N'CC', N'Learn: Write the CareConnect handbook', N'What to do: How the code is organised, how to run, test and deploy. Plain words.

Done when: Handbook saved in the repo.

Week 13 · Learn · This month: April: win the first US client and start the integration', N'Handbook saved in the repo.', '2027-04-01', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Weekly lead report', N'What to do: Leads contacted, replies, calls.

Done when: Report shared.

Week 13 · Market · This month: April: win the first US client and start the integration', N'Report shared.', '2027-04-01', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 13 · Market · This month: April: win the first US client and start the integration', N'Post published.', '2027-04-01', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Month 3 reviews with both interns', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 13 · Team · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-02', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Month 3 review', N'What to do: Show what changed this month and what leads said.

Done when: Month 3 review notes saved.

Week 13 · Review · This month: April: win the first US client and start the integration', N'Month 3 review notes saved.', '2027-04-02', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Month 3 review', N'What to do: Show your testing and leads work.

Done when: Month 3 review notes saved.

Week 13 · Review · This month: April: win the first US client and start the integration', N'Month 3 review notes saved.', '2027-04-02', 4.5, 2),
(N'QA', N'OPS', N'Team: Month 3 reviews with both interns (with Upender)', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 13 · Team · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-02', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Close the first US client', N'What to do: Push the best lead to a yes: answer last questions, send contract and BAA, agree start date. If no yes yet, keep the top 3 warm and pick the best lead as a "design partner" for free.

Done when: Signed client, or design partner agreed.

Week 14 · Sales · This month: April: win the first US client and start the integration', N'Signed client, or design partner agreed.', '2027-04-06', 3.0, 3),
(N'INTERN1', N'CC', N'Learn: Client kick-off: listen and take notes', N'What to do: Join the first call with the US client (or the closest lead, if not signed yet). Note their systems, message types, how they send data, and deadlines.

Done when: Notes shared; Upender confirms.

Week 14 · Learn · This month: April: win the first US client and start the integration', N'Notes shared; Upender confirms.', '2027-04-06', 4.5, 2),
(N'INTERN2', N'CC', N'Learn: Client kick-off: listen and take notes', N'What to do: Join the client call (or closest lead). Note their message samples and how they will test.

Done when: Notes shared.

Week 14 · Learn · This month: April: win the first US client and start the integration', N'Notes shared.', '2027-04-06', 4.5, 2),
(N'QA', N'CC', N'Test: Join the client kick-off', N'What to do: Note how the client will test and sign off.

Done when: Notes shared.

Week 14 · Test · This month: April: win the first US client and start the integration', N'Notes shared.', '2027-04-06', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Follow up 10 leads', N'What to do: One friendly follow-up each.

Done when: 10 follow-ups logged.

Week 14 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 follow-ups logged.', '2027-04-08', 1.0, 3),
(N'FOUNDER', N'OPS', N'Money: Pay March stipends and file GST', N'What to do: Pay by the 5th, record in the ERP; file GST.

Done when: Done and recorded.

Week 14 · Money · This month: April: win the first US client and start the integration', N'Done and recorded.', '2027-04-08', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: Follow up 10 of your leads', N'What to do: Use the approved message.

Done when: 10 follow-ups logged.

Week 14 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 follow-ups logged.', '2027-04-08', 1.0, 3),
(N'INTERN1', N'CC', N'Build: List what the client integration needs', N'What to do: From the notes, list each piece of work: which messages, which fields, which way, how sent. Add each as an ERP task.

Done when: Integration task list in the ERP.

Week 14 · Build · This month: April: win the first US client and start the integration', N'Integration task list in the ERP.', '2027-04-08', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Follow up 10 of your leads', N'What to do: Use the approved message.

Done when: 10 follow-ups logged.

Week 14 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 follow-ups logged.', '2027-04-08', 1.0, 3),
(N'INTERN2', N'CC', N'Test: Write test cases for the client integration', N'What to do: From the client''s spec, write test cases for each message type.

Done when: Test cases saved.

Week 14 · Test · This month: April: win the first US client and start the integration', N'Test cases saved.', '2027-04-08', 3.5, 2),
(N'QA', N'CC', N'Sales: Follow up 10 leads', N'What to do: One friendly follow-up each.

Done when: 10 follow-ups logged.

Week 14 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 follow-ups logged.', '2027-04-08', 1.0, 3),
(N'QA', N'CC', N'Test: Plan the client testing', N'What to do: What we test before the client sees it, and the sign-off sheet.

Done when: Test plan agreed with Upender.

Week 14 · Test · This month: April: win the first US client and start the integration', N'Test plan agreed with Upender.', '2027-04-08', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Short week: founders'' check-in', N'What to do: Plan the integration work.

Done when: Notes saved.

Week 14 · Review · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-09', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Short week: show and tell', N'What to do: Explain the client''s setup in simple words.

Done when: Weekly note posted.

Week 14 · Review · This month: April: win the first US client and start the integration', N'Weekly note posted.', '2027-04-09', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Short week: show and tell', N'What to do: Show the test cases.

Done when: Weekly note posted.

Week 14 · Review · This month: April: win the first US client and start the integration', N'Weekly note posted.', '2027-04-09', 4.5, 2),
(N'QA', N'OPS', N'Review: Short week: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 14 · Review · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-09', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Client kick-off call', N'What to do: With the client: their systems, message types, how data moves, test system access, deadlines. Interns listen in.

Done when: Kick-off notes and the integration task list in the ERP.

Week 15 · Product · This month: April: win the first US client and start the integration', N'Kick-off notes and the integration task list in the ERP.', '2027-04-12', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Set up a separate space for the client', N'What to do: Create the client''s own account, channel and settings in CareConnect test.

Done when: Client space ready.

Week 15 · Build · This month: April: win the first US client and start the integration', N'Client space ready.', '2027-04-12', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Prepare client test data', N'What to do: Make made-up test messages that look like the client''s (never real patient data).

Done when: Client test set saved.

Week 15 · Test · This month: April: win the first US client and start the integration', N'Client test set saved.', '2027-04-12', 4.5, 2),
(N'QA', N'CC', N'Test: Review Sricharan''s client test cases', N'What to do: Add missing cases.

Done when: Test cases approved.

Week 15 · Test · This month: April: win the first US client and start the integration', N'Test cases approved.', '2027-04-12', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Join 2 online US health-tech communities', N'What to do: Join and answer one question in each. Be helpful, don''t sell.

Done when: Joined and answered.

Week 15 · Market · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'Joined and answered.', '2027-04-13', 1.0, 2),
(N'FOUNDER', N'OPS', N'Money: Send the first invoice (if signed)', N'What to do: Export invoice with LUT wording, in USD. Record it in the ERP.

Done when: Invoice sent and recorded.

Week 15 · Money · This month: April: win the first US client and start the integration', N'Invoice sent and recorded.', '2027-04-13', 3.0, 3),
(N'INTERN1', N'CC', N'Market: Answer one HL7 or FHIR question online', N'What to do: On a forum or community. Be helpful.

Done when: One answer posted.

Week 15 · Market · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'One answer posted.', '2027-04-13', 1.0, 2),
(N'INTERN1', N'CC', N'Build: First client message type: receive and check', N'What to do: Receive the client''s first sample message type (made-up or de-identified data only) and check it parses.

Done when: Their samples parse without errors.

Week 15 · Build · This month: April: win the first US client and start the integration', N'Their samples parse without errors.', '2027-04-13', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Answer one question online', N'What to do: On a forum or community. Be helpful.

Done when: One answer posted.

Week 15 · Market · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'One answer posted.', '2027-04-13', 1.0, 2),
(N'INTERN2', N'CC', N'Market: Weekly lead report and follow-ups', N'What to do: Keep other leads warm; update the CRM.

Done when: Report shared.

Week 15 · Market · This month: April: win the first US client and start the integration', N'Report shared.', '2027-04-13', 3.5, 2),
(N'QA', N'CC', N'Market: Join 1 US health-tech community', N'What to do: Answer one testing or quality question.

Done when: Joined and answered.

Week 15 · Market · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'Joined and answered.', '2027-04-13', 1.0, 2),
(N'QA', N'CC', N'Test: Check client test data is made-up only', N'What to do: No real patient data anywhere on our laptops.

Done when: Checked and confirmed.

Week 15 · Test · This month: April: win the first US client and start the integration', N'Checked and confirmed.', '2027-04-13', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Short week: founders'' check-in', N'What to do: Check the plan for the integration.

Done when: Notes saved.

Week 15 · Review · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-16', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Short week: show and tell', N'What to do: Show the first client message working.

Done when: Weekly note posted.

Week 15 · Review · This month: April: win the first US client and start the integration', N'Weekly note posted.', '2027-04-16', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Short week: show and tell', N'What to do: Share progress.

Done when: Weekly note posted.

Week 15 · Review · This month: April: win the first US client and start the integration', N'Weekly note posted.', '2027-04-16', 4.5, 2),
(N'QA', N'OPS', N'Review: Short week: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 15 · Review · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-16', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Get test access from the client', N'What to do: VPN, SFTP or API keys to their test system. Store passwords safely, never in code.

Done when: Test access working.

Week 16 · Product · This month: April: win the first US client and start the integration', N'Test access working.', '2027-04-19', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Client mapping: patient details', N'What to do: Map the client''s patient fields to what their target system needs.

Done when: Mapping matches the client''s spec for all samples.

Week 16 · Build · This month: April: win the first US client and start the integration', N'Mapping matches the client''s spec for all samples.', '2027-04-19', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test the client mappings', N'What to do: Compare outputs with the client''s spec, field by field.

Done when: Results sheet; bugs logged.

Week 16 · Test · This month: April: win the first US client and start the integration', N'Results sheet; bugs logged.', '2027-04-19', 4.5, 2),
(N'QA', N'CC', N'Test: Test client mappings with Sricharan', N'What to do: Field by field against the spec.

Done when: Results sheet complete.

Week 16 · Test · This month: April: win the first US client and start the integration', N'Results sheet complete.', '2027-04-19', 3.0, 2),
(N'FOUNDER', N'CC', N'Advertise: Review the ad results', N'What to do: Cost, clicks, bookings. Stop, change or keep the ad.

Done when: Decision noted.

Week 16 · Advertise · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'Decision noted.', '2027-04-20', 1.0, 2),
(N'FOUNDER', N'CC', N'Product: Review the client mapping work', N'What to do: Check Summith''s mappings against the client''s spec.

Done when: Review done; issues added.

Week 16 · Product · This month: April: win the first US client and start the integration', N'Review done; issues added.', '2027-04-20', 3.0, 2),
(N'INTERN1', N'CC', N'Advertise: Write 3 new ad headlines', N'What to do: Based on what worked.

Done when: 3 headlines shared.

Week 16 · Advertise · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'3 headlines shared.', '2027-04-20', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Client mapping: orders or results', N'What to do: Map their main message (lab order, result or visit) to the target format.

Done when: Mapping matches the spec; merged.

Week 16 · Build · This month: April: win the first US client and start the integration', N'Mapping matches the spec; merged.', '2027-04-20', 3.5, 2),
(N'INTERN2', N'CC', N'Advertise: Update the ad tracking sheet', N'What to do: Fill in this month''s numbers.

Done when: Sheet up to date.

Week 16 · Advertise · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'Sheet up to date.', '2027-04-20', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Test the special fields', N'What to do: Check the client''s custom fields come through.

Done when: Bugs logged.

Week 16 · Test · This month: April: win the first US client and start the integration', N'Bugs logged.', '2027-04-20', 3.5, 2),
(N'QA', N'CC', N'Advertise: Make a new ad version', N'What to do: Based on the results.

Done when: New version ready.

Week 16 · Advertise · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'New version ready.', '2027-04-20', 1.0, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 16 · Market · This month: April: win the first US client and start the integration', N'Post published.', '2027-04-20', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Keep 10 other leads warm', N'What to do: One useful message or update to each.

Done when: 10 touches logged.

Week 16 · Sales · This month: April: win the first US client and start the integration', N'10 touches logged.', '2027-04-21', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Handle the client''s special fields', N'What to do: Most clients have custom fields (Z-segments or extensions). Handle them.

Done when: Special fields come through correctly.

Week 16 · Build · This month: April: win the first US client and start the integration', N'Special fields come through correctly.', '2027-04-21', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Follow up on Upwork and LinkedIn leads', N'What to do: Update every lead''s status.

Done when: CRM up to date.

Week 16 · Market · This month: April: win the first US client and start the integration', N'CRM up to date.', '2027-04-21', 4.5, 2),
(N'QA', N'CC', N'Test: Daily bug check on client work', N'What to do: Make sure every bug has an owner and a date.

Done when: Bug list clean.

Week 16 · Test · This month: April: win the first US client and start the integration', N'Bug list clean.', '2027-04-21', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: LinkedIn post: we started our first US integration', N'What to do: Keep client name out unless allowed.

Done when: Post published.

Week 16 · Market · This month: April: win the first US client and start the integration', N'Post published.', '2027-04-22', 3.0, 2),
(N'INTERN1', N'CC', N'Test: Fix issues from Sricharan''s client testing', N'What to do: Clear the bugs Sricharan logged on the client work.

Done when: Bugs closed.

Week 16 · Test · This month: April: win the first US client and start the integration', N'Bugs closed.', '2027-04-22', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Re-test fixed bugs', N'What to do: Close or reopen bugs.

Done when: Bug list up to date.

Week 16 · Test · This month: April: win the first US client and start the integration', N'Bug list up to date.', '2027-04-22', 4.5, 2),
(N'QA', N'OPS', N'Team: One-on-one with each intern', N'What to do: Blockers and growth.

Done when: Notes saved.

Week 16 · Team · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-22', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: weekly client update', N'What to do: Short email to the client: done, next, any blockers.

Done when: Update sent.

Week 16 · Sales · This month: April: win the first US client and start the integration', N'Update sent.', '2027-04-23', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: demo to the QA founder', N'What to do: Show the client flow end to end.

Done when: Weekly note posted.

Week 16 · Review · This month: April: win the first US client and start the integration', N'Weekly note posted.', '2027-04-23', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share test results.

Done when: Weekly note posted.

Week 16 · Review · This month: April: win the first US client and start the integration', N'Weekly note posted.', '2027-04-23', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 16 · Review · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-23', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: First message accepted by the client''s test system', N'What to do: Work with Summith until one message goes through.

Done when: Message accepted.

Week 17 · Product · This month: April: win the first US client and start the integration', N'Message accepted.', '2027-04-26', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Connect to the client''s test system', N'What to do: With Upender, connect CareConnect to the client''s test endpoint (VPN, SFTP or API as agreed).

Done when: One message sent and accepted by their test system.

Week 17 · Build · This month: April: win the first US client and start the integration', N'One message sent and accepted by their test system.', '2027-04-26', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test against the client''s test system', N'What to do: Check every sample is accepted by the client''s test system.

Done when: Results logged.

Week 17 · Test · This month: April: win the first US client and start the integration', N'Results logged.', '2027-04-26', 4.5, 2),
(N'QA', N'CC', N'Test: Test against the client''s test system', N'What to do: All samples accepted.

Done when: Results logged.

Week 17 · Test · This month: April: win the first US client and start the integration', N'Results logged.', '2027-04-26', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Find 10 look-alike leads', N'What to do: Companies like our first client or best lead.

Done when: 10 in the CRM.

Week 17 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 in the CRM.', '2027-04-27', 1.0, 3),
(N'FOUNDER', N'CC', N'Sales: Weekly client update', N'What to do: Done, next, blockers.

Done when: Update sent.

Week 17 · Sales · This month: April: win the first US client and start the integration', N'Update sent.', '2027-04-27', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: Find 10 look-alike leads', N'What to do: Same.

Done when: 10 in the CRM.

Week 17 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 in the CRM.', '2027-04-27', 1.0, 3),
(N'INTERN1', N'CC', N'Build: Fix what the client''s test system rejects', N'What to do: Read their error replies and fix the mapping.

Done when: All sample messages accepted.

Week 17 · Build · This month: April: win the first US client and start the integration', N'All sample messages accepted.', '2027-04-27', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Find 10 look-alike leads', N'What to do: Same.

Done when: 10 in the CRM.

Week 17 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 in the CRM.', '2027-04-27', 1.0, 3),
(N'INTERN2', N'CC', N'Test: Test alerts', N'What to do: Force failures and check the alert fires.

Done when: Result logged.

Week 17 · Test · This month: April: win the first US client and start the integration', N'Result logged.', '2027-04-27', 3.5, 2),
(N'QA', N'CC', N'Sales: Find 10 look-alike leads', N'What to do: Same.

Done when: 10 in the CRM.

Week 17 · Sales · Weekly growth task (about 1 hour) · This month: April: win the first US client and start the integration', N'10 in the CRM.', '2027-04-27', 1.0, 3),
(N'QA', N'CC', N'Test: Test alerts', N'What to do: Force failures and check alerts.

Done when: Result logged.

Week 17 · Test · This month: April: win the first US client and start the integration', N'Result logged.', '2027-04-27', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Apply to 5 Upwork jobs', N'What to do: Same as before.

Done when: 5 sent.

Week 17 · Sales · This month: April: win the first US client and start the integration', N'5 sent.', '2027-04-28', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Alerts when messages fail', N'What to do: Send an email alert (or a dashboard warning) when failures go above a limit.

Done when: Alert shows in a test.

Week 17 · Build · This month: April: win the first US client and start the integration', N'Alert shows in a test.', '2027-04-28', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Weekly lead report', N'What to do: Numbers and next steps.

Done when: Report shared.

Week 17 · Market · This month: April: win the first US client and start the integration', N'Report shared.', '2027-04-28', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 17 · Market · This month: April: win the first US client and start the integration', N'Post published.', '2027-04-28', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Close April books', N'What to do: Record entries; check cash.

Done when: April books done.

Week 17 · Money · This month: April: win the first US client and start the integration', N'April books done.', '2027-04-29', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Re-run the full checklist on the client space', N'What to do: Run the checklist on the client setup.

Done when: Checklist passes.

Week 17 · Test · This month: April: win the first US client and start the integration', N'Checklist passes.', '2027-04-29', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Small coding task', N'What to do: Take a small task from the client work list.

Done when: Merged.

Week 17 · Build · This month: April: win the first US client and start the integration', N'Merged.', '2027-04-29', 4.5, 2),
(N'QA', N'CC', N'Test: Run the release checklist on the client build', N'What to do: Before the client tests.

Done when: Checklist passes.

Week 17 · Test · This month: April: win the first US client and start the integration', N'Checklist passes.', '2027-04-29', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Month 4 reviews with both interns', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 17 · Team · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-30', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Month 4 review', N'What to do: Talk about the client work so far.

Done when: Month 4 review notes saved.

Week 17 · Review · This month: April: win the first US client and start the integration', N'Month 4 review notes saved.', '2027-04-30', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Month 4 review', N'What to do: Talk about client testing.

Done when: Month 4 review notes saved.

Week 17 · Review · This month: April: win the first US client and start the integration', N'Month 4 review notes saved.', '2027-04-30', 4.5, 2),
(N'QA', N'OPS', N'Team: Month 4 reviews with both interns (with Upender)', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 17 · Team · This month: April: win the first US client and start the integration', N'Notes saved.', '2027-04-30', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Pay April stipends and file GST', N'What to do: Pay by the 5th, record; file GST (with export invoices if any).

Done when: Done and recorded.

Week 18 · Money · This month: May: build, test and go live with the client', N'Done and recorded.', '2027-05-03', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Client testing round 1: fix their feedback', N'What to do: The client tests in their system. Fix every issue they report.

Done when: All round 1 issues fixed.

Week 18 · Build · This month: May: build, test and go live with the client', N'All round 1 issues fixed.', '2027-05-03', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Client testing round 1: track their issues', N'What to do: Keep a list of every issue the client reports and its status.

Done when: Issue list up to date daily.

Week 18 · Test · This month: May: build, test and go live with the client', N'Issue list up to date daily.', '2027-05-03', 4.5, 2),
(N'QA', N'CC', N'Test: Track client round 1 issues', N'What to do: One list, owner and status for each.

Done when: List current every day.

Week 18 · Test · This month: May: build, test and go live with the client', N'List current every day.', '2027-05-03', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Collect facts for the client story', N'What to do: Before and after: time saved, errors cut, how fast we delivered.

Done when: Facts collected.

Week 18 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Facts collected.', '2027-05-04', 1.0, 2),
(N'FOUNDER', N'CC', N'Product: Client testing round 1', N'What to do: Run the round with the client. Collect issues for Summith and Sricharan.

Done when: Round 1 issue list complete.

Week 18 · Product · This month: May: build, test and go live with the client', N'Round 1 issue list complete.', '2027-05-04', 3.0, 2),
(N'INTERN1', N'CC', N'Market: Add the technical part to the client story', N'What to do: What we connected and how, in 5 simple lines.

Done when: Added.

Week 18 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Added.', '2027-05-04', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Second client message type', N'What to do: Build the next message type the client needs.

Done when: Accepted by the client''s test system.

Week 18 · Build · This month: May: build, test and go live with the client', N'Accepted by the client''s test system.', '2027-05-04', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Add screenshots to the client story', N'What to do: Clean screenshots with no real data.

Done when: Added.

Week 18 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Added.', '2027-05-04', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Re-test each fix before it goes to the client', N'What to do: Never send a fix back without testing it.

Done when: Every fix re-tested.

Week 18 · Test · This month: May: build, test and go live with the client', N'Every fix re-tested.', '2027-05-04', 3.5, 2),
(N'QA', N'CC', N'Market: Draft the client story', N'What to do: One page with simple words and numbers.

Done when: Draft shared.

Week 18 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Draft shared.', '2027-05-04', 1.0, 2),
(N'QA', N'CC', N'Test: Re-test every fix before it goes back', N'What to do: With Sricharan.

Done when: All fixes re-tested.

Week 18 · Test · This month: May: build, test and go live with the client', N'All fixes re-tested.', '2027-05-04', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Weekly client update', N'What to do: Done, next, blockers.

Done when: Update sent.

Week 18 · Sales · This month: May: build, test and go live with the client', N'Update sent.', '2027-05-05', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Message search for support', N'What to do: Search by patient ID, message ID, date or status, so we can answer client questions fast.

Done when: Search works; merged.

Week 18 · Build · This month: May: build, test and go live with the client', N'Search works; merged.', '2027-05-05', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Find 25 leads that look like our client', N'What to do: Find companies similar to our first client.

Done when: 25 look-alike leads in the CRM.

Week 18 · Market · This month: May: build, test and go live with the client', N'25 look-alike leads in the CRM.', '2027-05-05', 4.5, 2),
(N'QA', N'CC', N'Market: Plan the next 4 weeks of LinkedIn posts', N'What to do: Draft 4 posts.

Done when: Drafts ready.

Week 18 · Market · This month: May: build, test and go live with the client', N'Drafts ready.', '2027-05-05', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Calls with 2 look-alike leads', N'What to do: Use Sricharan''s look-alike list.

Done when: Notes in the CRM.

Week 18 · Sales · This month: May: build, test and go live with the client', N'Notes in the CRM.', '2027-05-06', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Write the test sign-off sheet for the client', N'What to do: A list of scenarios the client must approve before go-live.

Done when: Sheet shared with Upender.

Week 18 · Test · This month: May: build, test and go live with the client', N'Sheet shared with Upender.', '2027-05-06', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Fill the client test sign-off sheet', N'What to do: Mark each scenario pass or fail.

Done when: Sheet updated.

Week 18 · Test · This month: May: build, test and go live with the client', N'Sheet updated.', '2027-05-06', 4.5, 2),
(N'QA', N'CC', N'Test: Update the sign-off sheet', N'What to do: Pass or fail per scenario.

Done when: Sheet current.

Week 18 · Test · This month: May: build, test and go live with the client', N'Sheet current.', '2027-05-06', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: pipeline review', N'What to do: Update the CRM.

Done when: CRM up to date.

Week 18 · Sales · This month: May: build, test and go live with the client', N'CRM up to date.', '2027-05-07', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show progress.

Done when: Weekly note posted.

Week 18 · Review · This month: May: build, test and go live with the client', N'Weekly note posted.', '2027-05-07', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share status.

Done when: Weekly note posted.

Week 18 · Review · This month: May: build, test and go live with the client', N'Weekly note posted.', '2027-05-07', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 18 · Review · This month: May: build, test and go live with the client', N'Notes saved.', '2027-05-07', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Client testing round 2', N'What to do: Run the round and agree sign-off.

Done when: Client signs off or last issues listed.

Week 19 · Product · This month: May: build, test and go live with the client', N'Client signs off or last issues listed.', '2027-05-10', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Client testing round 2: fix their feedback', N'What to do: Fix every issue from round 2.

Done when: All round 2 issues fixed.

Week 19 · Build · This month: May: build, test and go live with the client', N'All round 2 issues fixed.', '2027-05-10', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Client testing round 2: track and re-test', N'What to do: Same as round 1.

Done when: All issues tracked and re-tested.

Week 19 · Test · This month: May: build, test and go live with the client', N'All issues tracked and re-tested.', '2027-05-10', 4.5, 2),
(N'QA', N'CC', N'Test: Track client round 2 issues', N'What to do: Same as round 1.

Done when: List current.

Week 19 · Test · This month: May: build, test and go live with the client', N'List current.', '2027-05-10', 3.0, 2),
(N'FOUNDER', N'CC', N'Advertise: Improve the website', N'What to do: Add the client story or quote, demo video and "Book a call" on every page.

Done when: Website updated.

Week 19 · Advertise · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Website updated.', '2027-05-11', 1.0, 2),
(N'FOUNDER', N'CC', N'Product: Plan the go-live', N'What to do: Date, time window, who watches, how to roll back. Share with the client.

Done when: Go-live plan agreed.

Week 19 · Product · This month: May: build, test and go live with the client', N'Go-live plan agreed.', '2027-05-11', 3.0, 2),
(N'INTERN1', N'CC', N'Advertise: Make the website load faster', N'What to do: Check speed with a free tool; fix big images.

Done when: Faster page.

Week 19 · Advertise · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Faster page.', '2027-05-11', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Go-live checklist with Upender', N'What to do: Backups, alerts, who to call, how to roll back.

Done when: Checklist ready.

Week 19 · Build · This month: May: build, test and go live with the client', N'Checklist ready.', '2027-05-11', 3.5, 2),
(N'INTERN2', N'CC', N'Advertise: Check the website words for mistakes', N'What to do: Spelling and clear words.

Done when: Fixed.

Week 19 · Advertise · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Fixed.', '2027-05-11', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Help write automatic tests', N'What to do: Add test cases to Summith''s automatic test set.

Done when: Tests added and passing.

Week 19 · Test · This month: May: build, test and go live with the client', N'Tests added and passing.', '2027-05-11', 3.5, 2),
(N'QA', N'CC', N'Advertise: Test the website on phone and laptop', N'What to do: Check every link and form.

Done when: All work.

Week 19 · Advertise · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'All work.', '2027-05-11', 1.0, 2),
(N'QA', N'CC', N'Test: Check the go-live checklist', N'What to do: Backups, alerts, rollback tested once.

Done when: Checklist tested.

Week 19 · Test · This month: May: build, test and go live with the client', N'Checklist tested.', '2027-05-11', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Weekly client update', N'What to do: Done, next, blockers.

Done when: Update sent.

Week 19 · Sales · This month: May: build, test and go live with the client', N'Update sent.', '2027-05-12', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Write automatic tests for the client mappings', N'What to do: Unit tests that run the client''s samples and compare with expected output.

Done when: Tests pass in the build.

Week 19 · Test · This month: May: build, test and go live with the client', N'Tests pass in the build.', '2027-05-12', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Draft a simple email to look-alike leads', N'What to do: Mention the kind of work we just did (no client name unless allowed).

Done when: Draft approved by Upender.

Week 19 · Market · This month: May: build, test and go live with the client', N'Draft approved by Upender.', '2027-05-12', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 19 · Market · This month: May: build, test and go live with the client', N'Post published.', '2027-05-12', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Send the look-alike email to 20 leads', N'What to do: Use the approved draft.

Done when: 20 sent; logged.

Week 19 · Sales · This month: May: build, test and go live with the client', N'20 sent; logged.', '2027-05-13', 3.0, 3),
(N'INTERN1', N'CC', N'Learn: Write the client runbook', N'What to do: How to watch, fix and resend this client''s messages.

Done when: Runbook saved.

Week 19 · Learn · This month: May: build, test and go live with the client', N'Runbook saved.', '2027-05-13', 4.5, 2),
(N'INTERN2', N'CC', N'Learn: Learn the client runbook', N'What to do: Read Summith''s runbook so you can support too.

Done when: You can resend a failed message on your own.

Week 19 · Learn · This month: May: build, test and go live with the client', N'You can resend a failed message on your own.', '2027-05-13', 4.5, 2),
(N'QA', N'CC', N'Test: Check Summith''s runbook', N'What to do: Follow it yourself to resend a failed message.

Done when: Runbook works.

Week 19 · Test · This month: May: build, test and go live with the client', N'Runbook works.', '2027-05-13', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: pipeline review', N'What to do: Update the CRM.

Done when: CRM up to date.

Week 19 · Sales · This month: May: build, test and go live with the client', N'CRM up to date.', '2027-05-14', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show the tests and runbook.

Done when: Weekly note posted.

Week 19 · Review · This month: May: build, test and go live with the client', N'Weekly note posted.', '2027-05-14', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share progress.

Done when: Weekly note posted.

Week 19 · Review · This month: May: build, test and go live with the client', N'Weekly note posted.', '2027-05-14', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 19 · Review · This month: May: build, test and go live with the client', N'Notes saved.', '2027-05-14', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Go-live with the client', N'What to do: Run the go-live with Summith. Stay on call through the client''s window.

Done when: Live and stable.

Week 20 · Product · This month: May: build, test and go live with the client', N'Live and stable.', '2027-05-18', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Go-live support (with Upender)', N'What to do: Be ready during the client''s go-live window (US hours may be our evening). Watch the dashboard.

Done when: Live messages flowing without blocking errors.

Week 20 · Build · This month: May: build, test and go live with the client', N'Live messages flowing without blocking errors.', '2027-05-18', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Go-live day testing', N'What to do: During go-live, check messages arriving and sent.

Done when: Live check notes shared.

Week 20 · Test · This month: May: build, test and go live with the client', N'Live check notes shared.', '2027-05-18', 4.5, 2),
(N'QA', N'CC', N'Test: Go-live: watch the dashboard', N'What to do: Stay on during the go-live window with Upender.

Done when: Go-live checked.

Week 20 · Test · This month: May: build, test and go live with the client', N'Go-live checked.', '2027-05-18', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Write an outreach email version', N'What to do: Your version of a short email to leads. Team picks the best.

Done when: Version shared.

Week 20 · Sales · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Version shared.', '2027-05-19', 1.0, 3),
(N'FOUNDER', N'CC', N'Sales: Ask the client for feedback and a quote', N'What to do: Ask what they like and if we can use a quote or their logo.

Done when: Answer noted.

Week 20 · Sales · This month: May: build, test and go live with the client', N'Answer noted.', '2027-05-19', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: Write an outreach email version', N'What to do: Your version.

Done when: Version shared.

Week 20 · Sales · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Version shared.', '2027-05-19', 1.0, 3),
(N'INTERN1', N'CC', N'Build: Fix first-week live issues', N'What to do: Fix anything urgent from go-live.

Done when: Urgent issues fixed.

Week 20 · Build · This month: May: build, test and go live with the client', N'Urgent issues fixed.', '2027-05-19', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Write an outreach email version', N'What to do: Your version.

Done when: Version shared.

Week 20 · Sales · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Version shared.', '2027-05-19', 1.0, 3),
(N'INTERN2', N'CC', N'Test: Daily count check', N'What to do: Compare our counts with the client''s each day.

Done when: Numbers match or gaps reported.

Week 20 · Test · This month: May: build, test and go live with the client', N'Numbers match or gaps reported.', '2027-05-19', 3.5, 2),
(N'QA', N'CC', N'Sales: Write an outreach email version', N'What to do: Your version.

Done when: Version shared.

Week 20 · Sales · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Version shared.', '2027-05-19', 1.0, 3),
(N'QA', N'CC', N'Test: Daily count check with Sricharan', N'What to do: Our counts vs the client''s.

Done when: Numbers match or gaps reported.

Week 20 · Test · This month: May: build, test and go live with the client', N'Numbers match or gaps reported.', '2027-05-19', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Invoice the next milestone', N'What to do: Send the invoice; record it; check the payment arrives with the export paperwork (FIRC or e-BRC).

Done when: Invoice sent; payment tracked.

Week 20 · Money · This month: May: build, test and go live with the client', N'Invoice sent; payment tracked.', '2027-05-20', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Check live numbers daily', N'What to do: Compare messages sent vs received with the client every day this week.

Done when: Numbers match or gaps explained.

Week 20 · Test · This month: May: build, test and go live with the client', N'Numbers match or gaps explained.', '2027-05-20', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Weekly lead report', N'What to do: Numbers and next steps.

Done when: Report shared.

Week 20 · Market · This month: May: build, test and go live with the client', N'Report shared.', '2027-05-20', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 20 · Market · This month: May: build, test and go live with the client', N'Post published.', '2027-05-20', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Friday: founders'' check-in', N'What to do: What we learned from the first client.

Done when: Notes saved.

Week 20 · Review · This month: May: build, test and go live with the client', N'Notes saved.', '2027-05-21', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Share go-live lessons.

Done when: Weekly note posted.

Week 20 · Review · This month: May: build, test and go live with the client', N'Weekly note posted.', '2027-05-21', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share go-live lessons.

Done when: Weekly note posted.

Week 20 · Review · This month: May: build, test and go live with the client', N'Weekly note posted.', '2027-05-21', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 20 · Review · This month: May: build, test and go live with the client', N'Notes saved.', '2027-05-21', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Publish the "how we did it" story', N'What to do: Short story on the website and LinkedIn (client name only if allowed).

Done when: Story live.

Week 21 · Market · This month: May: build, test and go live with the client', N'Story live.', '2027-05-24', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Make the client work reusable', N'What to do: Turn what you built for this client into settings or templates we can reuse for the next client.

Done when: Next client can start from a template.

Week 21 · Build · This month: May: build, test and go live with the client', N'Next client can start from a template.', '2027-05-24', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test the reusable template', N'What to do: Set up a new fake client from the template and run tests.

Done when: Template works or bugs logged.

Week 21 · Test · This month: May: build, test and go live with the client', N'Template works or bugs logged.', '2027-05-24', 4.5, 2),
(N'QA', N'CC', N'Market: Edit the "how we did it" story', N'What to do: Make it short and clear; add images.

Done when: Story ready for Upender.

Week 21 · Market · This month: May: build, test and go live with the client', N'Story ready for Upender.', '2027-05-24', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: LinkedIn post: our first US go-live', N'What to do: What we did and what we learned (client name only if allowed).

Done when: Post published.

Week 21 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Post published.', '2027-05-25', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Ask the client about more work', N'What to do: Other systems they need to connect? Referrals?

Done when: Answer noted in the CRM.

Week 21 · Sales · This month: May: build, test and go live with the client', N'Answer noted in the CRM.', '2027-05-25', 3.0, 3),
(N'INTERN1', N'CC', N'Market: Share the go-live post', N'What to do: 2 lines about your part.

Done when: Shared.

Week 21 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Shared.', '2027-05-25', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Clean up the code', N'What to do: Remove dead code, clear names, comments on tricky parts.

Done when: Clean-up merged.

Week 21 · Build · This month: May: build, test and go live with the client', N'Clean-up merged.', '2027-05-25', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Share the go-live post', N'What to do: 2 lines about your part.

Done when: Shared.

Week 21 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Shared.', '2027-05-25', 1.0, 2),
(N'INTERN2', N'CC', N'Market: Help with the "how we did it" story', N'What to do: Add screenshots and simple numbers.

Done when: Story ready for Upender.

Week 21 · Market · This month: May: build, test and go live with the client', N'Story ready for Upender.', '2027-05-25', 3.5, 2),
(N'QA', N'CC', N'Market: Share and comment on the go-live post', N'What to do: Add your view as the tester.

Done when: Shared.

Week 21 · Market · Weekly growth task (about 1 hour) · This month: May: build, test and go live with the client', N'Shared.', '2027-05-25', 1.0, 2),
(N'QA', N'CC', N'Test: Test the reusable template', N'What to do: With Sricharan.

Done when: Results logged.

Week 21 · Test · This month: May: build, test and go live with the client', N'Results logged.', '2027-05-25', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Send the story to 20 leads', N'What to do: Personal note with the link.

Done when: 20 sent.

Week 21 · Sales · This month: May: build, test and go live with the client', N'20 sent.', '2027-05-26', 3.0, 3),
(N'INTERN1', N'CC', N'Market: Write a short "how we did it" story', N'What to do: One page: the client''s problem, what we connected, how long it took (no client names unless allowed).

Done when: Draft shared with Upender for marketing.

Week 21 · Market · This month: May: build, test and go live with the client', N'Draft shared with Upender for marketing.', '2027-05-26', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Follow up look-alike leads', N'What to do: Send approved emails; update the CRM.

Done when: CRM up to date.

Week 21 · Market · This month: May: build, test and go live with the client', N'CRM up to date.', '2027-05-26', 4.5, 2),
(N'QA', N'CC', N'Market: Plan the next 4 weeks of LinkedIn posts', N'What to do: Draft 4 posts.

Done when: Drafts ready.

Week 21 · Market · This month: May: build, test and go live with the client', N'Drafts ready.', '2027-05-26', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Close May books', N'What to do: Record entries; check cash.

Done when: May books done.

Week 21 · Money · This month: May: build, test and go live with the client', N'May books done.', '2027-05-27', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Add tests for the reusable templates', N'What to do: Tests for the template so it does not break.

Done when: Tests pass.

Week 21 · Test · This month: May: build, test and go live with the client', N'Tests pass.', '2027-05-27', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Small coding task', N'What to do: Take a small task from Summith''s list.

Done when: Merged.

Week 21 · Build · This month: May: build, test and go live with the client', N'Merged.', '2027-05-27', 4.5, 2),
(N'QA', N'CC', N'Test: Write a simple support process', N'What to do: How a client reports a problem, how fast we answer, who answers.

Done when: Support process shared with Upender.

Week 21 · Test · This month: May: build, test and go live with the client', N'Support process shared with Upender.', '2027-05-27', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Month 5 reviews with both interns', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 21 · Team · This month: May: build, test and go live with the client', N'Notes saved.', '2027-05-28', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Month 5 review', N'What to do: Talk about go-live and your growth.

Done when: Month 5 review notes saved.

Week 21 · Review · This month: May: build, test and go live with the client', N'Month 5 review notes saved.', '2027-05-28', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Month 5 review', N'What to do: Talk about your growth.

Done when: Month 5 review notes saved.

Week 21 · Review · This month: May: build, test and go live with the client', N'Month 5 review notes saved.', '2027-05-28', 4.5, 2),
(N'QA', N'OPS', N'Team: Month 5 reviews with both interns (with Upender)', N'What to do: 20 minutes each.

Done when: Notes saved.

Week 21 · Team · This month: May: build, test and go live with the client', N'Notes saved.', '2027-05-28', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Pay May stipends and file GST', N'What to do: Pay by the 5th, record; file GST.

Done when: Done and recorded.

Week 22 · Money · This month: May: build, test and go live with the client', N'Done and recorded.', '2027-05-31', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Support: weekly check of the client''s messages', N'What to do: Look for failures, slow times, odd data. Fix or report.

Done when: Weekly check note shared.

Week 22 · Build · This month: May: build, test and go live with the client', N'Weekly check note shared.', '2027-05-31', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Support: weekly live check', N'What to do: Check failures and odd data in the client''s live flow.

Done when: Weekly check note shared.

Week 22 · Test · This month: May: build, test and go live with the client', N'Weekly check note shared.', '2027-05-31', 4.5, 2),
(N'QA', N'CC', N'Test: Weekly live support check', N'What to do: Review the client''s live flow with Sricharan.

Done when: Note shared.

Week 22 · Test · This month: May: build, test and go live with the client', N'Note shared.', '2027-05-31', 3.0, 2),
(N'FOUNDER', N'VC', N'Product: Plan VisionCare and AMS sales in India', N'What to do: Who buys each one in India, and how (eye hospitals, optical chains, city corporations, GeM).

Done when: One page.

Week 22 · Product · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'One page.', '2027-06-01', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Second client: push the warmest lead', N'What to do: Send the pilot offer with the story as proof.

Done when: Offer sent.

Week 22 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'Offer sent.', '2027-06-01', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: List 10 US clinics or labs for CareConnect', N'What to do: Find 10 small US clinics or labs that may need HL7/FHIR integration. Add each to the CRM with a contact if you can.

Done when: 10 in the CRM.

Week 22 · Product · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'10 in the CRM.', '2027-06-01', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Second lead''s sample messages', N'What to do: Try the next lead''s sample messages with the template. Note gaps.

Done when: Gap list shared with Upender.

Week 22 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Gap list shared with Upender.', '2027-06-01', 3.5, 2),
(N'INTERN2', N'VC', N'Product: List 20 optical shops in Hyderabad', N'What to do: For VisionCare later.

Done when: 20 in the CRM.

Week 22 · Product · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'20 in the CRM.', '2027-06-01', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Test the second lead''s sample messages', N'What to do: Run their samples through the demo.

Done when: Results shared with Summith.

Week 22 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Results shared with Summith.', '2027-06-01', 3.5, 2),
(N'QA', N'VC', N'Product: List 20 eye hospitals and optical chains in Telangana', N'What to do: For VisionCare later.

Done when: 20 in the CRM.

Week 22 · Product · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'20 in the CRM.', '2027-06-01', 1.0, 2),
(N'QA', N'CC', N'Test: Test the second lead''s samples', N'What to do: With Sricharan.

Done when: Results shared.

Week 22 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Results shared.', '2027-06-01', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Calls with 3 leads', N'What to do: Book and run calls.

Done when: Notes in the CRM.

Week 22 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'Notes in the CRM.', '2027-06-03', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Close the gaps for the second lead', N'What to do: Fix the gaps so the demo uses their kind of data.

Done when: Their samples work in the demo.

Week 22 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Their samples work in the demo.', '2027-06-03', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Weekly lead report', N'What to do: Numbers and next steps.

Done when: Report shared.

Week 22 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Report shared.', '2027-06-03', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 22 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Post published.', '2027-06-03', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: pipeline review', N'What to do: Update the CRM.

Done when: CRM up to date.

Week 22 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'CRM up to date.', '2027-06-04', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show what you built.

Done when: Weekly note posted.

Week 22 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Weekly note posted.', '2027-06-04', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share this week''s work.

Done when: Weekly note posted.

Week 22 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Weekly note posted.', '2027-06-04', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 22 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-06-04', 3.0, 2),
(N'FOUNDER', N'CC', N'Learn: Look at VisionCare and Government AMS again', N'What to do: Decide when each restarts, based on the CareConnect pipeline and cash.

Done when: Decision written down.

Week 23 · Learn · This month: June: support the client, share the story, plan the next 6 months', N'Decision written down.', '2027-06-07', 3.0, 2),
(N'INTERN1', N'CC', N'Build: One improvement clients asked for', N'What to do: Build the top request from the client or leads.

Done when: Merged and tested.

Week 23 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Merged and tested.', '2027-06-07', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Test the new improvement', N'What to do: Test the feature Summith built.

Done when: Bugs logged or passed.

Week 23 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Bugs logged or passed.', '2027-06-07', 4.5, 2),
(N'QA', N'CC', N'Test: Release checklist on the new version', N'What to do: Before release to the client.

Done when: Passes.

Week 23 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Passes.', '2027-06-07', 3.0, 2),
(N'FOUNDER', N'CC', N'Advertise: Plan a free 30-minute online demo session', N'What to do: Topic: "Connect your lab or clinic data in weeks, not months". Pick a date in US morning hours.

Done when: Date and sign-up page ready.

Week 23 · Advertise · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Date and sign-up page ready.', '2027-06-08', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Second client follow-ups', N'What to do: Answer questions; send the contract.

Done when: Follow-ups sent.

Week 23 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'Follow-ups sent.', '2027-06-08', 3.0, 3),
(N'INTERN1', N'CC', N'Advertise: Prepare the live demo for the session', N'What to do: Demo runs smoothly with made-up data.

Done when: Demo ready.

Week 23 · Advertise · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Demo ready.', '2027-06-08', 1.0, 2),
(N'INTERN1', N'CC', N'Build: Support: weekly check of the client''s messages', N'What to do: Same weekly check as last week.

Done when: Weekly check note shared.

Week 23 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Weekly check note shared.', '2027-06-08', 3.5, 2),
(N'INTERN2', N'CC', N'Advertise: Invite 25 leads to the session', N'What to do: Personal invites from the CRM.

Done when: 25 invites sent.

Week 23 · Advertise · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'25 invites sent.', '2027-06-08', 1.0, 2),
(N'INTERN2', N'CC', N'Test: Support: weekly live check', N'What to do: Same check as last week.

Done when: Note shared.

Week 23 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Note shared.', '2027-06-08', 3.5, 2),
(N'QA', N'CC', N'Advertise: Make the invite post and email', N'What to do: Picture and text for the session.

Done when: Invite ready.

Week 23 · Advertise · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Invite ready.', '2027-06-08', 1.0, 2),
(N'QA', N'CC', N'Test: Weekly live support check', N'What to do: Same as last week.

Done when: Note shared.

Week 23 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Note shared.', '2027-06-08', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Plan CareConnect for the next 6 months', N'What to do: What to build next, based on what clients asked.

Done when: Short list agreed with the QA founder.

Week 23 · Product · This month: June: support the client, share the story, plan the next 6 months', N'Short list agreed with the QA founder.', '2027-06-09', 3.0, 2),
(N'INTERN1', N'CC', N'Test: Full test before the next release', N'What to do: Run the checklist on the latest version.

Done when: Checklist passes.

Week 23 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Checklist passes.', '2027-06-09', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Help with a LinkedIn post', N'What to do: 5 lines on what you learned testing a real US integration.

Done when: Draft shared with the QA founder.

Week 23 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Draft shared with the QA founder.', '2027-06-09', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 23 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Post published.', '2027-06-09', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: LinkedIn post: 6 months of building in public', N'What to do: What we learned.

Done when: Post published.

Week 23 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Post published.', '2027-06-10', 3.0, 2),
(N'INTERN1', N'CC', N'Market: Help with a LinkedIn post about the integration', N'What to do: 5 lines and 1 screenshot (no real data).

Done when: Draft shared with the QA founder.

Week 23 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Draft shared with the QA founder.', '2027-06-10', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Small coding task', N'What to do: Take a small task.

Done when: Merged.

Week 23 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Merged.', '2027-06-10', 4.5, 2),
(N'QA', N'OPS', N'Team: One-on-one with each intern', N'What to do: Blockers and what they want next.

Done when: Notes saved.

Week 23 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-06-10', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: pipeline review', N'What to do: Update the CRM.

Done when: CRM up to date.

Week 23 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'CRM up to date.', '2027-06-11', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show this week''s work.

Done when: Weekly note posted.

Week 23 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Weekly note posted.', '2027-06-11', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share this week''s work.

Done when: Weekly note posted.

Week 23 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Weekly note posted.', '2027-06-11', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 23 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-06-11', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Decide on the interns after June', N'What to do: Full-time offer, extend or end with a certificate. Talk with the QA founder.

Done when: Decision made for each intern.

Week 24 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Decision made for each intern.', '2027-06-14', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Clear your bug list', N'What to do: Close every open bug you own.

Done when: Your bug list is empty or agreed to move.

Week 24 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Your bug list is empty or agreed to move.', '2027-06-14', 4.5, 2);

INSERT INTO #Plan (Person, ProjectCode, Title, Description, AcceptanceCriteria, TaskDate, EstimatedHours, Priority) VALUES
(N'INTERN2', N'CC', N'Test: Clean up the test cases', N'What to do: Remove old ones, update the rest, make them easy to follow.

Done when: Test set tidy and current.

Week 24 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Test set tidy and current.', '2027-06-14', 4.5, 2),
(N'QA', N'OPS', N'Team: Write each intern''s review notes', N'What to do: Strengths, what to improve, examples.

Done when: Review notes ready for Upender.

Week 24 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Review notes ready for Upender.', '2027-06-14', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Run the online demo session', N'What to do: Present, answer questions, offer a follow-up call.

Done when: Session done; follow-ups booked.

Week 24 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Session done; follow-ups booked.', '2027-06-15', 1.0, 3),
(N'FOUNDER', N'OPS', N'Money: Plan the next 6 months of money', N'What to do: Cash in bank, expected income, spend. Decide if a CA is needed from July.

Done when: Simple money plan written.

Week 24 · Money · This month: June: support the client, share the story, plan the next 6 months', N'Simple money plan written.', '2027-06-15', 3.0, 3),
(N'INTERN1', N'CC', N'Sales: Answer technical questions in the session', N'What to do: Help Upender with technical questions.

Done when: Done.

Week 24 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Done.', '2027-06-15', 1.0, 3),
(N'INTERN1', N'CC', N'Build: Update the handbook and runbook', N'What to do: Make sure someone new can run and support CareConnect from your notes alone.

Done when: Docs up to date.

Week 24 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Docs up to date.', '2027-06-15', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Invite 25 more leads and track sign-ups', N'What to do: Track who signed up and who came.

Done when: List in the CRM.

Week 24 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'List in the CRM.', '2027-06-15', 1.0, 3),
(N'INTERN2', N'CC', N'Market: Clean up the CRM', N'What to do: Every lead has a status and next step.

Done when: CRM clean.

Week 24 · Market · This month: June: support the client, share the story, plan the next 6 months', N'CRM clean.', '2027-06-15', 3.5, 2),
(N'QA', N'CC', N'Sales: Follow up everyone who joined', N'What to do: Thank-you note and a call link.

Done when: Follow-ups sent.

Week 24 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Follow-ups sent.', '2027-06-15', 1.0, 3),
(N'QA', N'CC', N'Test: Tidy the test cases and checklists', N'What to do: So the next people can use them.

Done when: Test docs current.

Week 24 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Test docs current.', '2027-06-15', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Weekly client update and pipeline review', N'What to do: Client check-in and CRM update.

Done when: Done.

Week 24 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'Done.', '2027-06-17', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Swap: review Sricharan''s tests', N'What to do: Read Sricharan''s test cases and add what is missing.

Done when: Comments shared.

Week 24 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Comments shared.', '2027-06-17', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Swap: review Summith''s automatic tests', N'What to do: Suggest missing cases.

Done when: Comments shared.

Week 24 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Comments shared.', '2027-06-17', 4.5, 2),
(N'QA', N'CC', N'Test: Weekly live support check', N'What to do: Same as before.

Done when: Note shared.

Week 24 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Note shared.', '2027-06-17', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Friday: founders'' check-in', N'What to do: Agree the next 6-month goals.

Done when: Notes saved.

Week 24 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-06-18', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Friday: show and tell', N'What to do: Show this week''s work.

Done when: Weekly note posted.

Week 24 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Weekly note posted.', '2027-06-18', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: show and tell', N'What to do: Share this week''s work.

Done when: Weekly note posted.

Week 24 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Weekly note posted.', '2027-06-18', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 24 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-06-18', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Write intern certificates and feedback', N'What to do: Certificates and written feedback for both interns.

Done when: Ready to hand over.

Week 25 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Ready to hand over.', '2027-06-21', 3.0, 2),
(N'INTERN1', N'CC', N'Market: Prepare your final demo', N'What to do: Plan a 15-minute demo of your 6 months of work.

Done when: Demo plan ready.

Week 25 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Demo plan ready.', '2027-06-21', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Prepare your final demo', N'What to do: 15 minutes on your testing and leads work.

Done when: Demo plan ready.

Week 25 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Demo plan ready.', '2027-06-21', 4.5, 2),
(N'QA', N'OPS', N'Team: Help interns prepare final demos', N'What to do: Watch practice runs; give feedback.

Done when: Both practised.

Week 25 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Both practised.', '2027-06-21', 3.0, 2),
(N'FOUNDER', N'CC', N'Market: Write what worked in marketing', N'What to do: Which posts, ads and messages brought leads.

Done when: One page.

Week 25 · Market · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'One page.', '2027-06-22', 1.0, 2),
(N'FOUNDER', N'CC', N'Sales: Calls with leads', N'What to do: Keep the pipeline moving.

Done when: Notes in the CRM.

Week 25 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'Notes in the CRM.', '2027-06-22', 3.0, 3),
(N'INTERN1', N'CC', N'Market: Write your top marketing lesson', N'What to do: One paragraph.

Done when: Shared.

Week 25 · Market · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Shared.', '2027-06-22', 1.0, 2),
(N'INTERN1', N'CC', N'Learn: Write your 6-month learning story', N'What to do: What you knew on day 1, what you know now, what you want to learn next.

Done when: Learning story shared.

Week 25 · Learn · This month: June: support the client, share the story, plan the next 6 months', N'Learning story shared.', '2027-06-22', 3.5, 2),
(N'INTERN2', N'CC', N'Market: Write your top marketing lesson', N'What to do: One paragraph.

Done when: Shared.

Week 25 · Market · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Shared.', '2027-06-22', 1.0, 2),
(N'INTERN2', N'CC', N'Learn: Write your 6-month learning story', N'What to do: What you knew, what you know now, what next.

Done when: Story shared.

Week 25 · Learn · This month: June: support the client, share the story, plan the next 6 months', N'Story shared.', '2027-06-22', 3.5, 2),
(N'QA', N'CC', N'Market: Add the numbers', N'What to do: Followers, leads, calls, ad cost per lead.

Done when: Numbers added.

Week 25 · Market · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Numbers added.', '2027-06-22', 1.0, 2),
(N'QA', N'CC', N'Test: Final full test of CareConnect', N'What to do: Release checklist on the live version.

Done when: Passes.

Week 25 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Passes.', '2027-06-22', 3.0, 2),
(N'FOUNDER', N'CC', N'Product: Write the next 6-month plan', N'What to do: One page with goals for July to December.

Done when: Plan shared.

Week 25 · Product · This month: June: support the client, share the story, plan the next 6 months', N'Plan shared.', '2027-06-23', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Hand over open work', N'What to do: List open items with notes for whoever picks them up.

Done when: Handover list shared.

Week 25 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Handover list shared.', '2027-06-23', 4.5, 2),
(N'INTERN2', N'CC', N'Test: Final full test of CareConnect', N'What to do: Run the checklist on the live version.

Done when: Checklist passes.

Week 25 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Checklist passes.', '2027-06-23', 4.5, 2),
(N'QA', N'CC', N'Learn: Write what we learned about quality in 6 months', N'What to do: One page for the next plan.

Done when: Shared with Upender.

Week 25 · Learn · This month: June: support the client, share the story, plan the next 6 months', N'Shared with Upender.', '2027-06-23', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Close June books', N'What to do: Record entries; check cash.

Done when: June books done.

Week 25 · Money · This month: June: support the client, share the story, plan the next 6 months', N'June books done.', '2027-06-24', 3.0, 3),
(N'INTERN1', N'CC', N'Test: Final full test of CareConnect', N'What to do: Run the checklist on the live version.

Done when: Checklist passes.

Week 25 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Checklist passes.', '2027-06-24', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Hand over leads', N'What to do: List hot leads with notes for Upender.

Done when: Handover list shared.

Week 25 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Handover list shared.', '2027-06-24', 4.5, 2),
(N'QA', N'CC', N'Market: Post this week''s LinkedIn post', N'What to do: From the drafts.

Done when: Post published.

Week 25 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Post published.', '2027-06-24', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Friday: pipeline review', N'What to do: Update the CRM.

Done when: CRM up to date.

Week 25 · Sales · This month: June: support the client, share the story, plan the next 6 months', N'CRM up to date.', '2027-06-25', 3.0, 3),
(N'INTERN1', N'CC', N'Review: Friday: final demo practice', N'What to do: Practise with the QA founder.

Done when: Demo practised.

Week 25 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Demo practised.', '2027-06-25', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: final demo practice', N'What to do: Practise with the QA founder.

Done when: Demo practised.

Week 25 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Demo practised.', '2027-06-25', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: weekly review with the interns', N'What to do: Show and tell.

Done when: Notes saved.

Week 25 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-06-25', 3.0, 2),
(N'FOUNDER', N'OPS', N'Team: Interns'' final demos', N'What to do: Watch both final demos and give feedback.

Done when: Done.

Week 26 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Done.', '2027-06-28', 3.0, 2),
(N'INTERN1', N'CC', N'Market: Final demo to both founders', N'What to do: Show your 6 months of work.

Done when: Demo done.

Week 26 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Demo done.', '2027-06-28', 4.5, 2),
(N'INTERN2', N'CC', N'Market: Final demo to both founders', N'What to do: Show your 6 months of work.

Done when: Demo done.

Week 26 · Market · This month: June: support the client, share the story, plan the next 6 months', N'Demo done.', '2027-06-28', 4.5, 2),
(N'QA', N'OPS', N'Team: Interns'' final demos', N'What to do: Watch both and give feedback.

Done when: Done.

Week 26 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Done.', '2027-06-28', 3.0, 2),
(N'FOUNDER', N'CC', N'Sales: Plan the next 6 months of marketing and sales', N'What to do: Goals, channels and who does what.

Done when: Plan shared.

Week 26 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Plan shared.', '2027-06-29', 1.0, 3),
(N'FOUNDER', N'OPS', N'Team: Final reviews with both interns', N'What to do: 30 minutes each; hand over certificates.

Done when: Reviews done; certificates given.

Week 26 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Reviews done; certificates given.', '2027-06-29', 3.0, 2),
(N'INTERN1', N'CC', N'Sales: Hand over your leads with notes', N'What to do: Every lead you found has a status and next step.

Done when: Handed over.

Week 26 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Handed over.', '2027-06-29', 1.0, 3),
(N'INTERN1', N'CC', N'Review: Final review with the founders', N'What to do: Feedback both ways and what comes next.

Done when: Review notes saved in the ERP.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Review notes saved in the ERP.', '2027-06-29', 3.5, 2),
(N'INTERN2', N'CC', N'Sales: Hand over your leads with notes', N'What to do: Every lead you found has a status and next step.

Done when: Handed over.

Week 26 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Handed over.', '2027-06-29', 1.0, 3),
(N'INTERN2', N'CC', N'Review: Final review with the founders', N'What to do: Feedback both ways and what comes next.

Done when: Review notes saved in the ERP.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Review notes saved in the ERP.', '2027-06-29', 3.5, 2),
(N'QA', N'CC', N'Sales: Agree the marketing calendar for July', N'What to do: Posts, ads and events for July.

Done when: Calendar ready.

Week 26 · Sales · Weekly growth task (about 1 hour) · This month: June: support the client, share the story, plan the next 6 months', N'Calendar ready.', '2027-06-29', 1.0, 3),
(N'QA', N'OPS', N'Team: Final reviews with both interns (with Upender)', N'What to do: 30 minutes each.

Done when: Done.

Week 26 · Team · This month: June: support the client, share the story, plan the next 6 months', N'Done.', '2027-06-29', 3.0, 2),
(N'FOUNDER', N'OPS', N'Money: Pay June stipends (due by 5 July)', N'What to do: Pay and record in the ERP.

Done when: Paid and recorded.

Week 26 · Money · This month: June: support the client, share the story, plan the next 6 months', N'Paid and recorded.', '2027-06-30', 3.0, 3),
(N'INTERN1', N'CC', N'Build: Close all your open tasks in the ERP', N'What to do: Mark done, or move with a note, every task you own.

Done when: No open tasks without a note.

Week 26 · Build · This month: June: support the client, share the story, plan the next 6 months', N'No open tasks without a note.', '2027-06-30', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Close all your open tasks in the ERP', N'What to do: Mark done, or move with a note.

Done when: No open tasks without a note.

Week 26 · Build · This month: June: support the client, share the story, plan the next 6 months', N'No open tasks without a note.', '2027-06-30', 4.5, 2),
(N'QA', N'CC', N'Test: Hand over the test docs', N'What to do: Make sure all test docs are in the shared folder and the repo.

Done when: Handed over.

Week 26 · Test · This month: June: support the client, share the story, plan the next 6 months', N'Handed over.', '2027-06-30', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: 6-month review with the QA founder', N'What to do: What worked, what did not, what changes.

Done when: Notes saved.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-07-01', 3.0, 2),
(N'INTERN1', N'CC', N'Build: Hand over access and files', N'What to do: All code merged and files in the shared folder.

Done when: Nothing important is only on your laptop.

Week 26 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Nothing important is only on your laptop.', '2027-07-01', 4.5, 2),
(N'INTERN2', N'CC', N'Build: Hand over files', N'What to do: All files in the shared folder, test sets in the repo.

Done when: Nothing important only on your laptop.

Week 26 · Build · This month: June: support the client, share the story, plan the next 6 months', N'Nothing important only on your laptop.', '2027-07-01', 4.5, 2),
(N'QA', N'OPS', N'Review: 6-month review with Upender', N'What to do: What worked, what did not.

Done when: Notes saved.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Notes saved.', '2027-07-01', 3.0, 2),
(N'FOUNDER', N'OPS', N'Review: Friday: load next month''s tasks in the ERP', N'What to do: Put July''s tasks in the ERP.

Done when: July tasks loaded.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'July tasks loaded.', '2027-07-02', 3.0, 2),
(N'INTERN1', N'CC', N'Review: Last day: certificate and thank you', N'What to do: Collect your internship certificate.

Done when: Certificate given.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Certificate given.', '2027-07-02', 4.5, 2),
(N'INTERN2', N'CC', N'Review: Friday: wrap-up', N'What to do: Last weekly note.

Done when: Weekly note posted.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Weekly note posted.', '2027-07-02', 4.5, 2),
(N'QA', N'OPS', N'Review: Friday: plan July with Upender', N'What to do: Agree July tasks for everyone.

Done when: July plan agreed.

Week 26 · Review · This month: June: support the client, share the story, plan the next 6 months', N'July plan agreed.', '2027-07-02', 3.0, 2),
(N'INTERN2', N'CC', N'Review: Last day: certificate and thank you', N'What to do: Collect your internship certificate.

Done when: Certificate given.

Week 27 · Review · This month: June: support the client, share the story, plan the next 6 months', N'Certificate given.', '2027-07-05', 4.5, 2);

BEGIN TRANSACTION;

/* ---------- company ---------- */
DECLARE @CompanyId bigint = (SELECT TOP 1 Id FROM Organization.Companies ORDER BY Id);
IF @CompanyId IS NULL THROW 50001, 'No company found. Finish the ERP setup wizard first.', 1;

/* ---------- 1. delete the tasks of earlier task-plan scripts ---------- */
DECLARE @Old TABLE (Id bigint PRIMARY KEY);
INSERT @Old SELECT Id FROM Projects.WorkItems
WHERE CompanyId = @CompanyId AND CreatedBy IN (N'sql:team-task-plan-2027', N'sql:team-task-plan-2027-v2', N'sql:team-task-plan-2027-v3');

UPDATE Projects.TimesheetEntrys SET WorkItemId = NULL WHERE WorkItemId IN (SELECT Id FROM @Old);
UPDATE Projects.WorkItems SET ParentId = NULL WHERE ParentId IN (SELECT Id FROM @Old) AND Id NOT IN (SELECT Id FROM @Old);
DELETE FROM Projects.WorkItemComments WHERE WorkItemId IN (SELECT Id FROM @Old);
DELETE FROM Projects.WorkItems WHERE Id IN (SELECT Id FROM @Old);
DECLARE @Deleted int = @@ROWCOUNT;
PRINT N'Deleted ' + CAST(@Deleted AS nvarchar(10)) + N' tasks from the earlier plan.';

/* the old stand-alone "Marketing and sales" project (MKT) made by an earlier plan is retired:
   marketing now lives inside each product project. It is only removed when nothing else uses it. */
UPDATE p SET IsDeleted = 1
FROM Projects.Projects p
WHERE p.CompanyId = @CompanyId AND p.IsDeleted = 0 AND p.Code = N'MKT' AND p.CreatedBy LIKE N'sql:team-task-plan-2027%'
  AND NOT EXISTS (SELECT 1 FROM Projects.WorkItems w WHERE w.ProjectId = p.Id)
  AND NOT EXISTS (SELECT 1 FROM Projects.TimesheetEntrys t WHERE t.ProjectId = p.Id);
UPDATE m SET IsDeleted = 1
FROM Projects.ProjectMembers m JOIN Projects.Projects p ON p.Id = m.ProjectId
WHERE p.CompanyId = @CompanyId AND p.Code = N'MKT' AND p.IsDeleted = 1 AND m.IsDeleted = 0 AND m.CreatedBy LIKE N'sql:team-task-plan-2027%';

/* task keys: start again after the highest key still in use */
UPDATE s SET [Next] = x.NextFree
FROM Platform.NumberSequences s
CROSS APPLY (SELECT ISNULL(MAX(v.Num), 0) + 1 AS NextFree
             FROM (SELECT TRY_CAST(SUBSTRING(w.[Key], LEN(s.Prefix) + 2, 20) AS int) AS Num
                   FROM Projects.WorkItems w WHERE w.CompanyId = @CompanyId AND w.[Key] LIKE s.Prefix + N'-%') v) x
WHERE s.CompanyId = @CompanyId AND s.[Year] = 0 AND s.Prefix IN (N'CC', N'OPS', N'MKT', N'VC', N'AMS');

/* ---------- people ---------- */
DECLARE @Founder bigint = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @FounderFirstName ORDER BY Id);
IF @Founder IS NULL SET @Founder = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND EmploymentType = 1 ORDER BY Id);
IF @Founder IS NULL THROW 50002, 'Founder employee not found. Check @FounderFirstName.', 1;

DECLARE @Qa bigint = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND @QaFirstName IS NOT NULL AND FirstName = @QaFirstName ORDER BY Id);
IF @Qa IS NULL SET @Qa = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND EmploymentType = 1 AND Id <> @Founder ORDER BY Id);
IF @Qa IS NULL THROW 50003, 'QA manager not found. Add the second founder under HR > Employees (type Founder) or set @QaFirstName.', 1;

/* employee codes come from the ERP's numbering table (prefix ARS) */
IF NOT EXISTS (SELECT 1 FROM Platform.NumberSequences WHERE CompanyId = @CompanyId AND Prefix = N'ARS' AND [Year] = 0)
    INSERT Platform.NumberSequences (CompanyId, Prefix, [Year], [Next])
    SELECT @CompanyId, N'ARS', 0, ISNULL(MAX(TRY_CAST(SUBSTRING(EmployeeCode, 5, 10) AS int)), 0) + 1 FROM HR.Employees WHERE CompanyId = @CompanyId AND EmployeeCode LIKE N'ARS-%';

DECLARE @Interns TABLE (Person varchar(10), FirstName nvarchar(100), Joining date);
INSERT @Interns VALUES ('INTERN1', @Intern1FirstName, '2027-01-04'), ('INTERN2', @Intern2FirstName, '2027-01-06');
DECLARE @p varchar(10), @fn nvarchar(100), @jd date, @n int;
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT Person, FirstName, Joining FROM @Interns;
OPEN c; FETCH NEXT FROM c INTO @p, @fn, @jd;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @fn)
    BEGIN
        UPDATE Platform.NumberSequences SET @n = [Next], [Next] = [Next] + 1 WHERE CompanyId = @CompanyId AND Prefix = N'ARS' AND [Year] = 0;
        INSERT HR.Employees (EmployeeCode, FirstName, EmploymentType, EmploymentStatus, JoiningDate, CostRatePerHour, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
        VALUES (N'ARS-' + RIGHT(N'0000' + CAST(@n AS nvarchar(10)), 4), @fn, 3 /*Intern*/, 2 /*Onboarding*/, @jd, 0, @By, @Now, @CompanyId, 0);
        PRINT N'Created employee ' + @fn;
    END
    FETCH NEXT FROM c INTO @p, @fn, @jd;
END
CLOSE c; DEALLOCATE c;

DECLARE @People TABLE (Person varchar(10) PRIMARY KEY, EmployeeId bigint NOT NULL, ReporterId bigint NOT NULL);
INSERT @People VALUES ('FOUNDER', @Founder, @Founder), ('QA', @Qa, @Founder),
    ('INTERN1', (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @Intern1FirstName ORDER BY Id), @Qa),
    ('INTERN2', (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @Intern2FirstName ORDER BY Id), @Qa);

/* ---------- projects (created only if missing) ---------- */
DECLARE @Projects TABLE (Code nvarchar(20), Name nvarchar(200), Category int, Descr nvarchar(400));
INSERT @Projects VALUES
  (N'CC',  N'CareConnect',        1, N'Healthcare integration product (HL7 and FHIR) for US clinics, labs and health apps.'),
  (N'OPS', N'Company operations', 3, N'Founders'' money, team and review work.'),
  (N'VC',  N'VisionCare',         1, N'Eye clinic and optical shop product. Development paused; product learning and India leads only.'),
  (N'AMS', N'Government AMS',     1, N'Government asset and advertisement management product. Founders only; interns only when the QA manager assigns.');
INSERT Projects.Projects (Code, Name, Description, Category, ProjectManagerId, StartDate, ExpectedEndDate, Status, Priority, Methodology, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
SELECT p.Code, p.Name, p.Descr, p.Category, @Founder, '2027-01-04', '2027-07-05', 2 /*Active*/, 3 /*High*/, CASE WHEN p.Code = N'OPS' THEN 2 ELSE 1 END, @By, @Now, @CompanyId, 0
FROM @Projects p
WHERE NOT EXISTS (SELECT 1 FROM Projects.Projects x WHERE x.CompanyId = @CompanyId AND x.IsDeleted = 0 AND x.Code = p.Code);

/* ---------- project members (added only if missing) ---------- */
DECLARE @Members TABLE (Code nvarchar(20), Person varchar(10), Role int, FromDate date);
INSERT @Members VALUES
  (N'OPS', 'FOUNDER', 1, '2027-01-04'), (N'OPS', 'QA', 4, '2027-01-04'),
  (N'CC', 'FOUNDER', 1, '2027-01-04'), (N'CC', 'QA', 4, '2027-01-04'),
  (N'CC', 'INTERN1', 6, '2027-01-04'), (N'CC', 'INTERN2', 6, '2027-01-06'),
  (N'VC', 'FOUNDER', 1, '2027-01-04'), (N'VC', 'QA', 4, '2027-01-04'),
  (N'VC', 'INTERN1', 6, '2027-01-04'), (N'VC', 'INTERN2', 6, '2027-01-06'),
  (N'AMS', 'FOUNDER', 1, '2027-01-04'), (N'AMS', 'QA', 4, '2027-01-04');  -- no interns on AMS unless the QA manager adds them
INSERT Projects.ProjectMembers (ProjectId, EmployeeId, Role, AllocationPercent, FromDate, Billable, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
SELECT pr.Id, pe.EmployeeId, m.Role, 100, m.FromDate, 0, @By, @Now, @CompanyId, 0
FROM @Members m
JOIN @People pe ON pe.Person = m.Person
JOIN Projects.Projects pr ON pr.CompanyId = @CompanyId AND pr.IsDeleted = 0 AND pr.Code = m.Code
WHERE NOT EXISTS (SELECT 1 FROM Projects.ProjectMembers x WHERE x.CompanyId = @CompanyId AND x.IsDeleted = 0 AND x.ProjectId = pr.Id AND x.EmployeeId = pe.EmployeeId);

/* ---------- 2. insert the new tasks ---------- */
IF OBJECT_ID('tempdb..#New') IS NOT NULL DROP TABLE #New;
SELECT pl.*, pr.Id AS ProjectId, pr.Code AS Prefix, pe.EmployeeId, pe.ReporterId,
       ROW_NUMBER() OVER (PARTITION BY pr.Code ORDER BY pl.TaskDate, pl.Seq) AS RowInProject
INTO #New
FROM #Plan pl
JOIN @People pe ON pe.Person = pl.Person
JOIN Projects.Projects pr ON pr.CompanyId = @CompanyId AND pr.IsDeleted = 0 AND pr.Code = pl.ProjectCode;

/* task keys (CC-001, OPS-001, ...) use the ERP's own numbering */
INSERT Platform.NumberSequences (CompanyId, Prefix, [Year], [Next])
SELECT DISTINCT @CompanyId, n.Prefix, 0, 1 FROM #New n
WHERE NOT EXISTS (SELECT 1 FROM Platform.NumberSequences s WHERE s.CompanyId = @CompanyId AND s.Prefix = n.Prefix AND s.[Year] = 0);
UPDATE s SET [Next] = x.NextFree
FROM Platform.NumberSequences s
CROSS APPLY (SELECT ISNULL(MAX(v.Num), 0) + 1 AS NextFree
             FROM (SELECT TRY_CAST(SUBSTRING(w.[Key], LEN(s.Prefix) + 2, 20) AS int) AS Num
                   FROM Projects.WorkItems w WHERE w.CompanyId = @CompanyId AND w.[Key] LIKE s.Prefix + N'-%') v) x
WHERE s.CompanyId = @CompanyId AND s.[Year] = 0 AND s.Prefix IN (SELECT Prefix FROM #New) AND x.NextFree > s.[Next];

INSERT Projects.WorkItems ([Key], ProjectId, Type, Title, Description, AcceptanceCriteria, AssigneeId, ReporterId, StartDate, DueDate,
                           Priority, Status, EstimatedHours, ActualHours, ReviewStatus, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
SELECT n.Prefix + N'-' + CASE WHEN k.Num < 1000 THEN RIGHT(N'00' + CAST(k.Num AS nvarchar(10)), 3) ELSE CAST(k.Num AS nvarchar(10)) END,
       n.ProjectId, 4 /*Task*/, n.Title, n.Description, NULLIF(n.AcceptanceCriteria, N''), n.EmployeeId, n.ReporterId, n.TaskDate, n.TaskDate,
       n.Priority, 2 /*Assigned*/, n.EstimatedHours, 0, 0, @By, @Now, @CompanyId, 0
FROM #New n
JOIN Platform.NumberSequences s ON s.CompanyId = @CompanyId AND s.Prefix = n.Prefix AND s.[Year] = 0
CROSS APPLY (SELECT s.[Next] + n.RowInProject - 1 AS Num) k;

UPDATE s SET [Next] = s.[Next] + c.Cnt
FROM Platform.NumberSequences s
JOIN (SELECT Prefix, COUNT(*) AS Cnt FROM #New GROUP BY Prefix) c ON c.Prefix = s.Prefix
WHERE s.CompanyId = @CompanyId AND s.[Year] = 0;

COMMIT TRANSACTION;

SELECT @Deleted AS OldTasksDeleted;
SELECT pe.Person, e.FirstName + ISNULL(N' ' + e.LastName, N'') AS Name, n.Prefix AS Project, COUNT(*) AS TasksInserted
FROM #New n JOIN @People pe ON pe.Person = n.Person JOIN HR.Employees e ON e.Id = pe.EmployeeId
GROUP BY pe.Person, e.FirstName, e.LastName, n.Prefix ORDER BY pe.Person, n.Prefix;
