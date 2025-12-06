using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using TomadaStore.Models.DTOs.Category;

namespace TomadaStore.Models.Models
{
    public class Product
    {
        public ObjectId Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public Category Category { get; private set; }

        private Product() { }

        public Product(ObjectId id, string name, string description, decimal price, Category category)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            Category = category;
        }

        public Product(
            string name, 
            string description,
            decimal price, 
            Category category
            )
        {
            Name = name;
            Description = description;
            Price = price;
            Category = category;
        }
    }
}
