using Application.ModelDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.InterfacesServices
{
    public interface IReservationService
    {
        Task<List<ReservationDto>> GetAllReservations();
        Task<ReservationDto> GetById(int id);
        Task<ReservationDto> AddAsync(ReservationDto dto);
        Task UpdateAsync(ReservationUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
