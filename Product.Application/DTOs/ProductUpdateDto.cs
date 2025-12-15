using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product.Domain.Entities
{
    public class ProductUpdateDto
    {
       
            public int Id { get; set; }   // Required for update
            public string Name { get; set; }
            public string Category { get; set; }
            public decimal Price { get; set; }
        

    }
}
