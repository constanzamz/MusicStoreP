using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Dto.Request;
using MusicStore.Entities;
using MusicStore.Services.Abstractions;
using System.Security.Claims;

namespace MusicStore.Api.Controllers;

[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
    private readonly ISaleService service;

    public SalesController(ISaleService service)
    {
        this.service = service;
    }
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = Constants.RoleAdmin)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var response = await service.GetAsync(id);
        return response.Success ? Ok(response) : BadRequest(response);
    }
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost]
    public async Task<IActionResult> Post(SaleRequestDto request)
    {
        var email = HttpContext.User.Claims.First(p => p.Type == ClaimTypes.Email).Value;
        var response = await service.AddAsync(email, request);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = Constants.RoleAdmin)]
    [HttpGet("ListSalesByDate")]
    public async Task<IActionResult> GetByDate([FromQuery] SaleByDateSearchDto search, [FromQuery] PaginationDto pagination)
    {
        var response = await service.GetAsync(search, pagination);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("ListSales")]
    public async Task<IActionResult> Get(string email, [FromQuery] string? title, [FromQuery] PaginationDto pagination)
    {
        var response = await service.GetAsync(email, title, pagination);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}