#nullable enable
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace BlazorApp.Infrastructure
{
    public static class DmsDatabaseSeeder
    {
        public static async Task DropAndRepopulateAsync(
            IServiceProvider services,
            string seedJsonDirectory,
            string databaseName = "DMS",
            CancellationToken cancellationToken = default)
        {
            if (!Directory.Exists(seedJsonDirectory))
            {
                throw new DirectoryNotFoundException($"Seed JSON directory not found: {seedJsonDirectory}");
            }

            var client = services.GetRequiredKeyedService<IMongoClient>("DMS");
            var existingDatabases = await (await client.ListDatabaseNamesAsync(cancellationToken))
                .ToListAsync(cancellationToken);

            if (existingDatabases.Contains(databaseName, StringComparer.Ordinal))
            {
                await client.DropDatabaseAsync(databaseName, cancellationToken);
            }

            var database = client.GetDatabase(databaseName);
            var jsonFiles = Directory.GetFiles(seedJsonDirectory, "*.json", SearchOption.TopDirectoryOnly);

            foreach (var filePath in jsonFiles)
            {
                var content = await File.ReadAllTextAsync(filePath, cancellationToken);
                var trimmed = content.TrimStart();
                if (string.IsNullOrEmpty(trimmed))
                {
                    continue;
                }

                var collectionName = Path.GetFileNameWithoutExtension(filePath);
                var collection = database.GetCollection<BsonDocument>(collectionName);

                if (trimmed.StartsWith('['))
                {
                    var bsonArray = BsonSerializer.Deserialize<BsonArray>(trimmed);
                    var documents = bsonArray
                        .Where(item => item.IsBsonDocument)
                        .Select(item => item.AsBsonDocument)
                        .ToList();

                    if (documents.Count > 0)
                    {
                        await collection.InsertManyAsync(documents, cancellationToken: cancellationToken);
                    }
                }
                else if (trimmed.StartsWith('{'))
                {
                    var document = BsonDocument.Parse(trimmed);
                    await collection.InsertOneAsync(document, cancellationToken: cancellationToken);
                }
            }
        }
    }
}

