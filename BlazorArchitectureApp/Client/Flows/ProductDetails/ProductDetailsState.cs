using BlazorArchitectureApp.Client.Flows.ProductDetails.Events;
using BlazorArchitectureApp.Models;
using Cypher.SeedWorks;
using Zero.SharedKernel.Types.Result;

namespace BlazorArchitectureApp.Client.Flows.ProductDetails
{
    public class ProductDetailsState : StateContainer
    {
        private readonly IProductDeleteAPI _productDeleteAPI;
        public ProductModel Product { get; private set; }

        public ProductDetailsState(ProductModel product, EventBus eventBus, IProductDeleteAPI productDeleteAPI) : base(eventBus)
        {
            Product = product;

            RegisterListener<ProductUpdatedEvent>((e) =>
            {
                Product.Title = e.Product.Title;
                Product.Price = e.Product.Price;
                Product.Description = e.Product.Description;
            });
            _productDeleteAPI = productDeleteAPI;
        }

        public async Task<Result> Delete()
        {
            var result = await _productDeleteAPI.DeleteProduct(Product.Id);
            if (result.IsSuccess)
            {
                TriggerEvent(new ProductDeletedEvent(Product.Id));
            }
            return result;
        }
    }
}
