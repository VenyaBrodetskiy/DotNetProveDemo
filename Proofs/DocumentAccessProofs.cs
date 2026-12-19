namespace Documents;

public static class DocumentAccessProofs
{
    [Prove]
    public static bool ReadAllShortcutIsolation(
        int userTenant, int docTenant, int userId, int ownerId,
        int userDepartment, int docDepartment, Role role,
        Permission permissions, bool suspended, bool archived,
        bool confidential, bool sharedWithUser)
        => CheckIsolation(userTenant, docTenant, userId, ownerId,
            userDepartment, docDepartment, role, permissions, suspended,
            archived, confidential, sharedWithUser, useShortcut: true);

    [Prove]
    public static bool DocumentTenantIsolation(
        int userTenant, int docTenant, int userId, int ownerId,
        int userDepartment, int docDepartment, Role role,
        Permission permissions, bool suspended, bool archived,
        bool confidential, bool sharedWithUser)
        => CheckIsolation(userTenant, docTenant, userId, ownerId,
            userDepartment, docDepartment, role, permissions, suspended,
            archived, confidential, sharedWithUser, useShortcut: false);

    private static bool CheckIsolation(
        int userTenant, int docTenant, int userId, int ownerId,
        int userDepartment, int docDepartment, Role role,
        Permission permissions, bool suspended, bool archived,
        bool confidential, bool sharedWithUser, bool useShortcut)
    {
        var user = new User
        {
            Id = userId,
            TenantId = userTenant,
            DepartmentId = userDepartment,
            Role = role,
            Permissions = permissions,
            Suspended = suspended
        };

        var doc = new Document
        {
            OwnerId = ownerId,
            TenantId = docTenant,
            DepartmentId = docDepartment,
            Confidential = confidential,
            Archived = archived
        };

        bool allowed = useShortcut
            ? Access.WithReadAllShortcut(user, doc, sharedWithUser)
            : Access.CanAccess(user, doc, sharedWithUser);

        return !allowed || user.TenantId == doc.TenantId;
    }
}
