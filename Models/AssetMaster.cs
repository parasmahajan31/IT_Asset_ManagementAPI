namespace IT_Asset_ManagementAPI.Models
{
    public class AssetMaster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Dept { get; set; }
        public string Product { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Warranty { get; set; }
        public string ProductType { get; set; }
        public string User { get; set; }
        public string Department { get; set; }
        public bool Damaged { get; set; }
        public DateTime? DamagedDate { get; set; }

        // Navigation properties for GETs only
        public ICollection<Challans> Challans { get; set; }
        public ICollection<OpeningEntry> OpeningEntries { get; set; }
        public ICollection<Purchase> Purchases { get; set; }
    }


}
