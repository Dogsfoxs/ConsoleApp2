using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models
{
    internal class Product:BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public Category? Category { get; set; }
    }
}
