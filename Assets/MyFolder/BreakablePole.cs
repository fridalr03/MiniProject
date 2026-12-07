using System.Collections;
using UnityEngine;

public class BreakablePole : MonoBehaviour
{
    [Header("Fall Settings")]
    public float extraGravity = 25f; // Increase this number to make poles drop faster

    private Rigidbody rb;
    private Collider poleCollider;
    private bool isKnockedDown = false;
    private bool isFalling = false;
    private bool hasSettled = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        poleCollider = GetComponent<Collider>();

        rb.isKinematic = true;
        rb.useGravity = true;
        poleCollider.isTrigger = true;
    }

    void FixedUpdate()
    {
        // Push the pole downward with extra gravity while it's falling
        if (isFalling)
        {
            rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isKnockedDown && other.transform.root.CompareTag("Horse"))
        {
            isKnockedDown = true;
            isFalling = true;

            poleCollider.isTrigger = false;
            rb.isKinematic = false;
            rb.WakeUp();

            rb.linearDamping = 0.5f;   // (Use rb.drag = 0.5f on Unity 2022 or older)
            rb.angularDamping = 3f;    // (Use rb.angularDrag = 3f on Unity 2022 or older)

            // Instant downward snap + slight forward push
            Vector3 push = (other.transform.root.forward * 3.5f) + (Vector3.down * 3f);
            rb.AddForce(push, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.Impulse);

            StartCoroutine(FreezeAfterDelay(2.0f));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isKnockedDown && !hasSettled && collision.gameObject.CompareTag("Ground"))
        {
            StartCoroutine(FreezeAfterDelay(0.25f));
        }
    }

    private IEnumerator FreezeAfterDelay(float delay)
    {
        hasSettled = true;
        yield return new WaitForSeconds(delay);

        isFalling = false;
        rb.linearVelocity = Vector3.zero;   // (Use rb.velocity on Unity 2022 or older)
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }
}

