using System;
using System.Collections.Generic;

namespace AuthApp.DBL.Entities
{
    public class UserApp : RecordStatusEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public virtual ICollection<UserAppGroup> UserAppGroups { get; set; }
        public virtual ICollection<UserInApp> UserInApps { get; set; }
    }
}