namespace Core.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public bool Deleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UctNow;
        public DateTime? UpdatedAt { get; set; }
    }
}