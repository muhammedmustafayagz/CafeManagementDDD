using Application.ModelDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Application.InterfacesServices
{
    public interface IProductCategoryService
    {
        Task<List<ProductCategoryDto>> GetAllProductCategories();
        Task<ProductCategoryDto> GetById(int id);
        Task<ProductCategoryDto> AddAsync(ProductCategoryDto dto);
        Task UpdateAsync(ProductCategoryUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
