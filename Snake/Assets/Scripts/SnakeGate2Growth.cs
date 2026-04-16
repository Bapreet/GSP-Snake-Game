
using System.Collections.Generic;
using UnityEngine;

public class SnakeGate2Growth : MonoBehaviour
{
    [Header("Movement")]
    public float moveInterval = 0.2f;
    public float stepSize = 1f;

    [Header("Body Segments List")]
    public List<Transform> segments = new List<Transform>();

    [Header("Gate 2 Growth")]
    public Transform bodySegmentPrefab;
    [Header("Gate 3 Face Trigger")]
    public Transform faceTrigger;

    [Header("Speed Ramp (Expansion)")]
    public int foodsPerSpeedUp = 5;        // every 5 foods
    public float intervalDecrease = 0.02f; // how much faster each time (lower = faster)
    public float minMoveInterval = 0.06f;  // cap so it doesn't get too fast

    private int foodsEaten = 0;

    private Vector2 direction = Vector2.right;
    private float timer;

    private bool isGameOver = false;

    

    void Awake()
    {
        
        if (segments == null)
            segments = new List<Transform>();
    }

    void Start()
    {
        timer = moveInterval;
        UpdateFacePosition();
    }

    void Update()
    {
        if (isGameOver) return;

        ReadInput();

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = moveInterval;
            MoveOneStep();
        }
    }

    void ReadInput()
    {
        bool changed = false;

        if (Input.GetKeyDown(KeyCode.W) && direction != Vector2.down)
        {
            direction = Vector2.up;
            changed = true;
        }
        else if (Input.GetKeyDown(KeyCode.S) && direction != Vector2.up)
        {
            direction = Vector2.down;
            changed = true;
        }
        else if (Input.GetKeyDown(KeyCode.A) && direction != Vector2.right)
        {
            direction = Vector2.left;
            changed = true;
        }
        else if (Input.GetKeyDown(KeyCode.D) && direction != Vector2.left)
        {
            direction = Vector2.right;
            changed = true;
        }

        if (changed)
            UpdateFacePosition();
    }

    void MoveOneStep()
    {
        Vector3 prevPos = transform.position;

        // Move head
        transform.position = prevPos + (Vector3)(direction * stepSize);

        // Move body
        for (int i = 0; i < segments.Count; i++)
        {
            Vector3 temp = segments[i].position;
            segments[i].position = prevPos;
            prevPos = temp;
        }

        
    }

    // Gate 2: spawn a new segment at the tail (not on the head)
    void Grow()
    {
        Vector3 spawnPos;

        if (segments.Count == 0)
        {
            
            spawnPos = transform.position - (Vector3)(direction * stepSize);
        }
        else
        {
            
            spawnPos = segments[segments.Count - 1].position;
        }

        Transform newSeg = Instantiate(bodySegmentPrefab, spawnPos, Quaternion.identity);
        newSeg.tag = "Body";

        
        Collider2D segCol = newSeg.GetComponent<Collider2D>();
        if (segCol != null) segCol.isTrigger = true;

        segments.Add(newSeg);

       
    }

    // Gate 3: self-collision
    void GameOver()
    {
        isGameOver = true;
        Debug.Log("GAME OVER");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver) return;

        if (other.CompareTag("Food"))
        {
            Destroy(other.gameObject);
            Grow();

            foodsEaten++;

            //  Speed ramp: every 5 foods, increase speed
            if (foodsEaten % foodsPerSpeedUp == 0)
            {
                moveInterval = Mathf.Max(minMoveInterval, moveInterval - intervalDecrease);
                timer = moveInterval; // makes the change feel immediate
                Debug.Log("Speed Up! New moveInterval: " + moveInterval);
            }

            FoodSpawner spawner = FindObjectOfType<FoodSpawner>();
            if (spawner != null) spawner.SpawnFood();

            return;
        }

    }
    void UpdateFacePosition()
    {
        if (faceTrigger == null) return;

    
        Vector3 offset = (Vector3)(direction * (stepSize * 0.5f));
        faceTrigger.localPosition = offset;
    }


    public void FaceHitBody()
    {
        
        GameOver();
    }

}