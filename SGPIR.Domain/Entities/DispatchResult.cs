using SGPIR.Domain.Enums;

namespace SGPIR.Domain.Entities
{
    public sealed record DispatchResult(
      DispatchAction Action,
      string ReasonCode,
         TimeSpan? RetryDelay,
    bool AckOriginalMessage,
    bool PublishRetryMessage,
    bool PersistAudit,
    bool IncrementRetryCount,
    bool PauseConsumer
) : BaseEntity;
}
