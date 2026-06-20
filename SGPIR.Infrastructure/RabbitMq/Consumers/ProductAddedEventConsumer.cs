using MassTransit;
using SGPIR.Domain.RabbitMq.Events;

namespace SGPIR.Infrastructure.RabbitMq.Consumers
{
    public class ProductAddedEventConsumer : IConsumer<UserAddedEvent>
    {
        public Task Consume(ConsumeContext<UserAddedEvent> context)
        {
            Console.WriteLine($"Received Event: {context.Message.Id} - {context.Message.Name} - {context.Message.Price}");
            return Task.CompletedTask;
        }
    }
}
