using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject[] animalPrefabs;
    public int animalIndex;
    private float spawnRangeX = 24.5f;
    private float spawnPosZ = 100f;

    private float startDelay = 2;
    private float spwanInterval = 1.5f;
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, spwanInterval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnRandomAnimal()
    {
    
        // Randomly generate animal index and spawn position
        Vector3 spwanPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        Instantiate(animalPrefabs[animalIndex], spwanPos,
        animalPrefabs[animalIndex].transform.rotation);
    
    }
}
