public class Solution {

    public int[][] KClosest(int[][] points, int k) {
        PriorityQueue<int[], double> pq = new PriorityQueue<int[], double>(Comparer<double>.Create((x, y) => y.CompareTo(x)));
        int[] origin = new int[]{0, 0};

        foreach(var point in points){
            double dist = GetEuclideanDistance(origin, point);

            // Console.WriteLine(dist);
            pq.Enqueue(point, dist);

            if(pq.Count > k){
                pq.Dequeue();
            }
        }

        int[][] result = new int[k][];
        for(int i = 0; i < k; i++){
            result[i] = new int[2];
        }
        
        int index = 0;
        while(pq.Count > 0){
            
            pq.TryDequeue(out var point, out var _);
            result[index++] = point;
        }

        return result;
    }

    private static double GetEuclideanDistance(int[] p1, int[] p2){
        double sum = 0;

        for(int i = 0; i < p1.Length; i++){
            double diff = p1[i] - p2[i];
            sum += diff * diff;
        }
        // Console.WriteLine($"sum is {sum} with pointX: {p2[0]} pointY: {p2[1]}");

        return Math.Sqrt(sum);
    }
}
