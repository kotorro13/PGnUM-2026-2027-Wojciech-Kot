using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

[RequireComponent(typeof(Rigidbody))]
public class ClickToMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float groundY = 0f;

    private Rigidbody rb;
    private Camera mainCamera;
    private Vector3 target;
    private bool hasTarget;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
        target = rb.position;
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        // Dotyk: ustaw cel w miejscu rozpoczęcia dotknięcia.
        foreach (Touch touch in Touch.activeTouches)
        {
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                SetTarget(touch.screenPosition);
                return;
            }
        }

        // Mysz: ustaw cel po kliknięciu lewym przyciskiem.
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            SetTarget(Mouse.current.position.ReadValue());
        }
    }

    private void SetTarget(Vector2 screenPosition)
    {
        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        Plane groundPlane = new Plane(
            Vector3.up,
            new Vector3(0f, groundY, 0f)
        );

        if (groundPlane.Raycast(ray, out float distance))
        {
            target = ray.GetPoint(distance);
            hasTarget = true;
        }
    }

    private void FixedUpdate()
    {
        if (!hasTarget)
            return;

        Vector3 currentPosition = rb.position;
        Vector3 destination = new Vector3(
            target.x,
            currentPosition.y,
            target.z
        );

        if (Vector3.Distance(currentPosition, destination) <= 0.05f)
        {
            hasTarget = false;
            return;
        }

        Vector3 nextPosition = Vector3.MoveTowards(
            currentPosition,
            destination,
            speed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);
    }
}
