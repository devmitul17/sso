using AuthApp.Core.Consts;
using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApp.DBL.Entities
{
    public class RecordStatusEntity
    {
        public RecordStatus RecordStatus { get; set; }
        public DateTime CreatedDateTimeUtc { get; set; }
        public DateTime? UpdatedDateTimeUtc { get; set; }
    }
    public class TrackableEntity : RecordStatusEntity
    {
        public string? CreatedByUserId { get; set; }
        public string? UpdatedByUserId { get; set; }
        [NotMapped]
        public virtual IdentityUser CreatedByUser { get; set; }
        [NotMapped]
        public virtual IdentityUser UpdatedByUser { get; set; }
    }
}
