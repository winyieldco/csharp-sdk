using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankConnectionStatusReasonEnum.BankConnectionStatusReasonEnumSerializer))]
[Serializable]
public readonly record struct BankConnectionStatusReasonEnum : IStringEnum
{
    public static readonly BankConnectionStatusReasonEnum ReauthRequired = new(
        Values.ReauthRequired
    );

    public static readonly BankConnectionStatusReasonEnum BankActionRequired = new(
        Values.BankActionRequired
    );

    public static readonly BankConnectionStatusReasonEnum NoAccounts = new(Values.NoAccounts);

    public static readonly BankConnectionStatusReasonEnum ConsentExpiring = new(
        Values.ConsentExpiring
    );

    public static readonly BankConnectionStatusReasonEnum RevokedByUser = new(Values.RevokedByUser);

    public static readonly BankConnectionStatusReasonEnum GoneAtProvider = new(
        Values.GoneAtProvider
    );

    public static readonly BankConnectionStatusReasonEnum InstitutionUnsupported = new(
        Values.InstitutionUnsupported
    );

    public BankConnectionStatusReasonEnum(string value)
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
    public static BankConnectionStatusReasonEnum FromCustom(string value)
    {
        return new BankConnectionStatusReasonEnum(value);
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

    public static bool operator ==(BankConnectionStatusReasonEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankConnectionStatusReasonEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankConnectionStatusReasonEnum value) => value.Value;

    public static explicit operator BankConnectionStatusReasonEnum(string value) => new(value);

    internal class BankConnectionStatusReasonEnumSerializer
        : JsonConverter<BankConnectionStatusReasonEnum>
    {
        public override BankConnectionStatusReasonEnum Read(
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
            return new BankConnectionStatusReasonEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankConnectionStatusReasonEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankConnectionStatusReasonEnum ReadAsPropertyName(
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
            return new BankConnectionStatusReasonEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankConnectionStatusReasonEnum value,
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
        public const string ReauthRequired = "reauth_required";

        public const string BankActionRequired = "bank_action_required";

        public const string NoAccounts = "no_accounts";

        public const string ConsentExpiring = "consent_expiring";

        public const string RevokedByUser = "revoked_by_user";

        public const string GoneAtProvider = "gone_at_provider";

        public const string InstitutionUnsupported = "institution_unsupported";
    }
}
