namespace Core.Entities
{
    public class Permission
    {
        public string PermissionName { get; set; } = Empty.String;
        public string? Description { get; set; }

        public ICollection<RolePermissions> RolePermissions { get; set; } = new list();
    }
}