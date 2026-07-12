using Systems.SimpleCore.Operations;
using UnityEngine;

namespace Systems.SimpleShops.Examples.Scripts
{
    [DisallowMultipleComponent]
    public sealed class ExampleShopScene : MonoBehaviour
    {
        [SerializeField] private ExampleShop _shop;
        [SerializeField] private ExampleShopCustomer _customer;
        [SerializeField] private ExamplePotionPurchaseOffer _purchaseOffer;
        [SerializeField] private ExamplePotionSellOffer _sellOffer;

        private void Start()
        {
            RunExample();
        }

        [ContextMenu("Run Shop Example")]
        public void RunExample()
        {
            OperationResult purchaseResult = _shop.TryPurchase(_purchaseOffer, _customer);
            OperationResult sellResult = _shop.TrySell(_sellOffer, _customer);
            Debug.Log("[SimpleShops] Purchase result: " + purchaseResult + ", sell result: " + sellResult + ", coins: " + _shop.CustomerCoins + ", items: " + _shop.CustomerItems + ", stock: " + _shop.ShopStock);
        }
    }
}
