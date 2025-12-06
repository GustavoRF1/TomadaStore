namespace TomadaStore.ProductAPI.Data
{
    public class MongoDbSettings
    {
        public string ConnectionURI { get; set; }
        public string DatabaseName { get; set; }
        public string ProductCollection { get; set; }
        public string CategoryCollection { get; set; }
    }
}
