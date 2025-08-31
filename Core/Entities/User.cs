namespace Core.Entities
{
    public class User : BaseEntity
    {
        public string UserName { get; set; } = Empty.String;
        public string Email { get; set; } = Empty.String;
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<RoleUser> RoleUsers { get; set; } = new list();
    }
}