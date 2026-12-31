using BlazorArchitectureApp.Models;
using BlazorArchitectureApp.Shared.Models;
using Zero.SharedKernel.Types.Result;

namespace BlazorArchitectureApp.Client.Flows.ProductDetails.Pages.UpdateProductPage
{
    public interface IProductUpdateAPI
    {
        Task<Result<ProductModel>> UpdateProduct(int id, ProductInputModel model);
    }
}
