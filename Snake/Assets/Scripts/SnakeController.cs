using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SnakeController : MonoBehaviour
{
    public float snakeSpeed = 0.8f; //adjust for speed
    public GameObject snakeBodyPrefab;

    private Vector2 direction = Vector2.right;
    private List<Transform> snakeBodyParts =   new List<Transform>();
    private bool moving = false;
    private bool gameOver = false;
    public TMP_Text scoreText;
    // Start is called before the first frame update
    void Start()
    {
        snakeBodyParts.Add(transform);
        StartCoroutine(MoveSnake());
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        if (moving) return;

        if(Input.GetKeyDown(KeyCode.W) && direction != Vector2.down)
        {
            direction = Vector2.up;
            moving = true;
        }
        else if(Input.GetKeyDown(KeyCode.S) && direction != Vector2.up)
        {
            direction = Vector2.down;
            moving = true;

        }
        else if (Input.GetKeyDown(KeyCode.A) && direction != Vector2.right)
        {
            direction = Vector2.left;
            moving = true;

        }
        else if (Input.GetKeyDown(KeyCode.D) && direction != Vector2.left)
        {
            direction = Vector2.right;
            moving = true;

        }


    }

    IEnumerator MoveSnake()
    {
        while (!gameOver)
        {
            yield return new WaitForSeconds(0.3f);
            moving = false;

            for(int i = snakeBodyParts.Count - 1; i > 0; i--)
            {
                snakeBodyParts[i].position = snakeBodyParts[i-1].position;
            }

            Vector2 newPosition = (Vector2)transform.position + direction;
            transform.position = new Vector3(Mathf.Round(newPosition.x), Mathf.Round(newPosition.y), 0);


        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Food"))
        {
            GrowSnake();
            Destroy(other.gameObject);
            FindObjectOfType<FoodSpawner>().SpawnFood();
        }
        else if(other.CompareTag("Wall") || other.CompareTag("SnakeBody"))
        {
            GameOver();
        }
    }

    //void GrowSnake()
    //{
    //    Vector3 spawnPosition = snakeBodyParts[snakeBodyParts.Count-1].position;
    //    GameObject newBody = Instantiate(snakeBodyPrefab, spawnPosition, Quaternion.identity);
    //    snakeBodyParts.Add(newBody.transform);
    //}

    //void GrowSnake()
    //{
    //    // Spawn the new body part right behind the head
    //    Vector3 spawnPosition = transform.position - (Vector3)direction;
    //    GameObject newBody = Instantiate(snakeBodyPrefab, spawnPosition, Quaternion.identity);
    //    snakeBodyParts.Add(newBody.transform);
    //    Debug.Log("Snake grew! Total parts: " + snakeBodyParts.Count);
    //    ScoreController.Instance.SetScore(snakeBodyParts.Count);
    //}

    //void GrowSnake()
    //{
    //    // Spawn the new body part right behind the head
    //    Vector3 spawnPosition = transform.position - (Vector3)direction;
    //    GameObject newBody = Instantiate(snakeBodyPrefab, spawnPosition, Quaternion.identity);
    //    snakeBodyParts.Add(newBody.transform);
    //    Debug.Log("Snake grew! Total parts: " + snakeBodyParts.Count);

    //    // Add null check
    //    if (ScoreController.Instance != null)
    //    {
    //        ScoreController.Instance.SetScore(snakeBodyParts.Count - 1); // -1 because the head doesn't count as score
    //    }
    //}

    //void GrowSnake()
    //{
    //    Vector3 spawnPosition = transform.position - (Vector3)direction;
    //    GameObject newBody = Instantiate(snakeBodyPrefab, spawnPosition, Quaternion.identity);
    //    snakeBodyParts.Add(newBody.transform);

    //    // Update score directly
    //    if (scoreText != null)
    //    {
    //        scoreText.text = $"Score: {snakeBodyParts.Count - 1}";
    //    }
    //}

    void GrowSnake()
    {
        Vector3 spawnPosition = transform.position - (Vector3)direction;
        GameObject newBody = Instantiate(snakeBodyPrefab, spawnPosition, Quaternion.identity);
        snakeBodyParts.Add(newBody.transform);

        // Update score directly - FIXED: Use snakeBodyParts.Count - 1
        if (scoreText != null)
        {
            scoreText.text = $"Score: {snakeBodyParts.Count - 1}";
        }
        else
        {
            Debug.LogError("ScoreText reference is not set in the inspector!");
        }
    }

    //void GameOver()
    //{
    //    gameOver = true;
    //    Debug.Log("Game over! Score: " + (snakeBodyParts.Count -1));
    //}

    void GameOver()
    {
        gameOver = true;
        int finalScore = snakeBodyParts.Count - 1;
        Debug.Log("Game over! Score: " + finalScore);

        // Show game over screen
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowGameOver(finalScore);
        }
        else
        {
            Debug.LogError("GameManager instance not found!");
        }
    }
}
