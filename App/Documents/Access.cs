namespace Documents;

public static class Access
{
    public static bool WithReadAllShortcut(
        User user, Document doc, bool sharedWithUser)
    {
        if (user.Suspended || doc.Archived) return false;
        if (user.TenantId <= 0 || doc.TenantId <= 0) return false;
        if (doc.Confidential && !user.Has(Permission.ReadConfidential)) return false;

        // Bug: ReadAll bypasses the tenant check.
        if (user.Has(Permission.ReadAll))
            return true;

        if (user.TenantId != doc.TenantId)
            return false;

        return HasDocumentAccess(user, doc, sharedWithUser);
    }

    public static bool CanAccess(
        User user, Document doc, bool sharedWithUser)
    {
        if (user.Suspended || doc.Archived) return false;
        if (user.TenantId <= 0 || doc.TenantId <= 0) return false;
        if (doc.Confidential && !user.Has(Permission.ReadConfidential)) return false;

        if (user.TenantId != doc.TenantId)
            return false;

        if (user.Has(Permission.ReadAll))
            return true;

        return HasDocumentAccess(user, doc, sharedWithUser);
    }

    private static bool HasDocumentAccess(
        User user, Document doc, bool sharedWithUser)
    {
        if (user.Role == Role.Admin) return true;
        if (doc.IsOwnedBy(user)) return true;

        if (sharedWithUser && user.Has(Permission.ReadShared))
            return true;

        if (user.Role == Role.Manager &&
            user.DepartmentId == doc.DepartmentId &&
            user.Has(Permission.ReadDepartment))
            return true;

        return false;
    }
}
