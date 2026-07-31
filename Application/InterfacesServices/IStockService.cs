using Application.ModelDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.InterfacesServices
{
    public interface IStockService
    {
        Task<List<StockListDto>> GetAllStocks();
        Task<StockDto> GetById(int id);
        Task<StockDto> AddAsync(StockDto dto);
        Task UpdateAsync(StockUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
