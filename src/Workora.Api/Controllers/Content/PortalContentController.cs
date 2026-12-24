
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Content.Contracts;
using Workora.Application.Content.Services;
using Workora.Web.Responses;

namespace Workora.Api.Controllers.Content;

[ApiController]
[Route("api")]
public sealed class PortalContentController(PortalContentService service) : ControllerBase
{
    [HttpGet("membership/plans")]
    public ActionResult<ApiSuccessResponse<MembershipPlan[]>> GetMembershipPlans() =>
        Ok(ApiResponses.Success(service.GetMembershipPlans()));

    [HttpGet("promotions")]
    public ActionResult<ApiSuccessResponse<Promotion[]>> GetPromotions() =>
        Ok(ApiResponses.Success(service.GetPromotions()));

    [HttpGet("faq")]
    public ActionResult<ApiSuccessResponse<Faq[]>> GetFaq() =>
        Ok(ApiResponses.Success(service.GetFaq()));

    [HttpGet("contact")]
    public ActionResult<ApiSuccessResponse<ContactInfo>> GetContact() =>
        Ok(ApiResponses.Success(service.GetContact()));
}
