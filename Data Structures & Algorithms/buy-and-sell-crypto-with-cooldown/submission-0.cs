public class Solution {
    public int MaxProfit(int[] prices) {
        return MaxProfit(0, true, prices, new Dictionary<(int, bool), int>());
    }

    private int MaxProfit(int index, bool isBuy, int[] prices, Dictionary<(int, bool), int> cache){
        if (index >= prices.Length){
            return 0;
        }

        if(cache.ContainsKey((index, isBuy))){
            return cache[(index, isBuy)];
        }

        if(isBuy){
            int buy = MaxProfit(index + 1, !isBuy, prices, cache) - prices[index];
            int coolDown = MaxProfit(index + 1, isBuy, prices, cache);
            cache[(index, isBuy)] = Math.Max(buy, coolDown);
        } else {
            int sell = MaxProfit(index + 2, !isBuy, prices, cache) + prices[index];
            int coolDown = MaxProfit(index + 1, isBuy, prices, cache);
            cache[(index, isBuy)] = Math.Max(sell, coolDown);
        }

        return cache[(index, isBuy)];
    }
}
