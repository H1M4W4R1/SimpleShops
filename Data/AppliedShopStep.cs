using Systems.SimpleShops.Abstract;
using Systems.SimpleShops.Data.Enums;

namespace Systems.SimpleShops.Data
{
    internal readonly struct AppliedShopStep
    {
        public readonly ShopExchangeDefinition exchange;
        public readonly ShopActor actor;
        public readonly AppliedShopStepKind stepKind;

        public AppliedShopStep(
            ShopExchangeDefinition exchange,
            ShopActor actor,
            AppliedShopStepKind stepKind)
        {
            this.exchange = exchange;
            this.actor = actor;
            this.stepKind = stepKind;
        }
    }
}
