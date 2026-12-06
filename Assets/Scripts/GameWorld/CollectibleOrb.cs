
using UnityEngine;

public class CollectibleOrb : MonoBehaviour
{
    public GameObject collectEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlayOrbCollect();

            GameManager gm = FindFirstObjectByType<GameManager>();

            if (gm != null)
            {
                gm.AddScore(10);
                gm.AddZenEnergy(50);
            }

            if (collectEffect != null)
            {
                Instantiate(
                    collectEffect,
                    transform.position,
                    Quaternion.identity
                );
            }

            Destroy(gameObject);
        }
    }
}
