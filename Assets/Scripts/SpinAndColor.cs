
using UnityEngine;

public class SpinAndColor : MonoBehaviour
{
    public float rotationSpeed = 100f;

    private Renderer objectRenderer;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        // Rotate the object continuously
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // Change colour when Space is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            objectRenderer.material.color = Random.ColorHSV();
        }
    }
}

