
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject lowObstaclePrefab;

    public float minSpawnTime = 1f;
    public float maxSpawnTime = 2f;

    public float sideDistance = 1.5f;
    public float gapClearance = 2f;

    public float normalObstacleOffset = -0.3f;
    public float lowObstacleOffset = 1.2f;

    private float timer;
    private float nextSpawnTime;

    private GameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
        SetNextSpawnTime();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            if (HasSafeGround())
            {
                SpawnObstacle();
            }

            timer = 0f;
            SetNextSpawnTime();
        }
    }

    bool HasSafeGround()
    {
        float x = transform.position.x;

        // Check the spawn position and both sides.
        for (float distance = -gapClearance;
             distance <= gapClearance;
             distance += 0.5f)
        {
            if (!CheckGround(x + distance))
                return false;
        }

        return true;
    }

    bool CheckGround(float x)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            new Vector2(x, 5f),
            Vector2.down,
            10f
        );

        return hit.collider != null &&
               hit.collider.CompareTag("Ground");
    }

    void SpawnObstacle()
    {
        if (gm == null) return;

        GameObject obstacle;

        if (Random.value < 0.5f)
        {
            Vector2 position = new Vector2(
                transform.position.x,
                transform.position.y + normalObstacleOffset
            );

            obstacle = Instantiate(
                obstaclePrefab,
                position,
                Quaternion.identity
            );
        }
        else
        {
            Vector2 position = new Vector2(
                transform.position.x,
                transform.position.y + lowObstacleOffset
            );

            obstacle = Instantiate(
                lowObstaclePrefab,
                position,
                Quaternion.identity
            );
        }

        ObstacleMovement movement =
            obstacle.GetComponent<ObstacleMovement>();

        if (movement != null)
            movement.speed = gm.currentGameSpeed;
    }

    void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }
}
