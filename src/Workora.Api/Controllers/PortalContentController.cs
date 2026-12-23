using Microsoft.AspNetCore.Mvc;
using Workora.Application.Portal;
using Workora.Application.Services;

namespace Workora.Api.Controllers;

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
