using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp2.Models;


namespace ConsoleApp2.Service
{
    internal class ProductService
    {
        private readonly JsonFileStore<Product> _store;

        public ProductService(string filePath)
        {
            _store = new JsonFileStore<Product>(filePath);
        }
    }
}
