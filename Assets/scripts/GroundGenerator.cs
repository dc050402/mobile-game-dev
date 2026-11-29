
using UnityEngine;

public class GroundGenerator : MonoBehaviour
{
    public GameObject groundPrefab;
    public float scrollSpeed = 5f;

    public float groundWidth = 3f;
    public float gapWidth = 0.8f;

    public float smallGap = 0.6f;
    public float mediumGap = 0.8f;
    public float largeGap = 1.0f;

    private float nextSpawnX = 0f;
    private int groundSinceGap = 0;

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
            bool makeGap = groundSinceGap >= 2 &&
                           Random.Range(0, 4) == 0;

            SpawnGround(makeGap);
        }
    }

    void SpawnGround(bool makeGap)
    {
        if (makeGap)
        {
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

            ground.transform.localScale =
                new Vector3(groundWidth, 1f, 1f);

            ground.AddComponent<GroundSectionMovement>().speed = scrollSpeed;

            nextSpawnX += groundWidth;
            groundSinceGap++;
        }
    }
}
