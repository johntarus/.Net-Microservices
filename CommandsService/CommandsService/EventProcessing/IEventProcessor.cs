using CommandsService.Dtos;

namespace CommandsService.EventProcessing;

public interface IEventProcessor
{
    void ProcessEvent(string message);
}