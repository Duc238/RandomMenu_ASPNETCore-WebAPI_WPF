using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Font_End.Model
{
    public class MenuItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Category { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
