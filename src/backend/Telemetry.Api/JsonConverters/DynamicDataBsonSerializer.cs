using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Telemetry.Api.JsonConverters;

internal class DynamicDataBsonSerializer : SerializerBase<string?>
{
    public override string? Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        IBsonReader reader = context.Reader;
        return reader.CurrentBsonType switch
        {
            BsonType.Null => ReadNull(reader),
            BsonType.String => reader.ReadString(),
            BsonType.Document => BsonDocumentSerializer.Instance.Deserialize(context).ToString(),
            _ => throw new FormatException(
                $"Cannot deserialize dynamic data from BsonType '{reader.CurrentBsonType}'.")
        };
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            context.Writer.WriteNull();
        }
        else if (BsonDocument.TryParse(value, out BsonDocument result))
        {
            BsonDocumentSerializer.Instance.Serialize(context, result);
        }
        else
        {
            context.Writer.WriteString(value);
        }
    }

    private static string? ReadNull(IBsonReader reader)
    {
        reader.ReadNull();
        return null;
    }
}
