using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankConnectionLinkStatusEnum.BankConnectionLinkStatusEnumSerializer))]
[Serializable]
public readonly record struct BankConnectionLinkStatusEnum : IStringEnum
{
    public static readonly BankConnectionLinkStatusEnum Pending = new(Values.Pending);

    public static readonly BankConnectionLinkStatusEnum Completed = new(Values.Completed);

    public static readonly BankConnectionLinkStatusEnum Exited = new(Values.Exited);

    public static readonly BankConnectionLinkStatusEnum Expired = new(Values.Expired);

    public BankConnectionLinkStatusEnum(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static BankConnectionLinkStatusEnum FromCustom(string value)
    {
        return new BankConnectionLinkStatusEnum(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(BankConnectionLinkStatusEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankConnectionLinkStatusEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankConnectionLinkStatusEnum value) => value.Value;

    public static explicit operator BankConnectionLinkStatusEnum(string value) => new(value);

    internal class BankConnectionLinkStatusEnumSerializer
        : JsonConverter<BankConnectionLinkStatusEnum>
    {
        public override BankConnectionLinkStatusEnum Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new BankConnectionLinkStatusEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankConnectionLinkStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankConnectionLinkStatusEnum ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new BankConnectionLinkStatusEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankConnectionLinkStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Pending = "pending";

        public const string Completed = "completed";

        public const string Exited = "exited";

        public const string Expired = "expired";
    }
}
