
using UnityEngine;
using System.Collections.Generic;

public class GroundGenerator : MonoBehaviour
{
    public GameObject groundPrefab;
    public float scrollSpeed = 5f;

    public float groundWidth = 1f;
    public float groundHeight = -2.5f;
    public float groundOverlap = 0.15f;

    public float smallGap = 0.3f;
    public float mediumGap = 0.5f;
    public float largeGap = 0.7f;

    public bool gapRecentlySpawned = false;

    private List<GameObject> groundPool = new List<GameObject>();
    private int groundSinceGap = 0;

    void Start()
    {
        float leftEdge = Camera.main.ViewportToWorldPoint(
            new Vector3(0f, 0f, 0f)
        ).x;

        float tileY = groundHeight;

        for (int i = 0; i < 12; i++)
        {
            GameObject ground = Instantiate(
                groundPrefab,
                new Vector3(
                    leftEdge + groundWidth / 2f +
                    i * groundWidth,
                    tileY,
                    0f
                ),
                Quaternion.identity
            );

            ground.transform.localScale = Vector3.one;

            GroundSectionMovement movement =
                ground.GetComponent<GroundSectionMovement>();

            if (movement == null)
                movement = ground.AddComponent<GroundSectionMovement>();

            movement.speed = scrollSpeed;
            movement.generator = this;

            groundPool.Add(ground);
        }

        groundSinceGap = 12;
    }




    public void RecycleGround(GameObject ground)
    {
        float rightmostX = float.MinValue;

        foreach (GameObject section in groundPool)
        {
            if (section == ground)
                continue;

            if (section.transform.position.x > rightmostX)
            {
                rightmostX = section.transform.position.x;
            }
        }

        bool makeGap = groundSinceGap >= 4 &&
                    Random.Range(0, 6) == 0;

        float gapWidth = 0f;

        if (makeGap)
        {
            gapWidth = Random.Range(0, 3) switch
            {
                0 => smallGap,
                1 => mediumGap,
                _ => largeGap
            };

            groundSinceGap = 0;
            gapRecentlySpawned = true;
        }
        else
        {
            groundSinceGap++;
            gapRecentlySpawned = false;
        }

        Vector3 newPosition = ground.transform.position;

        newPosition.x = rightmostX + groundWidth + gapWidth - 0.02f;
        newPosition.y = groundHeight;

        ground.transform.position = newPosition;
    }

}
