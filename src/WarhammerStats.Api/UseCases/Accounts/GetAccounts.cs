using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Accounts;

public sealed class GetAccounts
{
    private readonly AccountRepository _accounts;
    private readonly AccountResponseBuilder _responseBuilder;

    public GetAccounts(AccountRepository accounts, AccountResponseBuilder responseBuilder)
    {
        _accounts = accounts;
        _responseBuilder = responseBuilder;
    }

    public async Task<PaginatedResponse<AccountResponse>> ExecuteAsync(
        AccountListRequest request, CancellationToken cancellationToken)
    {
        var totalCount = await _accounts.CountAsync(request.Query, cancellationToken);
        var totalPages = (totalCount + request.PageSize - 1) / request.PageSize;
        var page = Math.Clamp(request.Page, 1, Math.Max(totalPages, 1));
        var accounts = await _accounts.GetPageAsync(request.Query, page, request.PageSize, cancellationToken);

        return new PaginatedResponse<AccountResponse>
        {
            Items = await _responseBuilder.BuildAsync(accounts, cancellationToken),
            Page = page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
        };
    }
}
