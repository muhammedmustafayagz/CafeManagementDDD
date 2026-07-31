using Application.ModelDTO;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.InterfacesServices
{
    public interface IProductService
    {
        Task<List<ProductListDto>> GetAllProducts();
        Task<ProductDto> GetById(int id);
        Task<ProductDto> AddAsync(ProductDto dto);
        Task UpdateAsync(ProductDto dto);
        Task DeleteAsync(int id);
    }
}
