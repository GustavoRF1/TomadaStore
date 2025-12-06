using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TomadaStore.Models.Models;

namespace TomadaStore.ProductAPI.Data
{
    public class ConnectionDB
    {
        private readonly IMongoCollection<Product> mongoProductCollection;
        private readonly IMongoCollection<Category> mongoCategoryCollection;

        public ConnectionDB(IOptions<MongoDbSettings> mongoDbSettings)
        {
            MongoClient client = new MongoClient(mongoDbSettings.Value.ConnectionURI);
            IMongoDatabase database = client.GetDatabase(mongoDbSettings.Value.DatabaseName);

            mongoProductCollection = database.GetCollection<Product>(mongoDbSettings.Value.ProductCollection);
            mongoCategoryCollection = database.GetCollection<Category>(mongoDbSettings.Value.CategoryCollection);
        }

        public IMongoCollection<Product> GetProductMongoCollection()
        {
            return mongoProductCollection;
        }

        public IMongoCollection<Category> GetCategoryMongoCollection()
        {
            return mongoCategoryCollection;
        }

    }
}
