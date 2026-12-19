using static IncompleteSpecification;

public static class IncompleteSpecificationProofs
{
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
}
