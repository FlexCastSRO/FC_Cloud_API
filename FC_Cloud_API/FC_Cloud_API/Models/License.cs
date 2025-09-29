namespace FC_Cloud_API.Models
{
    public class License
    {
        public bool IsPermanent { get; set; }

        public required string ApplicationGUID { get; set; }

        public DateTime EndDate { get; set; }
    }
}
