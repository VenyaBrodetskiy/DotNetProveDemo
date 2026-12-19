using System.Diagnostics.Contracts;

public static class Access
{
    public static bool CanAccess(
        int userTenant, int docTenant,
        bool isAdmin, bool isOwner)
    {
        Contract.Ensures(
            !Contract.Result<bool>() ||
            userTenant == docTenant
        );

        return isAdmin || (userTenant == docTenant && isOwner);
    }

    public static bool CanAccessFixed(
        int userTenant, int docTenant,
        bool isAdmin, bool isOwner)
    {
        Contract.Ensures(
            !Contract.Result<bool>() ||
            userTenant == docTenant
        );

        return userTenant == docTenant && (isAdmin || isOwner);
    }
}
