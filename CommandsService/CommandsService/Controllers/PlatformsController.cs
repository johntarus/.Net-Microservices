using Microsoft.AspNetCore.Mvc;

namespace CommandsService.Controllers;

[ApiController]
[Route("api/commands/[controller]")]
public class PlatformsController : ControllerBase
{
    public PlatformsController()
    {
        
    }
    
    [HttpPost]
    public ActionResult TestInboundConnection()
    {
        Console.WriteLine("---> Inbound connection established # Command Service");
        return Ok("Inbound Test from Platform Controller");
    }
}