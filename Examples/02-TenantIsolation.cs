public static class Access
{
    public static bool CanAccess(int userTenant, int docTenant,
                                 bool isAdmin, bool isOwner)
    {
        return userTenant == docTenant && (isAdmin || isOwner);
    }

    [Prove]
    public static bool TenantIsolation(int userTenant, int docTenant,
                                       bool isAdmin, bool isOwner)
    {
        bool allowed = CanAccess(userTenant, docTenant, isAdmin, isOwner);
        return !allowed || userTenant == docTenant;
    }

    // A shortcut for admins accidentally bypasses the tenant check.
    public static bool WithAdminShortcut(int userTenant, int docTenant,
                                         bool isAdmin, bool isOwner)
    {
        return isAdmin || (userTenant == docTenant && isOwner);
    }

    [Prove]
    public static bool AdminShortcutIsolation(int userTenant, int docTenant,
                                              bool isAdmin, bool isOwner)
    {
        bool allowed = WithAdminShortcut(userTenant, docTenant, isAdmin, isOwner);
        return !allowed || userTenant == docTenant;
    }
}
