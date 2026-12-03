public class Solution {
    public int FindCheapestPrice(int n, int[][] flights, int src, int dst, int k) {
        Dictionary<int, List<(int dest, int price)>> adjList = new();

        Dictionary<int, int> stops = new();

        //building graph
        foreach(var flight in flights){
            int source = flight[0];
            int dest = flight[1];
            int price = flight[2];

            if(!adjList.ContainsKey(source)){
                adjList[source] = new List<(int dest, int price)>();
            }

            adjList[source].Add((dest, price));
        }

        // maintaing destingation and stop it take to reach so can be use to check k constraint
        PriorityQueue<(int dest, int stop), int> pq = new PriorityQueue<(int dest, int stop), int>();

        pq.Enqueue((src, 0), 0);

        while(pq.Count > 0){

            pq.TryDequeue(out var curr, out var price);

            // reach to destination withing allowed k stops
            if(curr.dest == dst && curr.stop <= k + 1){
                return price;
            }
            // check if allowed to take any further stop
            if(curr.stop >= k + 1){
                continue;
            }

            // ppruning 
            if(stops.ContainsKey(curr.dest)){
                if(curr.stop >= stops[curr.dest]){
                    continue;
                }
            }
            stops[curr.dest] = curr.stop;

            int nStop = curr.stop + 1;

            if(adjList.ContainsKey(curr.dest)){
                foreach(var neighbour in adjList[curr.dest]){
                    int nPrice = price + neighbour.price;
                    pq.Enqueue((neighbour.dest, nStop), nPrice);
                }
            }
        }
        return -1;
    }
}
