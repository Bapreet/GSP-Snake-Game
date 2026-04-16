using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;

    // Pick your play area limits (adjust to your camera view)
    public Vector2 min = new Vector2(-8, -4);
    public Vector2 max = new Vector2(8, 4);

    public float stepSize = 0.5f; // match your snake step size

    void Start()
    {
        SpawnFood();
    }

    public void SpawnFood()
    {
        float x = Random.Range(min.x, max.x);
        float y = Random.Range(min.y, max.y);

        // snap to grid so it lines up with snake steps
        x = Mathf.Round(x / stepSize) * stepSize;
        y = Mathf.Round(y / stepSize) * stepSize;

        Instantiate(foodPrefab, new Vector3(x, y, 0), Quaternion.identity);
    }
}
