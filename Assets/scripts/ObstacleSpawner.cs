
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
    public float safeGroundWidth = 3f;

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

        Vector2 leftCheck = new Vector2(
            transform.position.x - halfWidth,
            transform.position.y - 1f
        );

        Vector2 middleCheck = new Vector2(
            transform.position.x,
            transform.position.y - 1f
        );

        Vector2 rightCheck = new Vector2(
            transform.position.x + halfWidth,
            transform.position.y - 1f
        );

        RaycastHit2D leftHit = Physics2D.Raycast(
            leftCheck, Vector2.down, groundCheckDistance
        );

        RaycastHit2D middleHit = Physics2D.Raycast(
            middleCheck, Vector2.down, groundCheckDistance
        );

        RaycastHit2D rightHit = Physics2D.Raycast(
            rightCheck, Vector2.down, groundCheckDistance
        );

        return leftHit.collider != null &&
            middleHit.collider != null &&
            rightHit.collider != null &&
            leftHit.collider.CompareTag("Ground") &&
            middleHit.collider.CompareTag("Ground") &&
            rightHit.collider.CompareTag("Ground");
    }


    void SpawnObstacle()
    {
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
                transform.position.y + 1.2f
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
