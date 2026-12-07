public class Solution {
    public int LeastInterval(char[] tasks, int n) {
        PriorityQueue<char, int> availableTasks = new PriorityQueue<char, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        var coolDownTasks = new PriorityQueue<(char taskName, int quantity), int>();

        Dictionary<char, int> taskMaps = new();

        foreach(var task in tasks){
            taskMaps[task] = taskMaps.GetValueOrDefault(task, 0) + 1;
        }

        foreach(var kv in taskMaps){
            availableTasks.Enqueue(kv.Key, kv.Value);
        }

        int interval = 0;

        while(availableTasks.Count > 0 || coolDownTasks.Count > 0){


            if(availableTasks.TryDequeue(out var task, out var quantity)){
                quantity--;

                if(quantity > 0) {                
                    coolDownTasks.Enqueue((task, quantity), interval + n + 1);
                }
            }

            
            interval++;

            if(coolDownTasks.Count > 0){
                while(coolDownTasks.TryPeek(out var item, out var intervals) && intervals <= interval)
                {   
                    coolDownTasks.TryDequeue(out var item1, out var _);
                    availableTasks.Enqueue(item1.taskName, item1.quantity);

                }
            } 
        }

        return interval;
    }
}
