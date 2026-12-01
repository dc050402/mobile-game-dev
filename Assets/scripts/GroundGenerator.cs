
using UnityEngine;
using System.Collections.Generic;

public class GroundGenerator : MonoBehaviour
{
    public GameObject groundPrefab;
    public float scrollSpeed = 5f;

    public float groundWidth = 1f;
    public float groundHeight = -2.5f;
    public float groundOverlap = 0.02f;

    public float smallGap = 0.3f;
    public float mediumGap = 0.5f;
    public float largeGap = 0.7f;

    public bool gapRecentlySpawned = false;

    private List<GameObject> groundPool = new List<GameObject>();
    private int groundSinceGap = 0;

    void Start()
    {
        for (int i = 0; i < 12; i++)
        {
            GameObject ground = Instantiate(
                groundPrefab,
                new Vector3(
                    i * groundWidth + groundWidth / 2f,
                    groundHeight,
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
            if (section != ground &&
                section.transform.position.x > rightmostX)
            {
                rightmostX = section.transform.position.x;
            }
        }

        // Make gaps less frequent and keep more ground
        // between consecutive gaps.
        bool makeGap = groundSinceGap >= 5 &&
                       Random.Range(0, 8) == 0;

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

        newPosition.x =
            rightmostX + groundWidth + gapWidth - groundOverlap;

        newPosition.y = groundHeight;

        ground.transform.position = newPosition;
    }
}
