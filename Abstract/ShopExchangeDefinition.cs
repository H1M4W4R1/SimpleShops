using Systems.SimpleCore.Operations;
using Systems.SimpleShops.Data.Context;
using Systems.SimpleShops.Data.Enums;
using Systems.SimpleShops.Operations;
using UnityEngine;

namespace Systems.SimpleShops.Abstract
{
    public abstract class ShopExchangeDefinition : ScriptableObject
    {
        [field: SerializeField] public int Amount { get; private set; } = 1;

        [field: SerializeField] public bool SupportsRevert { get; private set; } = true;

        protected internal virtual OperationResult CanTake(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (Amount <= 0) return ShopOperations.InvalidAmount();
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.CanTakeExchange(this, actor, in context);
        }

        protected internal virtual OperationResult Take(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.TakeExchange(this, actor, in context);
        }

        protected internal virtual OperationResult CanRefundTaken(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (!SupportsRevert) return ShopOperations.NotRevertible();
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.CanRefundTakenExchange(this, actor, in context);
        }

        protected internal virtual OperationResult RefundTaken(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (!SupportsRevert) return ShopOperations.NotRevertible();
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.RefundTakenExchange(this, actor, in context);
        }

        protected internal virtual OperationResult CanGrant(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (Amount <= 0) return ShopOperations.InvalidAmount();
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.CanGrantExchange(this, actor, in context);
        }

        protected internal virtual OperationResult Grant(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.GrantExchange(this, actor, in context);
        }

        protected internal virtual OperationResult CanRollbackGranted(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (!SupportsRevert) return ShopOperations.NotRevertible();
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.CanRollbackGrantedExchange(this, actor, in context);
        }

        protected internal virtual OperationResult RollbackGranted(
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (!SupportsRevert) return ShopOperations.NotRevertible();
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            return context.store.RollbackGrantedExchange(this, actor, in context);
        }

#if UNITY_INCLUDE_TESTS
        internal void ConfigureForTests(int amount, bool supportsRevert = true)
        {
            Amount = amount;
            SupportsRevert = supportsRevert;
        }
#endif
    }
}
