using Application.ModelDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.InterfacesServices
{
    public interface IRecipesService
    {
        Task<List<RecipeListDto>> GetAllRecipes();
        Task<RecipesDto> GetById(int id);
        Task<RecipesDto> AddAsync(RecipesDto dto);
        Task UpdateAsync(RecipesUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
