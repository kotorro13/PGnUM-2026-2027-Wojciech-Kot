using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Apple : MonoBehaviour
{
    [SerializeField] private bool isBad = false;

    private bool caught;

    public void Catch()
    {
        if (caught)
        {
            return;
        }

        caught = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CatchApple(isBad);
        }

        Destroy(gameObject);
    }

    private void Update()
    {
        if (Camera.main == null)
        {
            return;
        }

        Vector3 viewportPosition =
            Camera.main.WorldToViewportPoint(transform.position);

        if (viewportPosition.y < -0.1f)
        {
            Destroy(gameObject);
        }
    }
}
