using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public   class ProductCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class ProductCategoryUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }    
    }
    public class ProductCategoryDetailDto
    {
        public string Name { get; set; }
        public List<ProductListDto> Products { get; set; } = new();
    }
}
