namespace User.Domain.Models
{
    public class FailedLogins
    {
        public int? ID { get; set; }

        public DateTime? DateAndTime { get; set; }

        public string? IPAddress { get; set; }       

        public int? ProviderID { get; set; }
    }
}
