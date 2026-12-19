public static class IncompleteSpecification
{
    public static bool DenyAll(int userTenant, int docTenant,
                               bool isAdmin, bool isOwner) => false;
}
