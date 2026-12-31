using Cypher.SeedWorks;

namespace BlazorArchitectureApp.Client.Flows.ProductDetails.Events
{
    public class ProductDeletedEvent : Event
    {
        public int ProductId { get; }
        public ProductDeletedEvent(int productId)
        {
            ProductId = productId;
        }
    }
}
