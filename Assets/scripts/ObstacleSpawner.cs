
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject lowObstaclePrefab;

    public float minSpawnTime = 1f;
    public float maxSpawnTime = 2f;

    public float baseSpeed = 5f;
    public float maxSpeed = 7f;

    public float groundCheckDistance = 2f;
    public float safeGroundWidth = 2f;

    public float normalObstacleOffset = -0.3f;
    public float lowObstacleOffset = 0.5f;

    private float timer;
    private float nextSpawnTime;

    void Start()
    {
        SetNextSpawnTime();
    }

    void Update()
    {
        Debug.Log("Obstacle Spawner is running");
        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            Debug.Log("Spawn timer reached");

            if (HasSafeGround())
            {
                Debug.Log("Safe ground detected");
                SpawnObstacle();
            }
            else
            {
                Debug.Log("Safe ground check FAILED");
            }

            timer = 0f;
            SetNextSpawnTime();
        }
    }

    bool HasSafeGround()
    {
        float halfWidth = safeGroundWidth / 2f;

        for (int i = 0; i <= 8; i++)
        {
            float x = Mathf.Lerp(
                transform.position.x - halfWidth,
                transform.position.x + halfWidth,
                i / 8f
            );

            RaycastHit2D hit = Physics2D.Raycast(
                new Vector2(x, 5f),
                Vector2.down,
                10f
            );

            Debug.DrawRay(
                new Vector3(x, 5f, 0f),
                Vector3.down * 10f,
                Color.red
            );

            if (hit.collider == null ||
                !hit.collider.CompareTag("Ground"))
            {
                return false;
            }
        }

        return true;
    }

    void SpawnObstacle()
    {
        Debug.Log("Spawning obstacle");

        GameManager gm = FindFirstObjectByType<GameManager>();

        float difficultyProgress = Mathf.InverseLerp(
            1f, gm.maxDifficulty, gm.difficulty
        );

        float currentSpeed = Mathf.Lerp(
            baseSpeed, maxSpeed, difficultyProgress
        );

        GameObject obstacle;

        if (Random.value < 0.5f)
        {
            Vector2 normalPosition = new Vector2(
                transform.position.x,
                transform.position.y + normalObstacleOffset
            );

            obstacle = Instantiate(
                obstaclePrefab,
                normalPosition,
                Quaternion.identity
            );
        }
        else
        {
            Vector2 lowPosition = new Vector2(
                transform.position.x,
                transform.position.y + lowObstacleOffset
            );

            obstacle = Instantiate(
                lowObstaclePrefab,
                lowPosition,
                Quaternion.identity
            );
        }

        ObstacleMovement movement =
            obstacle.GetComponent<ObstacleMovement>();

        if (movement != null)
        {
            movement.speed = currentSpeed;
        }
    }

    void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }
}
