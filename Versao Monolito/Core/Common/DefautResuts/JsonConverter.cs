using System.Text.Json;
using System.Text.Json.Serialization;

namespace Core.Common.DefautResuts;

public static class JsonConverter
{
    public static string ToJson<T>(T objeto, bool indented = true)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, 
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull 
        };

        return JsonSerializer.Serialize(objeto, options);
    }

}