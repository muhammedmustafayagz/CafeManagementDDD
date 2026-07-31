using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public class OrderCreateDto
    {
        public int TableId { get; set; }
    }
    public class OrderUpdateDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public bool StatusOrder { get; set; }
        public bool StatusPayment { get; set; }
        public int TableId { get; set; }
    }
    public class OrderListDto
    {

        public int Id { get; set; }

        public int TableId { get; set; }

        public int TableNo { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalPrice { get; set; }

        public bool StatusOrder { get; set; }

        public bool StatusPayment { get; set; }

        public int ProductCount { get; set; }

        public List<OrderProductDto> Products { get; set; } = new();
    }
    public class OrderProductDto
    {
        public string ProductName { get; set; }

        public decimal Quantity { get; set; }
    }
    public class DailySalesReportDto
    {
        public decimal DailyTotalAmount { get; set; }

        public List<DailyProductReportDto> Products { get; set; } = new();
    }

    public class DailyProductReportDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public decimal Quantity { get; set; }

        public decimal TotalAmount { get; set; }
    }
    public class DailySalesReportRequestDto
    {
        public DateTime Date { get; set; }

        public DateTime? StartDateTime { get; set; }

        public DateTime? EndDateTime { get; set; }
    }


}
