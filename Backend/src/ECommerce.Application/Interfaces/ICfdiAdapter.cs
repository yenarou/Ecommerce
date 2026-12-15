using ECommerce.Application.DTOs;

namespace ECommerce.Application.Interfaces;

public interface ICfdiAdapter
{
    Task<CfdiIssueResult> IssueAsync(CfdiIssueRequest request, CancellationToken cancellationToken = default);
}
