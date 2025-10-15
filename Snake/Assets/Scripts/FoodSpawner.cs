using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;

    private float minX = -8f, maxX = 8f;
    private float minY = -4f, maxY = 4f;

    // Start is called before the first frame update
    void Start()
    {
        SpawnFood();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //public void SpawnFood()
    // {
    //     if (GameObject.FindGameObjectWithTag("Food") != null) return;

    //     Vector2 spawnPosition = GetValidSpawnPosition();
    //     Instantiate(foodPrefab, spawnPosition, Quaternion.identity);
    // }

    public void SpawnFood()
    {
        // Remove the check for existing food, or fix it
        // GameObject.FindGameObjectWithTag can be delayed

        // Instead, let's always spawn food and rely on the fact that we destroy the old one
        Vector2 spawnPosition = GetValidSpawnPosition();
        Instantiate(foodPrefab, spawnPosition, Quaternion.identity);
        Debug.Log("New food spawned at: " + spawnPosition);
    }

    //public void SpawnFood()
    //{
    //    if (GameObject.FindGameObjectWithTag("Food") != null)
    //    {
    //        Debug.Log("Food already exists, not spawning new one");
    //        return;
    //    }

    //    Debug.Log("Attempting to spawn new food");
    //    Vector2 spawnPosition = GetValidSpawnPosition();
    //    Instantiate(foodPrefab, spawnPosition, Quaternion.identity);
    //    Debug.Log("New food spawned at: " + spawnPosition);
    //}

    Vector2 GetValidSpawnPosition()
    {
        Vector2 spawnPosition;
        bool positionValid = false;
        int attempts = 0;

        do
        {
            spawnPosition = new Vector2(Mathf.Round(Random.Range(minX, maxX)), Mathf.Round(Random.Range(minY, maxY)));
            positionValid = true;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(spawnPosition, 0.4f);
            foreach (Collider2D collider in colliders)
            {
                if (collider.CompareTag("SnakeBody") || collider.CompareTag("ThePlayer"))
                {
                    positionValid = false;
                    break;
                }
            }
            attempts++;

            if (attempts >= 20)
            {
                Debug.Log("Couldn't find perfect position, spawning anyway");
                return spawnPosition;
            }

        } while (!positionValid && attempts < 50);



        return spawnPosition;

    }
}
