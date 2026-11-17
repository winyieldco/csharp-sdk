using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record LoanUpdateSandbox
{
    [JsonIgnore]
    public required string LoanId { get; set; }

    /// <summary>
    /// The status of the loan. One of the following: `pending, overdue, active, default, sold, restructured, repaid, pre_approved, rejected, inactive`. Use the delete loan endpoint to delete a loan.
    /// </summary>
    [JsonPropertyName("status")]
    public LoanStatusEnum? Status { get; set; }

    /// <summary>
    /// The date the loan was sold. Required when the status changes to `sold`; can't be later than today or earlier than the loan date
    /// </summary>
    [JsonPropertyName("sold_at")]
    public DateTime? SoldAt { get; set; }

    /// <summary>
    /// The date the loan was restructured. Required when the status changes to `restructured`; can't be later than today or earlier than the loan date
    /// </summary>
    [JsonPropertyName("restructured_at")]
    public DateTime? RestructuredAt { get; set; }

    /// <summary>
    /// The date the loan defaulted. Required when the status changes to `default`; can't be later than today or earlier than the loan date
    /// </summary>
    [JsonPropertyName("defaulted_at")]
    public DateTime? DefaultedAt { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
