using AutoMapper;
using Kume.Administracion.Api.Request;
using Kume.Administracion.Api.Response;
using Kume.Administracion.Domain.Dto;
using Kume.Administracion.Domain.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Kume.Administracion.Api.Controllers;

[Route("api/organization")]
[ApiController]
public class OrganizationController(
    IOrganizationService organizationService,
    IMapper mapper) : ControllerBase
{
    [HttpGet("{id:int}", Name = nameof(GetById))]
    public async Task<ActionResult<OrganizationResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await organizationService.GetByIdAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Status switch
            {
                Ardalis.Result.ResultStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
                Ardalis.Result.ResultStatus.Invalid => UnprocessableEntity(result.ValidationErrors),
                _ => StatusCode(500, result.Errors)
            };
        }

        var response = mapper.Map<OrganizationResponse>(result.Value);
        return Ok(new { data = response });
    }

    [HttpPost(Name = nameof(Create))]
    public async Task<ActionResult<OrganizationResponse>> Create(
        CreateOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        var dto = mapper.Map<CreateOrganizationDto>(request);
        var result = await organizationService.CreateAsync(dto, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Status switch
            {
                Ardalis.Result.ResultStatus.Invalid => UnprocessableEntity(result.ValidationErrors),
                _ => StatusCode(500, result.Errors)
            };
        }

        var response = mapper.Map<OrganizationResponse>(result.Value);
        return CreatedAtRoute(nameof(GetById), new { id = response.Id }, new { data = response });
    }

    [HttpPut("{id:int}", Name = nameof(Update))]
    public async Task<ActionResult<OrganizationResponse>> Update(
        int id,
        UpdateOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        var dto = mapper.Map<UpdateOrganizationDto>(request);
        var result = await organizationService.UpdateAsync(id, dto, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Status switch
            {
                Ardalis.Result.ResultStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
                Ardalis.Result.ResultStatus.Invalid => UnprocessableEntity(result.ValidationErrors),
                _ => StatusCode(500, result.Errors)
            };
        }

        var response = mapper.Map<OrganizationResponse>(result.Value);
        return Ok(new { data = response });
    }

    [HttpDelete("{id:int}", Name = nameof(Delete))]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await organizationService.DeleteAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Status switch
            {
                Ardalis.Result.ResultStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
                _ => StatusCode(500, result.Errors)
            };
        }

        return NoContent();
    }
}
