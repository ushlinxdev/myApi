namespace Core.Entities
{
    public class Role : BaseEntity
    {
        public string RoleName { get; set; } = Empty.String;
        public string? Description { get; set; }

        public ICollection<RoleUser> RoleUsers { get; set; } = new list();
        public ICollection<RolePermissions> RolePermissions { get; set; } = new list();
    }
}