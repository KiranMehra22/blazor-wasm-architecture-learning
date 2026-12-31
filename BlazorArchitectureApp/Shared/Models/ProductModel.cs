namespace BlazorArchitectureApp.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int Price { get; set; }
        //public double? DiscountPercentage { get; set; }
        //public double? Rating { get; set; }
        //public int? Stock { get; set; }
        //public string Brand { get; set; }
        //public string Category { get; set; }
        public string Thumbnail { get; set; }
        public IList<string> Images { get; set; }



    }
  /*  public class Products
    {
        public IList<ProductModel> products { get; set; }

    }*/


}
