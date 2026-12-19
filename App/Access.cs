public static class Access
{
    public static bool WithAdminShortcut(
        int userTenant, int docTenant,
        bool isAdmin, bool isOwner)
    {
        return isAdmin || (userTenant == docTenant && isOwner);
    }

    public static bool CanAccess(
        int userTenant, int docTenant,
        bool isAdmin, bool isOwner)
    {
        return userTenant == docTenant && (isAdmin || isOwner);
    }
}
