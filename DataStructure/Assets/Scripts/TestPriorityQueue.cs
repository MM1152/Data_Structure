using UnityEngine;

public class TestPriorityQueue : MonoBehaviour
{
    private PriorityQueue<string , int> priorityQueue = new PriorityQueue<string , int>();

    private void Start()
    {
        priorityQueue.Enqueue("5" , 5);
        priorityQueue.Enqueue("3" , 3);
        priorityQueue.Enqueue("9" , 9);
        priorityQueue.Enqueue("2" , 2);
        priorityQueue.Enqueue("7" , 7);

        Debug.Log(priorityQueue.Dequeue());
        Debug.Log(priorityQueue.Dequeue());
        Debug.Log(priorityQueue.Dequeue());
        Debug.Log(priorityQueue.Dequeue());
        Debug.Log(priorityQueue.Dequeue());
    }
}