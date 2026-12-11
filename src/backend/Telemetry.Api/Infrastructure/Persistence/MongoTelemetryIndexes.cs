using MongoDB.Bson;
using MongoDB.Driver;
using Telemetry.Api.Domain.Constants;

namespace Telemetry.Api.Infrastructure.Persistence;

internal static class MongoTelemetryIndexes
{
    public static async Task EnsureTimestampIndexesAsync(IMongoDatabase database, CancellationToken cancellationToken)
    {
        await CreateTimestampIndexAsync(database.GetCollection<BsonDocument>("scripts"),
            PropertyNames.ExecTimestamp, cancellationToken);
        await CreateTimestampIndexAsync(database.GetCollection<BsonDocument>("events"),
            PropertyNames.Timestamp, cancellationToken);
    }

    private static async Task CreateTimestampIndexAsync(IMongoCollection<BsonDocument> collection, string field,
        CancellationToken cancellationToken)
    {
        try
        {
            await collection.Indexes.CreateOneAsync(
                new CreateIndexModel<BsonDocument>(Builders<BsonDocument>.IndexKeys.Ascending(field)),
                cancellationToken: cancellationToken);
        }
        catch (MongoCommandException ex) when (ex.CodeName is "IndexOptionsConflict" or "IndexKeySpecsConflict")
        {
            // MongoDB rejects an equivalent index if it was created under a different name.
            BsonDocument key = new(field, 1);
            using IAsyncCursor<BsonDocument> cursor = await collection.Indexes.ListAsync(cancellationToken);
            List<BsonDocument> indexes = await cursor.ToListAsync(cancellationToken);
            if (!indexes.Any(index => index["key"].Equals(key)
                                      && !index.GetValue("hidden", false).AsBoolean
                                      && !index.GetValue("sparse", false).AsBoolean
                                      && !index.Contains("partialFilterExpression")))
            {
                throw;
            }
        }
    }
}
