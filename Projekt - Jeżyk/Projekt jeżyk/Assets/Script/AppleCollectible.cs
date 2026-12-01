using UnityEngine;

public class AppleCollectible : MonoBehaviour
{
    public BoardSpawner boardSpawner;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;

        if (boardSpawner != null)
            boardSpawner.RegisterAppleCollected();

        Destroy(gameObject);
    }
}