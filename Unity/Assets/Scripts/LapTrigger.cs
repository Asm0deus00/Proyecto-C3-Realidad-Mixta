using UnityEngine;

// Rename: this is now the FINISH trigger, not a lap trigger.
// Place a BoxCollider (Is Trigger = true) across the finish line.
// The car root must have tag "Player".
public class LapTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Only count if moving forward (not reversing over the line)
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            float dot = Vector3.Dot(rb.velocity.normalized, transform.forward);
            if (dot < 0f) return;
        }

        RaceManager.Instance?.FinishRun();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color  = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
        Gizmos.color = Color.green;
        Gizmos.DrawRay(Vector3.zero, Vector3.forward * 2f);
    }
}