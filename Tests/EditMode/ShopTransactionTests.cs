using System.Collections.Generic;
using NUnit.Framework;
using Systems.SimpleCore.Operations;
using Systems.SimpleCore.Utility.Enums;
using Systems.SimpleShops.Abstract;
using Systems.SimpleShops.Data.Enums;
using Systems.SimpleShops.Operations;

namespace Systems.SimpleShops.Tests
{
    public sealed class ShopTransactionTests : SimpleShopsTestBase
    {
        [Test]
        public void TryPurchase_WhenOfferBelongsToStore_CompletesExchangeAndCallbacks()
        {
            TestExchange price = CreateExchange(10);
            TestExchange goods = CreateExchange(1);
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { price },
                new List<ShopExchangeDefinition> { goods });
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });

            OperationResult result = store.TryPurchase(offer, new TestCustomer());

            AssertSimilar(ShopOperations.TransactionCompleted(), result);
            Assert.AreEqual(10, store.CustomerTaken);
            Assert.AreEqual(10, store.StoreGranted);
            Assert.AreEqual(1, store.StoreTaken);
            Assert.AreEqual(1, store.CustomerGranted);
            Assert.AreEqual(1, store.PurchaseCount);
            Assert.AreEqual(1, offer.PurchasedCount);
            Assert.AreEqual(0, store.PurchaseFailedCount);
        }

        [Test]
        public void TrySell_WhenOfferBelongsToStore_UsesSameExchangeDirection()
        {
            TestExchange item = CreateExchange(2);
            TestExchange payment = CreateExchange(15);
            TestSellOffer offer = CreateSellOffer(
                new List<ShopExchangeDefinition> { item },
                new List<ShopExchangeDefinition> { payment });
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });

            OperationResult result = store.TrySell(offer, new TestCustomer());

            AssertSimilar(ShopOperations.TransactionCompleted(), result);
            Assert.AreEqual(2, store.CustomerTaken);
            Assert.AreEqual(2, store.StoreGranted);
            Assert.AreEqual(15, store.StoreTaken);
            Assert.AreEqual(15, store.CustomerGranted);
            Assert.AreEqual(1, store.SellCount);
            Assert.AreEqual(1, offer.SoldCount);
        }

        [Test]
        public void CanPurchase_WhenOfferIsNotInStore_ReturnsOfferNotAvailable()
        {
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { CreateExchange() },
                new List<ShopExchangeDefinition> { CreateExchange() });
            TestStore store = CreateStore(new List<ShopOfferBase>());

            OperationResult result = store.CanPurchase(offer, new TestCustomer());

            AssertSimilar(ShopOperations.OfferNotAvailable(), result);
        }

        [Test]
        public void CanPurchase_WhenCustomerIsNull_ReturnsCustomerIsNull()
        {
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { CreateExchange() },
                new List<ShopExchangeDefinition> { CreateExchange() });
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });

            OperationResult result = store.CanPurchase(offer);

            AssertSimilar(ShopOperations.CustomerIsNull(), result);
        }

        [Test]
        public void TryPurchase_WhenOfferRejects_FailsWithoutSideEffectsAndFiresFailureCallbacks()
        {
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { CreateExchange(3) },
                new List<ShopExchangeDefinition> { CreateExchange(4) });
            offer.RejectPurchase = true;
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });

            OperationResult result = store.TryPurchase(offer, new TestCustomer());

            AssertSimilar(ShopOperations.Denied(), result);
            Assert.AreEqual(0, store.CustomerTaken);
            Assert.AreEqual(1, store.PurchaseFailedCount);
            Assert.AreEqual(1, offer.PurchaseFailedCount);
            Assert.AreEqual(0, offer.PurchasedCount);
        }

        [Test]
        public void TryPurchase_WithInternalAction_SuppressesCallbacks()
        {
            TestExchange price = CreateExchange(1);
            TestExchange goods = CreateExchange(1);
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { price },
                new List<ShopExchangeDefinition> { goods });
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });

            OperationResult result = store.TryPurchase(
                offer,
                new TestCustomer(),
                actionSource: ActionSource.Internal);

            AssertSimilar(ShopOperations.TransactionCompleted(), result);
            Assert.AreEqual(0, store.PurchaseCount);
            Assert.AreEqual(0, offer.PurchasedCount);
        }

        [Test]
        public void CanPurchase_WhenEntryIsNotRevertible_ReturnsNotRevertibleByDefault()
        {
            TestExchange price = CreateExchange(1, false);
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { price },
                new List<ShopExchangeDefinition>());
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });

            OperationResult result = store.CanPurchase(offer, new TestCustomer());

            AssertSimilar(ShopOperations.NotRevertible(), result);
        }

        [Test]
        public void CanPurchase_WithAllowNonRevertibleEntries_PermitsNonRevertibleEntry()
        {
            TestExchange price = CreateExchange(1, false);
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { price },
                new List<ShopExchangeDefinition>());
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });

            OperationResult result = store.CanPurchase(
                offer,
                new TestCustomer(),
                ShopTransactionFlags.AllowNonRevertibleEntries);

            AssertSimilar(ShopOperations.Permitted(), result);
        }

        [Test]
        public void TryPurchase_WhenLaterGrantFails_RevertsAppliedSteps()
        {
            TestExchange price = CreateExchange(5);
            TestExchange goods = CreateExchange(2);
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { price },
                new List<ShopExchangeDefinition> { goods });
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });
            store.FailGrantCustomer = true;

            OperationResult result = store.TryPurchase(offer, new TestCustomer());

            AssertSimilar(ShopOperations.GrantFailed(), result);
            Assert.AreEqual(5, store.CustomerTaken);
            Assert.AreEqual(5, store.StoreGranted);
            Assert.AreEqual(2, store.StoreTaken);
            Assert.AreEqual(2, store.StoreRefunded);
            Assert.AreEqual(5, store.StoreRolledBack);
            Assert.AreEqual(5, store.CustomerRefunded);
            Assert.AreEqual(1, store.PurchaseFailedCount);
        }

        [Test]
        public void TryPurchase_WhenRevertFails_ReturnsRevertFailed()
        {
            TestExchange price = CreateExchange(5);
            TestExchange goods = CreateExchange(2);
            TestPurchaseOffer offer = CreatePurchaseOffer(
                new List<ShopExchangeDefinition> { price },
                new List<ShopExchangeDefinition> { goods });
            TestStore store = CreateStore(new List<ShopOfferBase> { offer });
            store.FailGrantCustomer = true;
            store.FailRefundCustomer = true;

            OperationResult result = store.TryPurchase(offer, new TestCustomer());

            AssertSimilar(ShopOperations.RevertFailed(), result);
            Assert.AreEqual(1, store.PurchaseFailedCount);
        }
    }
}
