using System;
using System.Collections.Generic;

namespace AuthApp.DBL.Entities
{
    public class UserAppGroup : RecordStatusEntity
    {
        public int Id { get; set; }
        public int UserAppId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public virtual UserApp UserApp { get; set; }
        public virtual ICollection<UserInGroup> UserInGroups { get; set; }
    }
}