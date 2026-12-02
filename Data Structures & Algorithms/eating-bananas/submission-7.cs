public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int lo = 1;
        int hi = piles.Max();
        int result = hi;

        while(lo <= hi){
            int mid = lo + (hi-lo)/2;
            
            if(CanFinished(mid, h, piles)){
                result = mid;
                hi = mid - 1;
            } else
            {
                lo = mid + 1;
            }
        }

        return result;
    }
    private bool CanFinished(long speed, int h, int[] piles){
        double totalHrs = 0;

        foreach(var pile in piles){
            totalHrs += Math.Ceiling((double)pile/speed);

            if (totalHrs > h) {
                return false;
            }
        }
        return totalHrs <= h;
    }

}
