using Microsoft.AspNetCore.Mvc;
using Workora.Application.Content.Contracts;
using Workora.Application.Content.Services;

namespace Workora.Api.Controllers.Content;

[ApiController]
[Route("api")]
public sealed class PortalContentController(PortalContentService service) : ControllerBase
{
    [HttpGet("membership/plans")]
    public MembershipPlan[] GetMembershipPlans() => service.GetMembershipPlans();

    [HttpGet("promotions")]
    public Promotion[] GetPromotions() => service.GetPromotions();

    [HttpGet("faq")]
    public Faq[] GetFaq() => service.GetFaq();

    [HttpGet("contact")]
    public ActionResult<ContactInfo> GetContact() =>
        service.GetContact() is { } contact ? Ok(contact) : StatusCode(StatusCodes.Status503ServiceUnavailable);
}
