using AbhiRam.ERP.Domain.Common;

namespace AbhiRam.ERP.Application.Services;

public static class MakerChecker
{
    /// <summary>Nobody approves what they prepared. With two founders, one prepares and the other approves.</summary>
    public static void EnsureDifferent(string? makerUserId, string? checkerUserId)
    {
        if (string.IsNullOrEmpty(checkerUserId)) throw new ForbiddenException();
        if (string.Equals(makerUserId, checkerUserId, StringComparison.Ordinal))
            throw new BusinessRuleException("You prepared this record, so another authorised person must approve it.");
    }
}
