
using UnityEngine;

public class GroundSectionMovement : MonoBehaviour
{
    public float speed = 5f;
    public GroundGenerator generator;

    private float leftEdgeOffset;

    void Start()
    {
        leftEdgeOffset = GetComponent<SpriteRenderer>().bounds.extents.x;
    }

    void Update()
    {
        transform.position +=
            Vector3.left * speed * Time.deltaTime;

        if (transform.position.x + leftEdgeOffset < -6f &&
            generator != null)
        {
            generator.RecycleGround(gameObject);
        }
    }
}
