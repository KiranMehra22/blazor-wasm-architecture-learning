using BlazorArchitectureApp.Models;

namespace BlazorArchitectureApp.Client.Flows.ProductDetails.Events
{
    public class ProductUpdatedEvent : Event
    {
        public ProductModel Product { get; }

        public ProductUpdatedEvent(ProductModel product)
        {
            Product = product;
        }
    }
}
