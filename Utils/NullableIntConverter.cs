using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class NullableIntConverter : JsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        try
        {
            // Handle explicit null
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            // Handle empty string as null
            if (reader.TokenType == JsonTokenType.String)
            {
                var stringValue = reader.GetString();
                if (string.IsNullOrEmpty(stringValue))
                    return null;

                if (int.TryParse(stringValue, out var intValue))
                    return intValue;
            }

            // Handle numeric values (including from string)
            if (reader.TokenType == JsonTokenType.Number)
            {
                if (reader.TryGetInt32(out var intValue))
                    return intValue;

                // Handle cases where number might be in decimal format but is actually an integer
                var decimalValue = reader.GetDecimal();
                if (decimalValue == Math.Floor(decimalValue))
                    return (int)decimalValue;
            }

            // Handle boolean true as 1 and false as 0 (if needed)
            if (reader.TokenType == JsonTokenType.True)
                return 1;
            if (reader.TokenType == JsonTokenType.False)
                return 0;

            // If we get here, the value couldn't be parsed
            throw new JsonException($"Unable to convert value to nullable integer. TokenType: {reader.TokenType}");
        }
        catch (Exception ex)
        {
            throw new JsonException("Error converting value to nullable integer", ex);
        }
    }

    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteNumberValue(value.Value);
        else
            writer.WriteNullValue();
    }
}