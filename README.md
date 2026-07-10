# SimpleShops

SimpleShops is a logic-level shop system for store-local offers and reversible transactions. It does not render UI and does not depend on inventory, economy, factions, reputation, quests, or items.

Stores are extensible `MonoBehaviour` components. Offers and exchange entries are `ScriptableObject` definitions owned by each store through its serialized offer list.

## Setup

1. Create a store component by inheriting from `StoreBase`.
2. Create customer types that implement `IShopCustomer`.
3. Create purchase offer assets by inheriting from `PurchaseOfferBase`.
4. Create sell offer assets by inheriting from `SellOfferBase`.
5. Create exchange entries by inheriting from `ShopExchangeDefinition`.
6. Add offer assets to the target store's offer list.
7. Override the store exchange hooks to handle project-owned resources such as currency, reputation, items, account flags, or custom barter state.

Offers are deliberately store-local. `ShopAPI` and `StoreBase` reject an offer that is not present in the store's `Offers` list.

## Transaction Model

Each offer has:

- `CustomerCosts`: entries taken from the customer and granted to the store.
- `CustomerReturns`: entries taken from the store and granted to the customer.

This direction is the same for purchase and sell offers. The offer type describes intent and callback names; the entry lists describe the actual resource movement.

For a purchase, a store might take coins from the customer and grant those coins to the store, then take an item from store stock and grant it to the customer.

For a sell offer, a store might take an item from the customer and grant it to store stock, then take coins from the store and grant them to the customer.

## Reversion

Transactions validate all entries first. By default every entry must support reversion:

- taken entries must support `RefundTaken`
- granted entries must support `RollbackGranted`

If a later step fails after earlier steps were applied, the API walks applied steps in reverse order and asks the store to undo them. If undoing fails, the final result is `ShopOperations.RevertFailed()`.

Use `ShopTransactionFlags.AllowNonRevertibleEntries` only for flows where the store can guarantee later steps will not fail, or where partial effects are acceptable.

## Store Hooks

```csharp
using Systems.SimpleCore.Operations;
using Systems.SimpleShops.Abstract;
using Systems.SimpleShops.Components;
using Systems.SimpleShops.Data.Context;
using Systems.SimpleShops.Data.Enums;
using Systems.SimpleShops.Operations;

namespace Game.Shops
{
    public sealed class TownStore : StoreBase
    {
        protected internal override OperationResult CanPurchaseOffer(in ShopTransactionContext context)
        {
            return ShopOperations.Permitted();
        }

        protected internal override OperationResult CanTakeExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            return HasResource(exchange, actor)
                ? ShopOperations.Permitted()
                : ShopOperations.ExchangeUnavailable();
        }

        protected internal override OperationResult TakeExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            return RemoveResource(exchange, actor)
                ? ShopOperations.Permitted()
                : ShopOperations.TakeFailed();
        }

        protected internal override OperationResult GrantExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            return AddResource(exchange, actor)
                ? ShopOperations.Permitted()
                : ShopOperations.GrantFailed();
        }

        protected internal override OperationResult RefundTakenExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            return AddResource(exchange, actor)
                ? ShopOperations.Permitted()
                : ShopOperations.RefundFailed();
        }

        protected internal override OperationResult RollbackGrantedExchange(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            in ShopTransactionContext context)
        {
            return RemoveResource(exchange, actor)
                ? ShopOperations.Permitted()
                : ShopOperations.RollbackFailed();
        }

        private bool HasResource(ShopExchangeDefinition exchange, ShopActor actor) => true;
        private bool RemoveResource(ShopExchangeDefinition exchange, ShopActor actor) => true;
        private bool AddResource(ShopExchangeDefinition exchange, ShopActor actor) => true;
    }
}
```

## Offers

```csharp
using Systems.SimpleShops.Abstract;

namespace Game.Shops
{
    public sealed class IronSwordPurchaseOffer : PurchaseOfferBase
    {
    }

    public sealed class IronSwordSellOffer : SellOfferBase
    {
    }
}
```

Override `CanPurchase`, `CanSell`, `OnPurchased`, `OnSold`, and failure callbacks when behavior belongs to the offer definition rather than the store instance.

## Customers

```csharp
using Systems.SimpleShops.Abstract;

namespace Game.Shops
{
    public sealed class PlayerShopCustomer : IShopCustomer
    {
    }
}
```

The core package only requires the marker interface. A project can implement it on an entity component, player account object, save-backed profile, or another customer model.

## Runtime Use

```csharp
OperationResult result = store.TryPurchase(ironSwordPurchaseOffer, playerCustomer);

if (!result)
{
    // Inspect result.systemCode and result.resultCode for shop-specific failure data.
}
```

Use `store.TrySell(sellOffer, customer)` for sell offers. Static `ShopAPI` overloads are available when caller code does not want to go through the store instance methods directly.

## Notes

- Rendering is intentionally external.
- Offers are not globally addressable by this package.
- The package depends on `SimpleCore` only.
- Store implementations own all resource side effects and can integrate with SimpleEconomy, SimpleInventory, SimpleFactions, or project-specific systems without adding dependencies to SimpleShops.
