public class Solution {
    public bool CanJump(int[] nums) {
      int[] memo = new int[nums.Length];
      return DFS(0, nums, memo);
        
    }
    private bool DFS(int index, int[] nums, int[] memo){
        if(index >= nums.Length - 1){
            return true;
        }
        if(memo[index] != 0){
            return memo[index] == 1;
        }
        
        int maximum = Math.Min(index + nums[index], nums.Length - 1);

        for(int i = index + 1; i <= maximum; i++){
            if(DFS(i, nums, memo)){
                memo[i] = 1;
                return true;
            }
        }
        memo[index] = -1;
        return false;
    }
}
