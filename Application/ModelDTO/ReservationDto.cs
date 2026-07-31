using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public class ReservationDto
    {
        public string CustomerName { get; set; }
        [StringLength(11, MinimumLength = 11,
           ErrorMessage = "Telefon numarası 11 haneli olmalıdır.")]
        public string Phone { get; set; }
        public DateTime ReservationDate { get; set; }
        public int TableId { get; set; }
    }

    public class ReservationUpdateDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        [StringLength(11, MinimumLength = 11,
           ErrorMessage = "Telefon numarası 11 haneli olmalıdır.")]
        public string Phone { get; set; }
        public DateTime ReservationDate { get; set; }
        public bool IsOccupied { get; set; }
        public int TableId { get; set; }
    }
}
