
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject lowObstaclePrefab;

    public float minSpawnTime = 1f;
    public float maxSpawnTime = 2f;

    public float sideDistance = 1.5f;

    public float normalObstacleOffset = -0.3f;
    public float lowObstacleOffset = 0.5f;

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
        float halfWidth = 1.5f;

        for (int i = 0; i <= 10; i++)
        {
            float checkX = x - halfWidth + (i * (halfWidth * 2f / 10f));

            RaycastHit2D hit = Physics2D.Raycast(
                new Vector2(checkX, 5f),
                Vector2.down,
                10f
            );

            if (hit.collider == null ||
                !hit.collider.CompareTag("Ground"))
            {
                return false;
            }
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
