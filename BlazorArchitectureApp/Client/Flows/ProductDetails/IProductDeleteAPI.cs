using Zero.SharedKernel.Types.Result;

namespace BlazorArchitectureApp.Client.Flows.ProductDetails
{
    public interface IProductDeleteAPI
    {
        Task<Result> DeleteProduct(int id);
    }
}
