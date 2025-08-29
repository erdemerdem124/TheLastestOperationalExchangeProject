namespace Finrix.Common.Definitions.Finance.Enums
{

    public enum CryptoTransferState
    {
        Initiated, Processing, InQueue, InBlockChain, ConfirmedBySender, ConfirmedByReceiver, Cancelled = -1, Rejected = -2
    }
}
