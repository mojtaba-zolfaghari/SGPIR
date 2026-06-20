namespace SGPIR.Domain.Enums
{
    public enum DispatchAction
    {
        SubmitNow,
        DelayedRetry,
        PauseChannel,
        DeadLetter,
        Reject,
        DropDuplicate
    }
}
