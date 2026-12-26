using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp2.Models;

namespace ConsoleApp2.Service
{
    internal class CategoryService
    {
        private readonly JsonFileStore<Category> _store;

        public CategoryService(string filePath)
        {
            _store = new JsonFileStore<Category>(filePath);
        }
    }
}
