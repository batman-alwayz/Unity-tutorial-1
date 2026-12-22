
using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    private Renderer objectRenderer;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            objectRenderer.material.color = Random.ColorHSV();
        }
    }
}
