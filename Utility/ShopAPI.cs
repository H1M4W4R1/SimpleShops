using System.Collections.Generic;
using JetBrains.Annotations;
using Systems.SimpleCore.Operations;
using Systems.SimpleCore.Utility.Enums;
using Systems.SimpleShops.Abstract;
using Systems.SimpleShops.Components;
using Systems.SimpleShops.Data;
using Systems.SimpleShops.Data.Context;
using Systems.SimpleShops.Data.Enums;
using Systems.SimpleShops.Operations;
using UnityEngine;

namespace Systems.SimpleShops.Utility
{
    public static class ShopAPI
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState() { }

        public static OperationResult CanPurchase(
            [CanBeNull] StoreBase store,
            [CanBeNull] PurchaseOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                store,
                offer,
                customer,
                ShopTransactionKind.Purchase,
                flags,
                actionSource);
            return CanPurchase(in context);
        }

        public static OperationResult CanPurchase(in ShopTransactionContext context)
        {
            OperationResult result = ValidateContext(in context, ShopTransactionKind.Purchase);
            if (!result) return result;

            PurchaseOfferBase purchaseOffer = (PurchaseOfferBase)context.offer;
            if ((context.flags & ShopTransactionFlags.IgnoreStoreConditions) == 0)
            {
                result = context.store.CanPurchaseOffer(in context);
                if (!result) return result;
            }

            if ((context.flags & ShopTransactionFlags.IgnoreOfferConditions) == 0)
            {
                result = purchaseOffer.CanPurchase(in context);
                if (!result) return result;
            }

            return ValidateExchanges(in context);
        }

        public static OperationResult TryPurchase(
            [CanBeNull] StoreBase store,
            [CanBeNull] PurchaseOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                store,
                offer,
                customer,
                ShopTransactionKind.Purchase,
                flags,
                actionSource);
            return TryPurchase(in context);
        }

        public static OperationResult TryPurchase(in ShopTransactionContext context)
        {
            OperationResult result = CanPurchase(in context);
            if (!result)
            {
                NotifyPurchaseFailed(in context, in result);
                return result;
            }

            result = ApplyTransaction(in context);
            if (!result)
            {
                NotifyPurchaseFailed(in context, in result);
                return result;
            }

            OperationResult completed = ShopOperations.TransactionCompleted();
            if (context.actionSource == ActionSource.Internal) return completed;
            context.store.OnPurchased(in context, in completed);
            return completed;
        }

        public static OperationResult CanSell(
            [CanBeNull] StoreBase store,
            [CanBeNull] SellOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                store,
                offer,
                customer,
                ShopTransactionKind.Sell,
                flags,
                actionSource);
            return CanSell(in context);
        }

        public static OperationResult CanSell(in ShopTransactionContext context)
        {
            OperationResult result = ValidateContext(in context, ShopTransactionKind.Sell);
            if (!result) return result;

            SellOfferBase sellOffer = (SellOfferBase)context.offer;
            if ((context.flags & ShopTransactionFlags.IgnoreStoreConditions) == 0)
            {
                result = context.store.CanSellOffer(in context);
                if (!result) return result;
            }

            if ((context.flags & ShopTransactionFlags.IgnoreOfferConditions) == 0)
            {
                result = sellOffer.CanSell(in context);
                if (!result) return result;
            }

            return ValidateExchanges(in context);
        }

        public static OperationResult TrySell(
            [CanBeNull] StoreBase store,
            [CanBeNull] SellOfferBase offer,
            [CanBeNull] IShopCustomer customer = null,
            ShopTransactionFlags flags = ShopTransactionFlags.None,
            ActionSource actionSource = ActionSource.External)
        {
            ShopTransactionContext context = new ShopTransactionContext(
                store,
                offer,
                customer,
                ShopTransactionKind.Sell,
                flags,
                actionSource);
            return TrySell(in context);
        }

        public static OperationResult TrySell(in ShopTransactionContext context)
        {
            OperationResult result = CanSell(in context);
            if (!result)
            {
                NotifySellFailed(in context, in result);
                return result;
            }

            result = ApplyTransaction(in context);
            if (!result)
            {
                NotifySellFailed(in context, in result);
                return result;
            }

            OperationResult completed = ShopOperations.TransactionCompleted();
            if (context.actionSource == ActionSource.Internal) return completed;
            context.store.OnSold(in context, in completed);
            return completed;
        }

        private static OperationResult ValidateContext(
            in ShopTransactionContext context,
            ShopTransactionKind expectedKind)
        {
            if (ReferenceEquals(context.store, null)) return ShopOperations.StoreIsNull();
            if (!context.store) return ShopOperations.StoreIsNull();
            if (ReferenceEquals(context.offer, null)) return ShopOperations.OfferIsNull();
            if (!context.offer) return ShopOperations.OfferIsNull();
            if (ReferenceEquals(context.customer, null)) return ShopOperations.CustomerIsNull();
            if (context.transactionKind != expectedKind) return ShopOperations.InvalidOfferType();

            if (expectedKind == ShopTransactionKind.Purchase &&
                context.offer is not PurchaseOfferBase)
                return ShopOperations.InvalidOfferType();

            if (expectedKind == ShopTransactionKind.Sell &&
                context.offer is not SellOfferBase)
                return ShopOperations.InvalidOfferType();

            if (!StoreHasOffer(context.store, context.offer)) return ShopOperations.OfferNotAvailable();
            return ShopOperations.Permitted();
        }

        private static bool StoreHasOffer([NotNull] StoreBase store, [NotNull] ShopOfferBase offer)
        {
            IReadOnlyList<ShopOfferBase> offers = store.Offers;
            for (int i = 0; i < offers.Count; i++)
            {
                if (ReferenceEquals(offers[i], offer)) return true;
            }

            return false;
        }

        private static OperationResult ValidateExchanges(in ShopTransactionContext context)
        {
            ShopOfferBase offer = context.offer;
            if (offer.CustomerCosts.Count == 0 && offer.CustomerReturns.Count == 0)
                return ShopOperations.NoExchanges();

            OperationResult result = ValidateTakeAndGrantList(
                offer.CustomerCosts,
                ShopActor.Customer,
                ShopActor.Store,
                in context);
            if (!result) return result;

            return ValidateTakeAndGrantList(
                offer.CustomerReturns,
                ShopActor.Store,
                ShopActor.Customer,
                in context);
        }

        private static OperationResult ValidateTakeAndGrantList(
            [NotNull] IReadOnlyList<ShopExchangeDefinition> exchanges,
            ShopActor takeFrom,
            ShopActor grantTo,
            in ShopTransactionContext context)
        {
            for (int i = 0; i < exchanges.Count; i++)
            {
                ShopExchangeDefinition exchange = exchanges[i];
                if (ReferenceEquals(exchange, null)) return ShopOperations.InvalidExchange();
                if (!exchange) return ShopOperations.InvalidExchange();

                OperationResult result = exchange.CanTake(takeFrom, in context);
                if (!result && (context.flags & ShopTransactionFlags.IgnoreExchangeConditions) == 0)
                    return result;

                result = exchange.CanGrant(grantTo, in context);
                if (!result && (context.flags & ShopTransactionFlags.IgnoreExchangeConditions) == 0)
                    return result;

                if ((context.flags & ShopTransactionFlags.AllowNonRevertibleEntries) != 0) continue;

                result = exchange.CanRefundTaken(takeFrom, in context);
                if (!result) return result;

                result = exchange.CanRollbackGranted(grantTo, in context);
                if (!result) return result;
            }

            return ShopOperations.Permitted();
        }

        private static OperationResult ApplyTransaction(in ShopTransactionContext context)
        {
            List<AppliedShopStep> appliedSteps = new List<AppliedShopStep>();
            OperationResult result = ApplyTakeAndGrantList(
                context.offer.CustomerCosts,
                ShopActor.Customer,
                ShopActor.Store,
                in context,
                appliedSteps);
            if (!result) return RevertOrFailure(in context, appliedSteps, in result);

            result = ApplyTakeAndGrantList(
                context.offer.CustomerReturns,
                ShopActor.Store,
                ShopActor.Customer,
                in context,
                appliedSteps);
            if (!result) return RevertOrFailure(in context, appliedSteps, in result);

            return ShopOperations.TransactionCompleted();
        }

        private static OperationResult ApplyTakeAndGrantList(
            [NotNull] IReadOnlyList<ShopExchangeDefinition> exchanges,
            ShopActor takeFrom,
            ShopActor grantTo,
            in ShopTransactionContext context,
            [NotNull] List<AppliedShopStep> appliedSteps)
        {
            for (int i = 0; i < exchanges.Count; i++)
            {
                ShopExchangeDefinition exchange = exchanges[i];
                OperationResult result = exchange.Take(takeFrom, in context);
                if (!result) return ShopOperations.TakeFailed();

                appliedSteps.Add(new AppliedShopStep(exchange, takeFrom, AppliedShopStepKind.Taken));

                result = exchange.Grant(grantTo, in context);
                if (!result) return ShopOperations.GrantFailed();

                appliedSteps.Add(new AppliedShopStep(exchange, grantTo, AppliedShopStepKind.Granted));
            }

            return ShopOperations.Permitted();
        }

        private static OperationResult RevertOrFailure(
            in ShopTransactionContext context,
            [NotNull] List<AppliedShopStep> appliedSteps,
            in OperationResult failure)
        {
            OperationResult revertResult = RevertAppliedSteps(in context, appliedSteps);
            return revertResult ? failure : ShopOperations.RevertFailed();
        }

        private static OperationResult RevertAppliedSteps(
            in ShopTransactionContext context,
            [NotNull] List<AppliedShopStep> appliedSteps)
        {
            for (int i = appliedSteps.Count - 1; i >= 0; i--)
            {
                AppliedShopStep step = appliedSteps[i];
                OperationResult result = step.stepKind == AppliedShopStepKind.Taken
                    ? step.exchange.RefundTaken(step.actor, in context)
                    : step.exchange.RollbackGranted(step.actor, in context);

                if (!result) return result;
            }

            return ShopOperations.Permitted();
        }

        private static void NotifyPurchaseFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            if (context.actionSource == ActionSource.Internal) return;
            if (ReferenceEquals(context.store, null)) return;
            if (!context.store) return;
            context.store.OnPurchaseFailed(in context, in result);
        }

        private static void NotifySellFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            if (context.actionSource == ActionSource.Internal) return;
            if (ReferenceEquals(context.store, null)) return;
            if (!context.store) return;
            context.store.OnSellFailed(in context, in result);
        }
    }
}
