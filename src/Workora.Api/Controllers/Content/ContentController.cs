
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Content.Contracts;
using Workora.Application.Content.Services;
using Workora.Web.Responses;

namespace Workora.Api.Controllers.Content;

[ApiController]
[Route("api")]
public sealed class ContentController(ContentService service) : ControllerBase
{
    [HttpGet("membership/plans")]
    public async Task<ActionResult<ApiSuccessResponse<MembershipPlan[]>>> GetMembershipPlans(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetMembershipPlansAsync(ct)));

    [HttpGet("promotions")]
    public async Task<ActionResult<ApiSuccessResponse<Promotion[]>>> GetPromotions(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetPromotionsAsync(ct)));

    [HttpGet("faq")]
    public async Task<ActionResult<ApiSuccessResponse<Faq[]>>> GetFaq(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetFaqAsync(ct)));

    [HttpGet("contact")]
    public async Task<ActionResult<ApiSuccessResponse<ContactInfo>>> GetContact(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetContactAsync(ct)));
}
