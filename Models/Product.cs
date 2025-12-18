using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreApp.Models
{
    public class Product
    {
        public string? Name { get; set; }
        public double Price { get; set; }
        public int LikesCount { get; set; }
        public string? ImageUrl { get; set; }

    }
}
