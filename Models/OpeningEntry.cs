namespace IT_Asset_ManagementAPI.Models
{
    public class OpeningEntry
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string Description { get; set; }
        public string Capacity { get; set; }
        public int Quantity { get; set; }
        public decimal Rate { get; set; }
        public bool Damaged { get; set; }
        public DateTime? DamagedDate { get; set; }
        public string Remarks { get; set; }

        // Navigation property for query only
        public AssetMaster Asset { get; set; }
    }

}
