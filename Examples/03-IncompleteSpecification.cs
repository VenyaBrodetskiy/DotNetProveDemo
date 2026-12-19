public static class IncompleteSpecification
{
    public static bool DenyAll(int userTenant, int docTenant,
                               bool isAdmin, bool isOwner) => false;

    [Prove]
    public static bool DenyAllIsolation(int userTenant, int docTenant,
                                        bool isAdmin, bool isOwner)
    {
        bool allowed = DenyAll(userTenant, docTenant, isAdmin, isOwner);
        return !allowed || userTenant == docTenant;
    }

    [Prove]
    public static bool DenyAllOwnerAccess(int tenant, bool isAdmin)
        => DenyAll(tenant, tenant, isAdmin, isOwner: true);

    [Prove]
    public static bool OwnerAccess(int tenant, bool isAdmin)
        => Access.CanAccess(tenant, tenant, isAdmin, isOwner: true);
}
