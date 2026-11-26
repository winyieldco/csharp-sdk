using global::System.Text.Json;
using Voltaria.Core;

namespace Voltaria;

public partial class OnboardingLinksClient : IOnboardingLinksClient
{
    private readonly RawClient _client;

    internal OnboardingLinksClient(RawClient client)
    {
        _client = client;
    }

    private async Task<
        WithRawResponse<OnboardingLinkListResponse>
    > PartnerListClientOnboardingLinksAsyncCore(
        PartnerListClientOnboardingLinksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Voltaria.Core.QueryStringBuilder.Builder(capacity: 3)
            .Add("state", request.State)
            .Add("page", request.Page)
            .Add("page_size", request.PageSize)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Voltaria.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "v2/clients/{0}/onboarding-links",
                        ValueConvert.ToPathParameterString(request.ClientId)
                    ),
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<OnboardingLinkListResponse>(responseBody)!;
                return new WithRawResponse<OnboardingLinkListResponse>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new VoltariaApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 404:
                        throw new NotFoundError(JsonUtils.Deserialize<object>(responseBody));
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new VoltariaApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<
        WithRawResponse<OnboardingLinkCreateResponse>
    > PartnerCreateClientOnboardingLinkAsyncCore(
        OnboardingLinkCreatePayload request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new Voltaria.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Post,
                    Path = string.Format(
                        "v2/clients/{0}/onboarding-links",
                        ValueConvert.ToPathParameterString(request.ClientId)
                    ),
                    Body = request,
                    Headers = _headers,
                    ContentType = "application/json",
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<OnboardingLinkCreateResponse>(
                    responseBody
                )!;
                return new WithRawResponse<OnboardingLinkCreateResponse>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new VoltariaApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 400:
                        throw new BadRequestError(JsonUtils.Deserialize<object>(responseBody));
                    case 404:
                        throw new NotFoundError(JsonUtils.Deserialize<object>(responseBody));
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new VoltariaApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<
        WithRawResponse<OnboardingLinkDetailResponse>
    > PartnerGetClientOnboardingLinkAsyncCore(
        PartnerGetClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new Voltaria.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "v2/clients/{0}/onboarding-links/{1}",
                        ValueConvert.ToPathParameterString(request.ClientId),
                        ValueConvert.ToPathParameterString(request.LinkId)
                    ),
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<OnboardingLinkDetailResponse>(
                    responseBody
                )!;
                return new WithRawResponse<OnboardingLinkDetailResponse>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new VoltariaApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 404:
                        throw new NotFoundError(JsonUtils.Deserialize<object>(responseBody));
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new VoltariaApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<
        WithRawResponse<OnboardingLinkDetailResponse>
    > PartnerCancelClientOnboardingLinkAsyncCore(
        PartnerCancelClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new Voltaria.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Post,
                    Path = string.Format(
                        "v2/clients/{0}/onboarding-links/{1}/cancel",
                        ValueConvert.ToPathParameterString(request.ClientId),
                        ValueConvert.ToPathParameterString(request.LinkId)
                    ),
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<OnboardingLinkDetailResponse>(
                    responseBody
                )!;
                return new WithRawResponse<OnboardingLinkDetailResponse>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new VoltariaApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 404:
                        throw new NotFoundError(JsonUtils.Deserialize<object>(responseBody));
                    case 409:
                        throw new ConflictError(JsonUtils.Deserialize<object>(responseBody));
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new VoltariaApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    private async Task<
        WithRawResponse<OnboardingLinkDetailResponse>
    > PartnerRemindClientOnboardingLinkAsyncCore(
        PartnerRemindClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new Voltaria.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Post,
                    Path = string.Format(
                        "v2/clients/{0}/onboarding-links/{1}/remind",
                        ValueConvert.ToPathParameterString(request.ClientId),
                        ValueConvert.ToPathParameterString(request.LinkId)
                    ),
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<OnboardingLinkDetailResponse>(
                    responseBody
                )!;
                return new WithRawResponse<OnboardingLinkDetailResponse>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new VoltariaApiApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 400:
                        throw new BadRequestError(JsonUtils.Deserialize<object>(responseBody));
                    case 404:
                        throw new NotFoundError(JsonUtils.Deserialize<object>(responseBody));
                    case 409:
                        throw new ConflictError(JsonUtils.Deserialize<object>(responseBody));
                    case 422:
                        throw new UnprocessableEntityError(
                            JsonUtils.Deserialize<object>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new VoltariaApiApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    /// <summary>
    /// Retrieve onboarding links created for one of your clients, newest first, together with counts per state.
    /// </summary>
    /// <example><code>
    /// await client.OnboardingLinks.PartnerListClientOnboardingLinksAsync(
    ///     new PartnerListClientOnboardingLinksRequest { ClientId = "client_id" }
    /// );
    /// </code></example>
    public WithRawResponseTask<OnboardingLinkListResponse> PartnerListClientOnboardingLinksAsync(
        PartnerListClientOnboardingLinksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<OnboardingLinkListResponse>(
            PartnerListClientOnboardingLinksAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Create a 30-day no-login onboarding link for one of your client's people, with or without sending the email. Cancels any existing open link for the same person.
    /// </summary>
    /// <example><code>
    /// await client.OnboardingLinks.PartnerCreateClientOnboardingLinkAsync(
    ///     new OnboardingLinkCreatePayload
    ///     {
    ///         ClientId = "client_id",
    ///         Steps = new List&lt;OnboardingLinkStepTypeEnum&gt;()
    ///         {
    ///             OnboardingLinkStepTypeEnum.IdVerification,
    ///             OnboardingLinkStepTypeEnum.OpenBanking,
    ///         },
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<OnboardingLinkCreateResponse> PartnerCreateClientOnboardingLinkAsync(
        OnboardingLinkCreatePayload request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<OnboardingLinkCreateResponse>(
            PartnerCreateClientOnboardingLinkAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Retrieve a single onboarding link with its full address, step states, and activity history newest first.
    /// </summary>
    /// <example><code>
    /// await client.OnboardingLinks.PartnerGetClientOnboardingLinkAsync(
    ///     new PartnerGetClientOnboardingLinkRequest { ClientId = "client_id", LinkId = "link_id" }
    /// );
    /// </code></example>
    public WithRawResponseTask<OnboardingLinkDetailResponse> PartnerGetClientOnboardingLinkAsync(
        PartnerGetClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<OnboardingLinkDetailResponse>(
            PartnerGetClientOnboardingLinkAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Cancel an open onboarding link so it can no longer be used.
    /// </summary>
    /// <example><code>
    /// await client.OnboardingLinks.PartnerCancelClientOnboardingLinkAsync(
    ///     new PartnerCancelClientOnboardingLinkRequest { ClientId = "client_id", LinkId = "link_id" }
    /// );
    /// </code></example>
    public WithRawResponseTask<OnboardingLinkDetailResponse> PartnerCancelClientOnboardingLinkAsync(
        PartnerCancelClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<OnboardingLinkDetailResponse>(
            PartnerCancelClientOnboardingLinkAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Email the reminder template listing remaining open steps for an open link whose person has an email address.
    /// </summary>
    /// <example><code>
    /// await client.OnboardingLinks.PartnerRemindClientOnboardingLinkAsync(
    ///     new PartnerRemindClientOnboardingLinkRequest { ClientId = "client_id", LinkId = "link_id" }
    /// );
    /// </code></example>
    public WithRawResponseTask<OnboardingLinkDetailResponse> PartnerRemindClientOnboardingLinkAsync(
        PartnerRemindClientOnboardingLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<OnboardingLinkDetailResponse>(
            PartnerRemindClientOnboardingLinkAsyncCore(request, options, cancellationToken)
        );
    }
}
