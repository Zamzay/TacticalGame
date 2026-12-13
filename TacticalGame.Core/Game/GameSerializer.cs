using System.Text.Json;
using System.Text.Json.Serialization;
using TacticalGame.Core.Units;

namespace TacticalGame.Core.Serialization;

public class GameSerializer
{
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new UnitJsonConverter() }
    };

    public static string Serialize(SaveGameState state)
    {
        return JsonSerializer.Serialize(state, _options);
    }

    public static SaveGameState? Deserialize(string json)
    {
        return JsonSerializer.Deserialize<SaveGameState>(json, _options);
    }
}

// Кастомный конвертер для полиморфных юнитов
public class UnitJsonConverter : JsonConverter<Unit>
{
    public override Unit? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("UnitType", out var typeProp))
            throw new JsonException("Не найден тип юнита");

        string unitType = typeProp.GetString()!;

        Unit? unit = unitType switch
        {
            nameof(Warrior) => new Warrior(),
            nameof(Archer) => new Archer(),
            nameof(Mage) => new Mage(),
            _ => throw new JsonException($"Неизвестный тип юнита: {unitType}")
        };

        if (unit != null)
        {
            unit.Id = root.GetProperty("Id").GetInt32();
            unit.CurrentHealth = root.GetProperty("CurrentHealth").GetInt32();
            unit.X = root.GetProperty("X").GetInt32();
            unit.Y = root.GetProperty("Y").GetInt32();
            unit.HasMoved = root.GetProperty("HasMoved").GetBoolean();
            unit.HasAttacked = root.GetProperty("HasAttacked").GetBoolean();
        }

        return unit;
    }

    public override void Write(Utf8JsonWriter writer, Unit value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("UnitType", value.GetType().Name);
        writer.WriteNumber("Id", value.Id);
        writer.WriteNumber("CurrentHealth", value.CurrentHealth);
        writer.WriteNumber("X", value.X);
        writer.WriteNumber("Y", value.Y);
        writer.WriteBoolean("HasMoved", value.HasMoved);
        writer.WriteBoolean("HasAttacked", value.HasAttacked);
        writer.WriteEndObject();
    }
}