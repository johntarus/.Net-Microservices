using AutoMapper;
using CommandsService.Data;
using CommandsService.Dtos;
using CommandsService.Model;
using Microsoft.AspNetCore.Mvc;

namespace CommandsService.Controllers;

[Route("api/commands/platforms/{platformId}/[controller]")]
[ApiController]
public class CommandsController(ICommandRepo commandRepo, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<CommandReadDto>> GetCommandsForPlatform(int platformId)
    {
        Console.WriteLine("--> Getting Commands for Platform");
        if (!commandRepo.PlatformExists(platformId))
            return NotFound();
        var commands = commandRepo.GetCommandsForPlatform(platformId);
        return Ok(mapper.Map<IEnumerable<CommandReadDto>>(commands));
    }
    
    [HttpGet("{commandId}", Name = "GetCommandForPlatform")]
    public ActionResult<CommandReadDto> GetCommandForPlatform(int platformId, int commandId)
    {
        Console.WriteLine($"--> Hit GetCommandForPlatform: {platformId} / {commandId}");
        if (!commandRepo.PlatformExists(platformId))
            return NotFound();
        var command = commandRepo.GetCommand(platformId, commandId);
        if (command == null)
            return NotFound();
        return Ok(mapper.Map<CommandReadDto>(command));
    }

    [HttpPost]
    public ActionResult<CommandReadDto> CreateCommandForPlatform(int platformId, CommandCreateDto commandDto)
    {
        Console.WriteLine($"--> Hit CreateCommandForPlatform: {platformId}");

        if (!commandRepo.PlatformExists(platformId))
        {
            return NotFound();
        }

        var command = mapper.Map<Command>(commandDto);

        commandRepo.CreateCommand(platformId, command);
        commandRepo.SaveChanges();

        var commandReadDto = mapper.Map<CommandReadDto>(command);

        return CreatedAtRoute(nameof(GetCommandForPlatform),
            new {platformId = platformId, commandId = commandReadDto.Id}, commandReadDto);
    }
}