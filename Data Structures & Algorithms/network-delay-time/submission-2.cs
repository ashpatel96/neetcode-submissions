public class Solution {
    public int NetworkDelayTime(int[][] times, int n, int k) {
        int[] distance = new int[n+1];
        Array.Fill(distance, int.MaxValue);
        distance[k] = 0;

        Dictionary<int, List<(int to, int dist)>> adjList = new Dictionary<int, List<(int to, int dist)>>();

        foreach(var time in times){
            int u = time[0];
            int v = time[1];
            int dist = time[2];

            if(!adjList.ContainsKey(u)){
                adjList[u] = new List<(int to, int dist)>();
            }
            adjList[u].Add((v, dist));
        }

        PriorityQueue<int, int> pq = new PriorityQueue<int, int>();
        pq.Enqueue(k, 0);

        while(pq.Count>0){
            pq.TryDequeue(out var node, out var dist);

            if(dist > distance[node]){
                continue;
            }

            if (adjList.TryGetValue(node, out var neighbours)) {
                foreach (var neighbour in neighbours) {
                    int nv = neighbour.to;
                    int nd = neighbour.dist + dist;

                    // Relax the edge
                    if (nd < distance[nv]) {
                        distance[nv] = nd;
                        pq.Enqueue(nv, nd);
                    }
                }
            }
        }

        int minimum = int.MinValue;
        for(int i=1;i<=n;i++){
            if(distance[i] == int.MaxValue){
                return -1;
            }
            minimum = Math.Max(minimum, distance[i]);
        }

        return minimum;
    }
}
