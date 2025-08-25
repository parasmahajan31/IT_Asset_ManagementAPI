namespace IT_Asset_ManagementAPI.Models
{
    public class Challans
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int AssetId { get; set; }
        public string SerialNo { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public bool Damaged { get; set; }
        public DateTime? DamagedDate { get; set; }
        public string Remarks { get; set; }

        // Navigation property for query only
        public AssetMaster Asset { get; set; }
    }


}
