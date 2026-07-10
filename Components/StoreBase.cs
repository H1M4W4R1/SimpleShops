using System.Collections.Generic;
using JetBrains.Annotations;
using Systems.SimpleCore.Operations;
using Systems.SimpleCore.Utility.Enums;
using Systems.SimpleShops.Abstract;
using Systems.SimpleShops.Data.Context;
using Systems.SimpleShops.Data.Enums;
using Systems.SimpleShops.Operations;
using Systems.SimpleShops.Utility;
using UnityEngine;

namespace Systems.SimpleShops.Components
{
    public abstract class StoreBase : MonoBehaviour
    {
        [SerializeField] private List<ShopOfferBase> _offers = new List<ShopOfferBase>();

        public IReadOnlyList<ShopOfferBase> Offers => _offers;

        public OperationResult CanPurchase(
            [CanBeNull] PurchaseOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                this,
                offer,
                customer,
                ShopTransactionKind.Purchase,
                flags,
                actionSource);
            return ShopAPI.CanPurchase(in context);
        }

        public OperationResult TryPurchase(
            [CanBeNull] PurchaseOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                this,
                offer,
                customer,
                ShopTransactionKind.Purchase,
                flags,
                actionSource);
            return ShopAPI.TryPurchase(in context);
        }

        public OperationResult CanSell(
            [CanBeNull] SellOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                this,
                offer,
                customer,
                ShopTransactionKind.Sell,
                flags,
                actionSource);
            return ShopAPI.CanSell(in context);
        }

        public OperationResult TrySell(
            [CanBeNull] SellOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                this,
                offer,
                customer,
                ShopTransactionKind.Sell,
                flags,
                actionSource);
            return ShopAPI.TrySell(in context);
        }

        protected internal virtual OperationResult CanPurchaseOffer(in ShopTransactionContext context)
            => ShopOperations.Permitted();

        protected internal virtual OperationResult CanSellOffer(in ShopTransactionContext context)
            => ShopOperations.Permitted();

        protected internal virtual void OnPurchased(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            if (context.offer is PurchaseOfferBase purchaseOffer)
            {
                purchaseOffer.OnPurchased(in context, in result);
            }
        }

        protected internal virtual void OnPurchaseFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            if (context.offer is PurchaseOfferBase purchaseOffer)
            {
                purchaseOffer.OnPurchaseFailed(in context, in result);
            }
        }

        protected internal virtual void OnSold(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            if (context.offer is SellOfferBase sellOffer)
            {
                sellOffer.OnSold(in context, in result);
            }
        }

        protected internal virtual void OnSellFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            if (context.offer is SellOfferBase sellOffer)
            {
                sellOffer.OnSellFailed(in context, in result);
            }
        }

        protected internal virtual OperationResult CanTakeExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.ExchangeUnavailable();

        protected internal virtual OperationResult TakeExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.TakeFailed();

        protected internal virtual OperationResult CanRefundTakenExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.ExchangeUnavailable();

        protected internal virtual OperationResult RefundTakenExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.RefundFailed();

        protected internal virtual OperationResult CanGrantExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.ExchangeUnavailable();

        protected internal virtual OperationResult GrantExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.GrantFailed();

        protected internal virtual OperationResult CanRollbackGrantedExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.ExchangeUnavailable();

        protected internal virtual OperationResult RollbackGrantedExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.RollbackFailed();

#if UNITY_INCLUDE_TESTS
        internal void ConfigureOffersForTests([CanBeNull] IReadOnlyList<ShopOfferBase> offers)
        {
            _offers.Clear();
            if (ReferenceEquals(offers, null)) return;

            for (int i = 0; i < offers.Count; i++)
            {
                _offers.Add(offers[i]);
            }
        }
#endif
    }
}
