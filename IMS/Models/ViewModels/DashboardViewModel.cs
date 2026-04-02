namespace IMS.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public int LowStock { get; set; }
        public List<Product> LatestProducts { get; set; } = new();
        public int ProductsLast24Hours { get; set; }
    }
}
