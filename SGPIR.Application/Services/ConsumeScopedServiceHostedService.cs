
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SGPIR.Application.Services
{
    public class ConsumeScopedServiceHostedService : BackgroundService
    {
        private readonly ILogger<ConsumeScopedServiceHostedService> _logger;

        public ConsumeScopedServiceHostedService(IServiceProvider services,
            ILogger<ConsumeScopedServiceHostedService> logger)
        {
            Services = services;
            _logger = logger;
        }

        public IServiceProvider Services { get; }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // we need to read the configuration by using global:: keyword  to access the app setting specific in the microservice 
            //so we get the RetryExtension from DB or file or app setting whereever we need to and fetch it here you used the table and i think 
            //this is not the good idea to store such data and fetch it everytine from database mr Ebrahimi 

            //i used to use this scenario 
            //    "retryHours": [
    //        "00:00",
    //  "03:00",
    //  "06:00",
    //  "08:00",
    //  "10:00",
    //  "12:00"
    //]

            //and it is works perfectly for that buesiness 
            //get last time excuted in the DispatchResult and 
            _logger.LogInformation(
                "Consume Scoped Service Hosted Service running.");
            if (!stoppingToken.IsCancellationRequested) 
            {
                //check the time if it hits the time then excuted 
                if (true)
                {
                    await DoWork(stoppingToken);
                }
                //sleep untill next time and set the minute - next check .tomilisecond() to set it to sleeper 
                else
                {
                    Thread.Sleep(1000);
                }

            }

        }

        private async Task DoWork(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Consume Scoped Service Hosted Service is working.");
            //ok in here we fetch the data from cache service like redis or mongo or etc and send it to the NEW(not that same exchange to send sms requrarly ) exchange to retry it 
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Consume Scoped Service Hosted Service is stopping.");

            await base.StopAsync(stoppingToken);
        }
    }
}
