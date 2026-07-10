using System;

namespace Systems.SimpleShops.Data.Enums
{
    [Flags]
    public enum ShopTransactionFlags
    {
        None = 0,
        IgnoreStoreConditions = 1 << 0,
        IgnoreOfferConditions = 1 << 1,
        IgnoreExchangeConditions = 1 << 2,
        AllowNonRevertibleEntries = 1 << 3
    }
}
