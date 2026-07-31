using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IGenericRepository<Reservation> _repository;
        private readonly IGenericRepository<Table> _tableRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReservationService> _logger;


        public ReservationService(
            IGenericRepository<Reservation> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IGenericRepository<Table> tableRepository,
            ILogger<ReservationService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _tableRepository = tableRepository;
            _logger = logger;
        }







        public async Task<List<ReservationDto>> GetAllReservations()
        {
            _logger.LogInformation(
                "Rezervasyon listesi getiriliyor.");


            var reservations =
                await _repository.GetAllAsync();



            _logger.LogInformation(
                "{Count} adet rezervasyon bulundu.",
                reservations.Count);



            return _mapper.Map<List<ReservationDto>>(reservations);
        }








        public async Task<ReservationDto?> GetById(int id)
        {
            _logger.LogInformation(
                "Rezervasyon aranıyor. Id:{Id}",
                id);



            var reservation =
                await _repository.GetByIdAsync(id);



            if (reservation == null)
            {
                _logger.LogWarning(
                    "Rezervasyon bulunamadı. Id:{Id}",
                    id);


                return null;
            }



            return _mapper.Map<ReservationDto>(reservation);
        }








        public async Task<ReservationDto> AddAsync(
            ReservationDto dto)
        {
            _logger.LogInformation(
                "Rezervasyon oluşturuluyor. TableId:{TableId}",
                dto.TableId);



            var table =
                await _tableRepository.GetByIdAsync(dto.TableId);



            if (table == null)
            {
                _logger.LogWarning(
                    "Rezervasyon için masa bulunamadı. TableId:{TableId}",
                    dto.TableId);



                throw new KeyNotFoundException(
                    "Masa bulunamadı.");
            }





            if (table.IsOccupied)
            {
                _logger.LogWarning(
                    "Masa dolu olduğu için rezervasyon yapılamadı. TableId:{TableId}",
                    dto.TableId);



                throw new InvalidOperationException(
                    "Bu masa zaten dolu/rezerve edilmiş.");
            }






            var reservation =
                _mapper.Map<Reservation>(dto);



            await _repository.AddAsync(reservation);



            table.IsOccupied = true;

            await _tableRepository.UpdateAsync(table);



            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Rezervasyon oluşturuldu. Id:{Id}",
                reservation.Id);



            return _mapper.Map<ReservationDto>(reservation);
        }









        public async Task UpdateAsync(
            ReservationUpdateDto dto)
        {
            _logger.LogInformation(
                "Rezervasyon güncelleniyor. Id:{Id}",
                dto.Id);



            var reservation =
                await _repository.GetByIdAsync(dto.Id);



            if (reservation == null)
            {
                _logger.LogWarning(
                    "Güncellenecek rezervasyon bulunamadı. Id:{Id}",
                    dto.Id);



                throw new KeyNotFoundException(
                    "Rezervasyon bulunamadı.");
            }





            _mapper.Map(dto, reservation);



            await _repository.UpdateAsync(reservation);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Rezervasyon güncellendi. Id:{Id}",
                dto.Id);
        }









        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Rezervasyon siliniyor. Id:{Id}",
                id);



            var reservation =
                await _repository.GetByIdAsync(id);



            if (reservation == null)
            {
                _logger.LogWarning(
                    "Silinecek rezervasyon bulunamadı. Id:{Id}",
                    id);



                throw new KeyNotFoundException(
                    "Rezervasyon bulunamadı.");
            }






            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Rezervasyon silindi. Id:{Id}",
                id);
        }
    }
}