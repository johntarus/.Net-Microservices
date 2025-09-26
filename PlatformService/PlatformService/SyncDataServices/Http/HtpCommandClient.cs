using System.Text;
using System.Text.Json;
using PlatformService.Dtos;

namespace PlatformService.SyncDataServices.Http;

public class HtpCommandClient(HttpClient httpClient, IConfiguration configuration) : ICommandDataClient
{
    public async Task SendPlatformToCommand(PlatformReadDto platform)
    {
        var httpContent = new StringContent(
            JsonSerializer.Serialize(platform),
            Encoding.UTF8,
            "application/json"
        );
        var response = await httpClient.PostAsync($"{configuration["CommandService"]}", httpContent);
        Console.WriteLine(response.IsSuccessStatusCode
            ? "---> Command Service Received Platform successfully"
            : "---> Command Service Failed to receive Platform");
    }
}