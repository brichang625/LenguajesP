using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CoinPickup : MonoBehaviour
{
    [SerializeField] private AudioClip collectSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.TryGetComponent(out PlayerVitals player))
            return;

        collected = true;
        player.CollectCoin();
        if (collectSound)
        {
            Vector3 position = transform.position;
            Camera camera = Camera.main;
            if (camera)
                position.z = camera.transform.position.z;

            AudioSource.PlayClipAtPoint(collectSound, position, 0.7f);
        }

        Destroy(gameObject);
    }
}
