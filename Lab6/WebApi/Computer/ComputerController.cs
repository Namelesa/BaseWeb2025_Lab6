using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Lab6.Application.Computer;
using Lab6.Application.Computer.Dto;
using Lab6.Core.Computer;
using Lab6.WebApi.Computer.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Lab6.WebApi.Computer;

[ApiController]
[Route("api/[controller]")]
[ResultHandler]
public class ComputerController(
    IComputerOrchestrator computerOrchestrator,
    IMapper mapper
) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetComputerById([Required] Guid id) =>
        Ok(await computerOrchestrator.GetByIdAsync(id));

    [HttpGet("filter")]
    public async Task<IActionResult> GetComputersByFilter([Required, FromQuery] ComputerFilter filter) =>
        Ok(await computerOrchestrator.GetComputersByFilterAsync(filter));

    [HttpGet("serial/{serialNumber}")]
    public async Task<IActionResult> GetComputerBySerialNumber([Required] string serialNumber) =>
        Ok(await computerOrchestrator.GetComputersBySerialNumberAsync(serialNumber));

    [HttpPost("add")]
    public async Task<IActionResult> CreateComputer([Required, FromBody] ComputerContract request) =>
        Ok(await computerOrchestrator.AddAsync(Mapping(request)));

    [HttpPut("edit/{id:guid}")]
    public async Task<IActionResult>
        UpdateComputer([FromRoute] Guid id, [Required, FromBody] ComputerContract request) =>
        Ok(await computerOrchestrator.EditAsync(id, Mapping(request)));

    [HttpDelete("delete/{id:guid}")]
    public async Task<IActionResult> DeleteComputer([FromRoute] Guid id) => 
        Ok(await computerOrchestrator.DeleteAsync(id));
    private ComputerDto Mapping(ComputerContract request)
    {
        return mapper.Map<ComputerDto>(request);
    }
}