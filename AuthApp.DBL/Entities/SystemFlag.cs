namespace AuthApp.DBL.Entities
{
    public class SystemFlag : RecordStatusEntity
    {
        public int Id { get; set; }
        public string FlagName { get; set; }
        public string Description { get; set; }
        public string Value  { get; set; }
    }
}
