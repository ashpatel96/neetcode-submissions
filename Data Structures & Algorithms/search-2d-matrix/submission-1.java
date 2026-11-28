class Solution {
    public boolean searchMatrix(int[][] matrix, int target) {
        int m = matrix.length, n = matrix[0].length;
        int lo = 0, hi = (m*n);

        while(lo < hi){
            int mid = lo + (hi - lo)/2;
            
            int midr = mid/n;
            int midc = mid%n;

            if(matrix[midr][midc] == target){
                return true;
            }

            if(matrix[midr][midc] < target){
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return false;
    }
}
