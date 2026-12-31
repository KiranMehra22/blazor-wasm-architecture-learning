using BlazorArchitectureApp.Client.Flows.ProductDetails;
using BlazorArchitectureApp.Client.Flows.ProductDetails.Pages.UpdateProductPage;
using BlazorArchitectureApp.Models;
using BlazorArchitectureApp.Shared.Models;
using BlazorArchitectureApp.States;
using Cypher.SeedWorks;
using Zero.SharedKernel.Types.Result;

namespace BlazorArchitectureApp.Client.Services.APIs
{
    public class ProductAPI : IProductAPI, IProductUpdateAPI, IProductDeleteAPI
    {
        private readonly APIHelper _apiHelper;

        public ProductAPI(APIHelper apiHelper)
        {
            _apiHelper = apiHelper;
        }

        public async Task<Result<List<ProductModel>>> FetchAllProducts()
        {
            return await _apiHelper.GetAsync<List<ProductModel>>("/api/products");
        }

        public async Task<Result<ProductModel>> GetProduct(int id)
        {
            return await _apiHelper.GetAsync<ProductModel>("/api/product/"+id);
        }

        public async Task<Result<ProductModel>> UpdateProduct(int id, ProductInputModel model)
        {
            return await _apiHelper.PutAsync<ProductModel, ProductInputModel>("/api/product/" + id, model);
        }

        public async Task<Result> DeleteProduct(int id)
        {
            return await _apiHelper.DeleteAsync("/api/product/" + id);
        }
    }
}
