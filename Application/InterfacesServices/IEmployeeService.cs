using Application.ModelDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.InterfacesServices
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync();

        Task<EmployeeDto?> GetByIdAsync(int id);

        Task<EmployeeDto> AddAsync(EmployeeDto dto);

        Task UpdateAsync(int id, EmployeeDto dto);

        Task DeleteAsync(int id);
    }
}
