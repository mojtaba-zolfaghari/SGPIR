using static MassTransit.Monitoring.Performance.BuiltInCounters;

namespace SGPIR.Domain.RabbitMq.Events
{
    public record IEventOrMessage : IEvent, IMessage;
    {
    }
}
