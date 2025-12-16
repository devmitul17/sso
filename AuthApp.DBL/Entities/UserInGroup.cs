namespace AuthApp.DBL.Entities
{
    public class UserInGroup
    {
        public int Id { get; set; }
        public int UserAppGroupId { get; set; }
        public string UserId { get; set; }
        public virtual User Users { get; set; }
        public virtual UserAppGroup UserAppGroups { get; set; }
    }
}
