using System.Collections.Generic;
using NUnit.Framework;
using Systems.SimpleCore.Operations;
using Systems.SimpleShops.Abstract;
using Systems.SimpleShops.Components;
using Systems.SimpleShops.Data.Context;
using Systems.SimpleShops.Data.Enums;
using Systems.SimpleShops.Operations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Systems.SimpleShops.Tests
{
    public abstract class SimpleShopsTestBase
    {
        private readonly List<Object> _createdObjects = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = _createdObjects.Count - 1; i >= 0; i--)
            {
                Object createdObject = _createdObjects[i];
                if (createdObject) Object.DestroyImmediate(createdObject);
            }

            _createdObjects.Clear();
        }

        protected TestStore CreateStore(IReadOnlyList<ShopOfferBase> offers)
        {
            GameObject gameObject = Track(new GameObject(nameof(TestStore)));
            gameObject.SetActive(false);
            TestStore store = gameObject.AddComponent<TestStore>();
            store.ConfigureOffersForTests(offers);
            return store;
        }

        protected TestPurchaseOffer CreatePurchaseOffer(
            IReadOnlyList<ShopExchangeDefinition> costs,
            IReadOnlyList<ShopExchangeDefinition> returns)
        {
            TestPurchaseOffer offer = Track(ScriptableObject.CreateInstance<TestPurchaseOffer>());
            offer.ConfigureForTests("Purchase", costs, returns);
            return offer;
        }

        protected TestSellOffer CreateSellOffer(
            IReadOnlyList<ShopExchangeDefinition> costs,
            IReadOnlyList<ShopExchangeDefinition> returns)
        {
            TestSellOffer offer = Track(ScriptableObject.CreateInstance<TestSellOffer>());
            offer.ConfigureForTests("Sell", costs, returns);
            return offer;
        }

        protected TestExchange CreateExchange(int amount = 1, bool supportsRevert = true)
        {
            TestExchange exchange = Track(ScriptableObject.CreateInstance<TestExchange>());
            exchange.ConfigureForTests(amount, supportsRevert);
            return exchange;
        }

        protected TUnityObject Track<TUnityObject>(TUnityObject unityObject)
            where TUnityObject : Object
        {
            _createdObjects.Add(unityObject);
            return unityObject;
        }

        protected static void AssertSimilar(OperationResult expected, OperationResult actual)
        {
            Assert.IsTrue(
                OperationResult.AreSimilar(expected, actual),
                "Expected similar result to " + expected + " but received " + actual);
        }
    }

    public sealed class TestCustomer : IShopCustomer
    {
    }

    public sealed class TestExchange : ShopExchangeDefinition
    {
    }

    public sealed class TestPurchaseOffer : PurchaseOfferBase
    {
        public bool RejectPurchase { get; set; }
        public int PurchasedCount { get; private set; }
        public int PurchaseFailedCount { get; private set; }

        protected internal override OperationResult CanPurchase(in ShopTransactionContext context)
        {
            if (RejectPurchase) return ShopOperations.Denied();
            return base.CanPurchase(in context);
        }

        protected internal override void OnPurchased(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            PurchasedCount++;
        }

        protected internal override void OnPurchaseFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            PurchaseFailedCount++;
        }
    }

    public sealed class TestSellOffer : SellOfferBase
    {
        public bool RejectSell { get; set; }
        public int SoldCount { get; private set; }
        public int SellFailedCount { get; private set; }

        protected internal override OperationResult CanSell(in ShopTransactionContext context)
        {
            if (RejectSell) return ShopOperations.Denied();
            return base.CanSell(in context);
        }

        protected internal override void OnSold(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            SoldCount++;
        }

        protected internal override void OnSellFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            SellFailedCount++;
        }
    }

    public sealed class TestStore : StoreBase
    {
        public bool RejectPurchase { get; set; }
        public bool RejectSell { get; set; }
        public bool RejectCanGrantStore { get; set; }
        public bool FailGrantCustomer { get; set; }
        public bool FailRefundCustomer { get; set; }
        public int CustomerTaken { get; private set; }
        public int CustomerGranted { get; private set; }
        public int CustomerRefunded { get; private set; }
        public int CustomerRolledBack { get; private set; }
        public int StoreTaken { get; private set; }
        public int StoreGranted { get; private set; }
        public int StoreRefunded { get; private set; }
        public int StoreRolledBack { get; private set; }
        public int PurchaseCount { get; private set; }
        public int PurchaseFailedCount { get; private set; }
        public int SellCount { get; private set; }
        public int SellFailedCount { get; private set; }

        protected internal override OperationResult CanPurchaseOffer(in ShopTransactionContext context)
        {
            if (RejectPurchase) return ShopOperations.Denied();
            return ShopOperations.Permitted();
        }

        protected internal override OperationResult CanSellOffer(in ShopTransactionContext context)
        {
            if (RejectSell) return ShopOperations.Denied();
            return ShopOperations.Permitted();
        }

        protected internal override void OnPurchased(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            PurchaseCount++;
            base.OnPurchased(in context, in result);
        }

        protected internal override void OnPurchaseFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            PurchaseFailedCount++;
            base.OnPurchaseFailed(in context, in result);
        }

        protected internal override void OnSold(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            SellCount++;
            base.OnSold(in context, in result);
        }

        protected internal override void OnSellFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
            SellFailedCount++;
            base.OnSellFailed(in context, in result);
        }

        protected internal override OperationResult CanTakeExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.Permitted();

        protected internal override OperationResult TakeExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (actor == ShopActor.Customer)
                CustomerTaken += exchange.Amount;
            else
                StoreTaken += exchange.Amount;

            return ShopOperations.Permitted();
        }

        protected internal override OperationResult CanRefundTakenExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.Permitted();

        protected internal override OperationResult RefundTakenExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (actor == ShopActor.Customer && FailRefundCustomer) return ShopOperations.RefundFailed();
            if (actor == ShopActor.Customer)
                CustomerRefunded += exchange.Amount;
            else
                StoreRefunded += exchange.Amount;

            return ShopOperations.Permitted();
        }

        protected internal override OperationResult CanGrantExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (actor == ShopActor.Store && RejectCanGrantStore) return ShopOperations.ExchangeUnavailable();
            return ShopOperations.Permitted();
        }

        protected internal override OperationResult GrantExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (actor == ShopActor.Customer && FailGrantCustomer) return ShopOperations.GrantFailed();
            if (actor == ShopActor.Customer)
                CustomerGranted += exchange.Amount;
            else
                StoreGranted += exchange.Amount;

            return ShopOperations.Permitted();
        }

        protected internal override OperationResult CanRollbackGrantedExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
            => ShopOperations.Permitted();

        protected internal override OperationResult RollbackGrantedExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            if (actor == ShopActor.Customer)
                CustomerRolledBack += exchange.Amount;
            else
                StoreRolledBack += exchange.Amount;

            return ShopOperations.Permitted();
        }
    }
}
