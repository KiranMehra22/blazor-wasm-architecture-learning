using BlazorArchitectureApp.Models;
using Cypher.SeedWorks;
using Zero.SharedKernel.Types.Result;

namespace BlazorArchitectureApp.States
{
    public interface IProductAPI
    {
        public  Task<Result<List<ProductModel>>> FetchAllProducts();

        public Task<Result<ProductModel>> GetProduct(int id);
    }
}
