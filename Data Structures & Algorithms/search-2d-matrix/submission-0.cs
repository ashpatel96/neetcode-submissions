public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        int m = matrix.Length, n = matrix[0].Length;
        int lo = 0, hi = (m*n) - 1;

        while(lo <= hi){
            int mid = lo + (hi - lo)/2;

            int midr = mid/n;
            int midc = mid%n;
            
            if(matrix[midr][midc] == target){
                return true;
            }
            if(matrix[midr][midc] < target){
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
        return false;
    }
}
