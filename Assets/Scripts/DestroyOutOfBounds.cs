using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float topBound = 385;
    private float lowerbound = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        
        else if (transform.position.z < lowerbound)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
    }
}
