
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject lowObstaclePrefab;

    public float minSpawnTime = 2f;
    public float maxSpawnTime = 4f;

    public float baseSpeed = 5f;
    public float maxSpeed = 7f;

    public float groundCheckDistance = 2f;
    public float safeGroundWidth = 4f;

    private float timer;
    private float nextSpawnTime;

    void Start()
    {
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
        float halfWidth = safeGroundWidth / 2f;

        for (int i = 0; i <= 8; i++)
        {
            float x = Mathf.Lerp(
                transform.position.x - halfWidth,
                transform.position.x + halfWidth,
                i / 8f
            );

            Vector2 checkPosition = new Vector2(x, 5f);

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

            if (hit.collider != null)
            {
                Debug.Log("Hit: " + hit.collider.name);
            }
            else
            {
                Debug.Log("Nothing hit at X: " + x);
            }

            Debug.Log(hit.collider != null
            ? "Ground check hit: " + hit.collider.name
            : "Ground check found nothing");

            if (hit.collider == null)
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
            obstacle = Instantiate(
                obstaclePrefab, transform.position, Quaternion.identity
            );
        }
        else
        {
            Vector2 lowPosition = new Vector2(
                transform.position.x,
                transform.position.y + 0.8f
            );

            obstacle = Instantiate(
                lowObstaclePrefab, lowPosition, Quaternion.identity
            );
        }

        ObstacleMovement movement = obstacle.GetComponent<ObstacleMovement>();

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
