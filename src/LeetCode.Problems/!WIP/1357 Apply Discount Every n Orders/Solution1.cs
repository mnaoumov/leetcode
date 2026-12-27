namespace LeetCode.Problems._1357_Apply_Discount_Every_n_Orders;

/// <seealso href="TODO url">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public ICashier Create(int n, int discount, int[] products, int[] prices) => new Cashier(n, discount, products, prices);

    private sealed class Cashier : ICashier
    {
        private readonly int _discountCountStep;
        private readonly int _discountInPercents;
        private int _billsCount;
        private readonly Dictionary<int, int> _priceMap = new();

        public Cashier(int n, int discount, int[] products, int[] prices)
        {
            _discountCountStep = n;

            for (var i = 0; i < products.Length; i++)
            {
                _priceMap[products[i]] = prices[i];
            }

            _discountInPercents = discount;
        }

        public double GetBill(int[] product, int[] amount)
        {
            _billsCount++;

            var total = 0d;

            for (var i = 0; i < product.Length; i++)
            {
                total += _priceMap[product[i]] * amount[i];
            }

            if (_billsCount % _discountCountStep == 0)
            {
                total *= 1 - _discountInPercents / 100d;
            }

            return total;
        }
    }
}
