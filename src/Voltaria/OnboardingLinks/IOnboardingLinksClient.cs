namespace Voltaria;

public partial interface IOnboardingLinksClient
{
    /// <summary>
    /// Retrieve onboarding links created for one of your clients, newest first, together with counts per state.
    /// </summary>
    WithRawResponseTask<OnboardingLinkListResponse> PartnerListClientOnboardingLinksAsync(
        PartnerListClientOnboardingLinksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a 30-day no-login onboarding link for one of your client's people, with or without sending the email. Cancels any existing open link for the same person.
    /// </summary>
    WithRawResponseTask<OnboardingLinkCreateResponse> PartnerCreateClientOnboardingLinkAsync(
        OnboardingLinkCreatePayload request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a single onboarding link with its full address, step states, and activity history newest first.
    /// </summary>
    WithRawResponseTask<OnboardingLinkDetailResponse> PartnerGetClientOnboardingLinkAsync(
        PartnerGetClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Cancel an open onboarding link so it can no longer be used.
    /// </summary>
    WithRawResponseTask<OnboardingLinkDetailResponse> PartnerCancelClientOnboardingLinkAsync(
        PartnerCancelClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Email the reminder template listing remaining open steps for an open link whose person has an email address.
    /// </summary>
    WithRawResponseTask<OnboardingLinkDetailResponse> PartnerRemindClientOnboardingLinkAsync(
        PartnerRemindClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
