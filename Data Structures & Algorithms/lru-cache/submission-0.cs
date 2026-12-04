public class LRUCache {

    int _capacity = 0;
    Node _head = null;
    Node _tail = null;
    Dictionary<int, Node> map = new();

    public LRUCache(int capacity) {
        this._capacity = capacity;
        _head = new();
        _tail = new();
        _head.next = _tail;
        _tail.prev = _tail.prev;
    }
    
    public int Get(int key) {
        if(map.TryGetValue(key, out var val)){
            Touch(val);
            return val.value;
        }
        return -1;
    }
    
    public void Put(int key, int value) {
        if(map.TryGetValue(key, out var existing)){
            existing.value = value;
            Touch(existing);
            return;
        }

        if(map.Count == _capacity){
            Evict();
        }

        Node n = new Node(key, value);
        AddFirst(n);
        map[key] = n;
    }

    private void Touch(Node n){
        Detach(n);
        AddFirst(n);
    }

    private void Evict(){
        Node lru = _tail.prev;

        if(lru == _head){
            return;
        }

        Detach(lru);
        map.Remove(lru.key);
    }

    private void Detach(Node n){
        n.prev.next = n.next;
        n.next.prev = n.prev;
    }

    private void AddFirst(Node n){
        n.prev = _head;
        n.next = _head.next;
        
        _head.next.prev = n;
        _head.next = n;
    }

    private sealed class Node{
        
        public int key;
        public int value;
        public Node next;
        public Node prev;

        public Node(){}

        public Node(int key, int value){
            this.key = key;
            this.value = value;
        }
    }
}
