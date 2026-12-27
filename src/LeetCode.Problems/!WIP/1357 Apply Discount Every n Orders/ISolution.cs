namespace LeetCode.Problems._1357_Apply_Discount_Every_n_Orders;

[PublicAPI]
public interface ISolution
{
    ICashier Create(int n, int discount, int[] products, int[] prices);
}
