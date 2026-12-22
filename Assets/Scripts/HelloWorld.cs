
using UnityEngine;

public class HelloWorld : MonoBehaviour
{
    int count = 0;

    void Start()
    {
        Debug.Log("Hello World! Counter started.");
        InvokeRepeating("PrintCount", 1f, 1f);
    }

    void PrintCount()
    {
        count++;
        Debug.Log("Count: " + count);
    }
}

