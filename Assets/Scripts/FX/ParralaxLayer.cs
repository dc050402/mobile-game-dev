
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public float scrollSpeed = 1f;

    void Update()
    {
        transform.position += Vector3.left *
            scrollSpeed * Time.deltaTime;
    }
}
