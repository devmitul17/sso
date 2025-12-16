using System;

namespace AuthApp.DBL.Entities
{
    public class UserDetail : TrackableEntity
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public virtual User User { get; set; }
    }
}
