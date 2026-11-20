using UnityEngine;
using UnityEngine.InputSystem;

public class AppleClickInput : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;

    private void Awake()
    {
        if (gameCamera == null)
        {
            gameCamera = GetComponent<Camera>();
        }
    }

    private void Update()
    {
        if (gameCamera == null || !TryGetPress(out Vector2 screenPosition))
        {
            return;
        }

        float depth = -gameCamera.transform.position.z;

        Vector3 worldPosition = gameCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, depth));

        Collider2D[] hits = Physics2D.OverlapPointAll(
            new Vector2(worldPosition.x, worldPosition.y));

        foreach (Collider2D hit in hits)
        {
            Apple apple = hit.GetComponent<Apple>();

            if (apple == null)
            {
                apple = hit.GetComponentInParent<Apple>();
            }

            if (apple != null)
            {
                apple.Catch();
                return;
            }
        }
    }

    private bool TryGetPress(out Vector2 screenPosition)
    {
        screenPosition = default;

        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                screenPosition = touch.position.ReadValue();
                return true;
            }
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            screenPosition = Mouse.current.position.ReadValue();
            return true;
        }

        return false;
    }
}
