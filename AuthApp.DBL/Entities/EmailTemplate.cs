namespace AuthApp.DBL.Entities
{
    public class EmailTemplate : RecordStatusEntity
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public string Body { get; set; }
        public string Subject { get; set; }
    }
}