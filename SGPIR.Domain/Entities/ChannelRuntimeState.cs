using SGPIR.Domain.Enums;
namespace SGPIR.Domain.Entities
{
    public sealed record ChannelRuntimeState
        (
        int ChannelId,
        ProviderStatus Status,
        int ProviderGlobalTpsCap,
        int ActiveReplicas,
        int InFlightCount,
        int QueueReadyCount,
        int QueueUnackedCount,
        DateTimeOffset? CooldownUntilUtc,
        DateTimeOffset LastStateChangeUtc
    ) : BaseEntity;
}
