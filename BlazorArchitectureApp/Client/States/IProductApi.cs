using BlazorArchitectureApp.Models;

namespace BlazorArchitectureApp.States
{
    public interface IProductAPI
    {
        public  Task<Result<List<ProductModel>>> FetchAllProducts();

        public Task<Result<ProductModel>> GetProduct(int id);
    }
}
