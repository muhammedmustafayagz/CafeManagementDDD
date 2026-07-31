using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class TableService : ITableService
    {
        private readonly IGenericRepository<Table> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TableService> _logger;


        public TableService(
            IGenericRepository<Table> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<TableService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }







        public async Task<List<TableListDto>> GetAllAsync()
        {
            _logger.LogInformation(
                "Masa listesi getiriliyor.");


            var tables =
                await _repository.GetAllAsync();



            _logger.LogInformation(
                "{Count} adet masa bulundu.",
                tables.Count);



            return _mapper.Map<List<TableListDto>>(tables);
        }








        public async Task<TableUpdateDto?> GetByIdAsync(
            int id)
        {
            _logger.LogInformation(
                "Masa aranıyor. Id:{Id}",
                id);



            var table =
                await _repository.GetByIdAsync(id);



            if (table == null)
            {
                _logger.LogWarning(
                    "Masa bulunamadı. Id:{Id}",
                    id);


                return null;
            }



            return _mapper.Map<TableUpdateDto>(table);
        }








        public async Task<bool> AddAsync(
            TableCreateDto dto)
        {
            _logger.LogInformation(
                "Yeni masa oluşturuluyor. TableNo:{TableNo}",
                dto.TableNo);



            var table = new Table
            {
                TableNo = dto.TableNo,
                IsOccupied = false
            };



            await _repository.AddAsync(table);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Masa oluşturuldu. Id:{Id}",
                table.Id);



            return true;
        }








        public async Task<bool> UpdateAsync(
            TableUpdateDto dto)
        {
            _logger.LogInformation(
                "Masa güncelleniyor. Id:{Id}",
                dto.Id);



            var table =
                await _repository.GetByIdAsync(dto.Id);



            if (table == null)
            {
                _logger.LogWarning(
                    "Güncellenecek masa bulunamadı. Id:{Id}",
                    dto.Id);



                throw new KeyNotFoundException(
                    "Masa bulunamadı.");
            }






            table.TableNo = dto.TableNo;
            table.IsOccupied = dto.IsOccupied;



            await _repository.UpdateAsync(table);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Masa güncellendi. Id:{Id}",
                dto.Id);



            return true;
        }








        public async Task<bool> DeleteAsync(
            int id)
        {
            _logger.LogInformation(
                "Masa siliniyor. Id:{Id}",
                id);



            var table =
                await _repository.GetByIdAsync(id);



            if (table == null)
            {
                _logger.LogWarning(
                    "Silinecek masa bulunamadı. Id:{Id}",
                    id);



                throw new KeyNotFoundException(
                    "Masa bulunamadı.");
            }





            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Masa silindi. Id:{Id}",
                id);



            return true;
        }
    }
}