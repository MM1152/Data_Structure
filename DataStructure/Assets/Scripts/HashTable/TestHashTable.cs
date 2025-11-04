using UnityEngine;

public class TestHashTable : MonoBehaviour
{
    private ChainingHashTable<int, int> chainingHash;

    private void Awake()
    {
        chainingHash = new ChainingHashTable<int, int>();
        chainingHash.Add(1, 1);
        chainingHash.Add(2, 1);
        chainingHash.Add(3, 1);
        chainingHash.Add(4, 1);
        chainingHash.Add(5, 1);
        chainingHash.Add(1, 3);

        foreach(var data in chainingHash)
        {
            Debug.Log(data);
        }

        Debug.Log("REMOVE 이후");
        chainingHash.Remove(3);
        foreach (var data in chainingHash)
        {
            Debug.Log(data);
        }
        Debug.Log("index 로 찾기");
        Debug.Log(chainingHash[1]);
        Debug.Log("Keys");
        foreach(var data in chainingHash.Keys)
        {
            Debug.Log(data);
        }
    }
}