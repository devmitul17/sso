namespace AuthApp.DBL.Entities
{
    public class UserInApp
    {
        public int Id { get; set; }
        public int UserAppId { get; set; }
        public string UserId { get; set; }
        public virtual User Users { get; set; }
        public virtual UserApp UserApps { get; set; }
    }
}
