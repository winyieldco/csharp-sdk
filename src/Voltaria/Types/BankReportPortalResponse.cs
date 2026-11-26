using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

/// <summary>
/// A report as partners see it.
/// </summary>
[Serializable]
public record BankReportPortalResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Report id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Client the report is about.
    /// </summary>
    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// Kind of report. One of the following: asset_report
    /// </summary>
    [JsonPropertyName("report_type")]
    public required BankReportTypeEnum ReportType { get; set; }

    /// <summary>
    /// pending while the provider builds it. One of the following: pending, ready, failed
    /// </summary>
    [JsonPropertyName("status")]
    public required BankReportStatusEnum Status { get; set; }

    /// <summary>
    /// Days of history the report covers.
    /// </summary>
    [JsonPropertyName("days_requested")]
    public required int DaysRequested { get; set; }

    /// <summary>
    /// Temporary link to the report PDF, once it is ready.
    /// </summary>
    [JsonPropertyName("file_url")]
    public string? FileUrl { get; set; }

    /// <summary>
    /// When the provider finished the report; the PDF is available once status is ready.
    /// </summary>
    [JsonPropertyName("ready_at")]
    public DateTime? ReadyAt { get; set; }

    /// <summary>
    /// When the report was requested.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
