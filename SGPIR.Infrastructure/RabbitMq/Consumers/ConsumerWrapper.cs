using SGPIR.Application.Repositories;

namespace SGPIR.Infrastructure.RabbitMq.Consumers
{
    //public readonly ISMSRepository _sMSRepository;
    
    public class ConsumerWrapper
    {
        public ConsumerWrapper(ISMSRepository  sMSRepository)
        {
            //this.handler = handler;
        }
        // we need to implement the retry mechanisem here 
    }
}
