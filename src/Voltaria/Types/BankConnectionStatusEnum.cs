using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankConnectionStatusEnum.BankConnectionStatusEnumSerializer))]
[Serializable]
public readonly record struct BankConnectionStatusEnum : IStringEnum
{
    public static readonly BankConnectionStatusEnum Active = new(Values.Active);

    public static readonly BankConnectionStatusEnum LoginRequired = new(Values.LoginRequired);

    public static readonly BankConnectionStatusEnum PendingExpiration = new(
        Values.PendingExpiration
    );

    public static readonly BankConnectionStatusEnum Revoked = new(Values.Revoked);

    public static readonly BankConnectionStatusEnum Removed = new(Values.Removed);

    public static readonly BankConnectionStatusEnum Unsupported = new(Values.Unsupported);

    public BankConnectionStatusEnum(string value)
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
    public static BankConnectionStatusEnum FromCustom(string value)
    {
        return new BankConnectionStatusEnum(value);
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

    public static bool operator ==(BankConnectionStatusEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankConnectionStatusEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankConnectionStatusEnum value) => value.Value;

    public static explicit operator BankConnectionStatusEnum(string value) => new(value);

    internal class BankConnectionStatusEnumSerializer : JsonConverter<BankConnectionStatusEnum>
    {
        public override BankConnectionStatusEnum Read(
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
            return new BankConnectionStatusEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankConnectionStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankConnectionStatusEnum ReadAsPropertyName(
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
            return new BankConnectionStatusEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankConnectionStatusEnum value,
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
        public const string Active = "active";

        public const string LoginRequired = "login_required";

        public const string PendingExpiration = "pending_expiration";

        public const string Revoked = "revoked";

        public const string Removed = "removed";

        public const string Unsupported = "unsupported";
    }
}
