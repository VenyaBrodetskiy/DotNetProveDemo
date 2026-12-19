namespace Documents;

[System.Flags]
public enum Permission
{
    None = 0,
    ReadShared = 1,
    ReadDepartment = 2,
    ReadAll = 4,
    ReadConfidential = 8
}

public enum Role { Employee, Manager, Admin }

public sealed class User
{
    public int Id, TenantId, DepartmentId;
    public bool Suspended;
    public Role Role;
    public Permission Permissions;

    public bool Has(Permission permission) => (Permissions & permission) == permission;
}

public sealed class Document
{
    public int TenantId, DepartmentId, OwnerId;
    public bool Archived, Confidential;

    public bool IsOwnedBy(User user) => user.Id == OwnerId;
}
