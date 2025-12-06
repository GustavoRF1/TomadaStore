using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;
using TomadaStore.Models.DTOs.Category;

namespace TomadaStore.Models.DTOs.Product
{
    public class CreateProductDTO
    {
        public string Name { get; init; }
        [BsonElement("description")]
        public string Description { get; init; }
        [BsonElement("price")]
        public decimal Price { get; init; }
        [BsonElement("category")]
        public CategoryResponseDTO Category { get; init; }
    }
}
