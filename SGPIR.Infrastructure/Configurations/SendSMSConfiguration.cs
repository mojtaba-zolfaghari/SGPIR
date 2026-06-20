using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGPIR.Domain.Entities;

namespace SGPIR.Infrastructure.Configurations
{
    public class SendSMSConfiguration : IEntityTypeConfiguration<SmsMessage>
    {
        public void Configure(EntityTypeBuilder<SmsMessage> builder)
        {
            throw new NotImplementedException();
        }
    }
}
