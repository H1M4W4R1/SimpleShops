using Systems.SimpleCore.Operations;

namespace Systems.SimpleShops.Operations
{
    public static class ShopOperations
    {
        public const ushort SYSTEM_SHOPS = 0x0011;

        public const ushort SUCCESS_TRANSACTION_COMPLETED = 0x0001;

        public const ushort ERROR_STORE_IS_NULL = 0x0001;
        public const ushort ERROR_OFFER_IS_NULL = 0x0002;
        public const ushort ERROR_INVALID_OFFER_TYPE = 0x0003;
        public const ushort ERROR_INVALID_AMOUNT = 0x0004;
        public const ushort ERROR_NO_EXCHANGES = 0x0005;
        public const ushort ERROR_INVALID_EXCHANGE = 0x0006;
        public const ushort ERROR_EXCHANGE_UNAVAILABLE = 0x0007;
        public const ushort ERROR_NOT_REVERTIBLE = 0x0008;
        public const ushort ERROR_TAKE_FAILED = 0x0009;
        public const ushort ERROR_GRANT_FAILED = 0x000A;
        public const ushort ERROR_REFUND_FAILED = 0x000B;
        public const ushort ERROR_ROLLBACK_FAILED = 0x000C;
        public const ushort ERROR_REVERT_FAILED = 0x000D;
        public const ushort ERROR_OFFER_NOT_AVAILABLE = 0x000E;
        public const ushort ERROR_CUSTOMER_IS_NULL = 0x000F;

        public static OperationResult Permitted()
            => OperationResult.Success(SYSTEM_SHOPS, OperationResult.SUCCESS_PERMITTED);

        public static OperationResult Denied()
            => OperationResult.Error(SYSTEM_SHOPS, OperationResult.ERROR_DENIED);

        public static OperationResult TransactionCompleted()
            => OperationResult.Success(SYSTEM_SHOPS, SUCCESS_TRANSACTION_COMPLETED);

        public static OperationResult StoreIsNull()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_STORE_IS_NULL);

        public static OperationResult CustomerIsNull()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_CUSTOMER_IS_NULL);

        public static OperationResult OfferIsNull()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_OFFER_IS_NULL);

        public static OperationResult OfferNotAvailable()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_OFFER_NOT_AVAILABLE);

        public static OperationResult InvalidOfferType()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_INVALID_OFFER_TYPE);

        public static OperationResult InvalidAmount()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_INVALID_AMOUNT);

        public static OperationResult NoExchanges()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_NO_EXCHANGES);

        public static OperationResult InvalidExchange()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_INVALID_EXCHANGE);

        public static OperationResult ExchangeUnavailable()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_EXCHANGE_UNAVAILABLE);

        public static OperationResult NotRevertible()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_NOT_REVERTIBLE);

        public static OperationResult TakeFailed()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_TAKE_FAILED);

        public static OperationResult GrantFailed()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_GRANT_FAILED);

        public static OperationResult RefundFailed()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_REFUND_FAILED);

        public static OperationResult RollbackFailed()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_ROLLBACK_FAILED);

        public static OperationResult RevertFailed()
            => OperationResult.Error(SYSTEM_SHOPS, ERROR_REVERT_FAILED);
    }
}
