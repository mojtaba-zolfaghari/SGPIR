namespace SGPIR.Domain.Entities
{
    public sealed record SmsMessage(
        long SmsId,
        int CompanyId,
        int UserId,
        int CampaignId,
        int ChannelId,
        string Destination,
        string Body,
        int PartCount,
        DateTimeOffset CreatedAtUtc,
        string CorrelationId
    ) : BaseEntity;
}
