namespace Documents;

public static class DocumentAccessProofs
{
    [Prove]
    public static bool ReadAllShortcutIsolation(User user, Document doc, bool sharedWithUser)
    {
        bool allowed = Access.WithReadAllShortcut(user, doc, sharedWithUser);
        return !allowed || user.TenantId == doc.TenantId;
    }

    [Prove]
    public static bool DocumentTenantIsolation(User user, Document doc, bool sharedWithUser)
    {
        bool allowed = Access.CanAccess(user, doc, sharedWithUser);
        return !allowed || user.TenantId == doc.TenantId;
    }
}
