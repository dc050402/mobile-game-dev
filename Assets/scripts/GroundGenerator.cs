
using UnityEngine;

public class GroundGenerator : MonoBehaviour
{
    public GameObject groundPrefab;
    public float scrollSpeed = 5f;

    public float groundWidth = 1f;

    public float smallGap = 0.3f;
    public float mediumGap = 0.5f;
    public float largeGap = 0.7f;

    private float nextSpawnX = 0f;
    private int groundSinceGap = 0;

    public bool gapRecentlySpawned = false;

    void Start()
    {
        for (int i = 0; i < 8; i++)
        {
            SpawnGround(false);
        }
    }

    void Update()
    {
        nextSpawnX -= scrollSpeed * Time.deltaTime;

        if (nextSpawnX < 40f)
        {
            bool makeGap = groundSinceGap >= 3 &&
                           Random.Range(0, 6) == 0;

            SpawnGround(makeGap);
        }
    }

    void SpawnGround(bool makeGap)
    {
        if (makeGap)
        {
            gapRecentlySpawned = true;

            float randomGapWidth = Random.Range(0, 3) switch
            {
                0 => smallGap,
                1 => mediumGap,
                _ => largeGap
            };

            nextSpawnX += randomGapWidth;
            groundSinceGap = 0;
        }
        else
        {
            GameObject ground = Instantiate(
                groundPrefab,
                new Vector3(nextSpawnX + groundWidth / 2f, -3f, 0f),
                Quaternion.identity
            );

            ground.transform.localScale = Vector3.one;

            ground.AddComponent<GroundSectionMovement>().speed = scrollSpeed;

            nextSpawnX += groundWidth;
            groundSinceGap++;
        }
    }
}
