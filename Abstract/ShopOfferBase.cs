using System.Collections.Generic;
using JetBrains.Annotations;
using Systems.SimpleCore.Operations;
using Systems.SimpleShops.Data.Context;
using Systems.SimpleShops.Operations;
using UnityEngine;

namespace Systems.SimpleShops.Abstract
{
    public abstract class ShopOfferBase : ScriptableObject
    {
        [field: SerializeField] public string Category { get; private set; } = string.Empty;

        [SerializeField] private List<ShopExchangeDefinition> _customerCosts =
            new List<ShopExchangeDefinition>();

        [SerializeField] private List<ShopExchangeDefinition> _customerReturns =
            new List<ShopExchangeDefinition>();

        public IReadOnlyList<ShopExchangeDefinition> CustomerCosts => _customerCosts;
        public IReadOnlyList<ShopExchangeDefinition> CustomerReturns => _customerReturns;

        protected internal virtual OperationResult CanTransact(in ShopTransactionContext context)
            => ShopOperations.Permitted();

        protected internal virtual void OnTransactionCompleted(
            in ShopTransactionContext context,
            in OperationResult result)
        {
        }

        protected internal virtual void OnTransactionFailed(
            in ShopTransactionContext context,
            in OperationResult result)
        {
        }

#if UNITY_INCLUDE_TESTS
        internal void ConfigureForTests(
            string category,
            [CanBeNull] IReadOnlyList<ShopExchangeDefinition> customerCosts,
            [CanBeNull] IReadOnlyList<ShopExchangeDefinition> customerReturns)
        {
            Category = category;
            CopyList(customerCosts, _customerCosts);
            CopyList(customerReturns, _customerReturns);
        }

        private static void CopyList<TItem>(
            [CanBeNull] IReadOnlyList<TItem> source,
            [NotNull] List<TItem> destination)
        {
            destination.Clear();
            if (ReferenceEquals(source, null)) return;

            for (int i = 0; i < source.Count; i++)
            {
                destination.Add(source[i]);
            }
        }
#endif
    }
}
