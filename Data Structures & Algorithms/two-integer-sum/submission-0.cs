public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var seen = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++) {
            var difference = target - nums[i];

            if (seen.ContainsKey(difference)) {
                return [seen[difference], i];
            }
            seen[nums[i]] = i;
        }

        return [];
    }
}