using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    [Header("Punkty za złapanie: zielona = 1, czerwona = -1")]
    public int points = 1;

    [Header("Prędkość")]
    public float speed = 12f;

    [Header("Granice losowego pojawienia się na osiach X i Z")]
    public Vector3 spawnMin = new Vector3(-4f, 0f, -4f);
    public Vector3 spawnMax = new Vector3(4f, 0f, 4f);

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // Zablokuj ruch piłki w górę i w dół.
        rb.constraints |= RigidbodyConstraints.FreezePositionY;
    }

    private void Start()
    {
        Launch();
    }

    private void FixedUpdate()
    {
        if (rb.isKinematic)
            return;

        // Usuń ewentualną składową ruchu na osi Y i utrzymuj stałą prędkość.
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        if (velocity.sqrMagnitude > 0.01f)
            rb.linearVelocity = velocity.normalized * speed;
        else
            Launch();
    }

    private void Launch()
    {
        // Losowy kierunek w płaszczyźnie X–Z.
        Vector2 direction2D = Random.insideUnitCircle;

        if (direction2D.sqrMagnitude < 0.01f)
            direction2D = Vector2.right;

        Vector3 direction = new Vector3(direction2D.x, 0f, direction2D.y);
        rb.linearVelocity = direction.normalized * speed;
    }

    public void Respawn()
    {
        // Losuj pozycję tylko po X i Z; wysokość Y pozostaje bez zmian.
        transform.position = new Vector3(
            Random.Range(spawnMin.x, spawnMax.x),
            transform.position.y,
            Random.Range(spawnMin.z, spawnMax.z)
        );

        Launch();
    }

    public void StopBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
    }
}
