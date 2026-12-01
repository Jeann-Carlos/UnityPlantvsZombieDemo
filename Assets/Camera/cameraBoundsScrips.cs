using UnityEngine;

/// <summary>
/// Destroys anything that leaves the camera's trigger collider, such as projectiles and
/// monsters that walked off screen.
/// </summary>
public class cameraBoundsScrips : MonoBehaviour
{
    void OnTriggerExit2D(Collider2D other)
    {
        Destroy(other.gameObject);
    }
}
