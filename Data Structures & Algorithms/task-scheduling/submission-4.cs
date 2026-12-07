public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        int cooldownSlots = n;

        // Max-heap: run the available task with the most executions left.
        var readyTasks = new PriorityQueue<char, int>(
            Comparer<int>.Create((leftCount, rightCount) =>
                rightCount.CompareTo(leftCount)));

        // Min-heap: look at the task that becomes eligible earliest.
        var coolingTasks =
            new PriorityQueue<(char TaskType, int RemainingRuns), int>();

        var runCountByTask = new Dictionary<char, int>();
        foreach (char taskType in tasks) {
            runCountByTask[taskType] =
                runCountByTask.GetValueOrDefault(taskType) + 1;
        }

        foreach (var entry in runCountByTask) {
            readyTasks.Enqueue(entry.Key, entry.Value);
        }

        int currentSlot = 0;

        while (readyTasks.Count > 0 || coolingTasks.Count > 0) {
            if (readyTasks.TryDequeue(out char taskType, out int remainingRuns)) {
                remainingRuns--;

                if (remainingRuns > 0) {
                    // The next cooldownSlots slots must pass before this task can run again.
                    int nextEligibleSlot = currentSlot + cooldownSlots + 1;
                    coolingTasks.Enqueue((taskType, remainingRuns), nextEligibleSlot);
                }
            }

            // A slot passes whether we ran a task or idled.
            currentSlot++;

            // Make tasks eligible before we schedule work for this slot.
            while (coolingTasks.TryPeek(out var coolingTask, out int eligibleSlot)
                   && eligibleSlot <= currentSlot) {
                coolingTasks.Dequeue();
                readyTasks.Enqueue(coolingTask.TaskType, coolingTask.RemainingRuns);
            }
        }

        return currentSlot;
    }
}