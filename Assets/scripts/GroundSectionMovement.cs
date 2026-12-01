
using UnityEngine;

public class GroundSectionMovement : MonoBehaviour
{
    public float speed = 5f;

    public GroundGenerator generator;

    void Update()
    {
        transform.position +=
            Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -6f && generator != null)
        {
            generator.RecycleGround(gameObject);
        }
    }
}
