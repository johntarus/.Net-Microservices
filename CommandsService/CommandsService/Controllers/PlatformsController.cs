using AutoMapper;
using CommandsService.Data;
using CommandsService.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CommandsService.Controllers;

[ApiController]
[Route("api/commands/[controller]")]
public class PlatformsController(ICommandRepo commandRepo, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<PlatformreadDto>> GetPlatforms()
    {
        Console.WriteLine("--> Getting Platforms from CommandsService");
        var platforms = commandRepo.GetAllPlatforms();
        return Ok(mapper.Map<IEnumerable<PlatformreadDto>>(platforms));
    }
    
    [HttpPost]
    public ActionResult TestInboundConnection()
    {
        Console.WriteLine("---> Inbound connection established # Command Service");
        return Ok("Inbound Test from Platform Controller");
    }
}