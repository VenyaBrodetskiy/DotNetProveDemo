public static class AccessProofs
{
    [Prove]
    public static bool TenantIsolation(
        int userTenant, int docTenant,
        bool isAdmin, bool isOwner)
    {
        bool allowed = Access.CanAccess(
            userTenant, docTenant, isAdmin, isOwner);

        return !allowed || userTenant == docTenant;
    }

    [Prove]
    public static bool OwnerAccess(int tenant, bool isAdmin)
        => Access.CanAccess(tenant, tenant, isAdmin, isOwner: true);

    [Prove]
    public static bool AdminAccess(int tenant, bool isOwner)
        => Access.CanAccess(tenant, tenant, isAdmin: true, isOwner: isOwner);

    [Prove]
    public static bool AdminShortcutIsolation(
        int userTenant, int docTenant,
        bool isAdmin, bool isOwner)
    {
        bool allowed = Access.WithAdminShortcut(
            userTenant, docTenant, isAdmin, isOwner);

        return !allowed || userTenant == docTenant;
    }
}
