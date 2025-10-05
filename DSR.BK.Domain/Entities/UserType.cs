namespace DSR.BK.Domain.Entities
{
    public class UserType
    {
        public int Id { get; set; } // 0: Admin, 1: Client, 2: Staff
        public string UsrType { get; set; } = string.Empty;
        public virtual ICollection<User>? Users { get; set; }
    }
}
