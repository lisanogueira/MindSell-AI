using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindSellAI.Application.DTOs.Offers;
using MindSellAI.Application.Interfaces.Services;
using MindSellAI.Domain.Enums;

namespace MindSellAI.Api.Controllers;

[ApiController]
[Route("api/offers")]
public sealed class OffersController : ControllerBase
{
    private readonly IProductOfferService _offerService;

    public OffersController(IProductOfferService offerService)
    {
        _offerService = offerService;
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType<ProductOfferDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductOfferDto>> Create(CreateOfferRequest request, CancellationToken cancellationToken)
    {
        var offer = await _offerService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetByLeadId), new { leadId = offer.LeadId }, offer);
    }

    [HttpGet("lead/{leadId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType<ProductOfferDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductOfferDto>> GetByLeadId(Guid leadId, CancellationToken cancellationToken)
    {
        var offer = await _offerService.GetByLeadIdAsync(leadId, cancellationToken);
        return Ok(offer);
    }
}
