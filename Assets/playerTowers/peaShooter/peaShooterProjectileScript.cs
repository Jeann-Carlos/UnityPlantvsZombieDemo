using UnityEngine;

/// <summary>
/// Flies left at a constant speed. The camera bounds destroy it when it leaves the screen.
/// </summary>
public class peaShooterProjectileScript : MonoBehaviour
{
    [SerializeField] float speed = 10;

    void Start()
    {
        GetComponent<Rigidbody2D>().velocity = Vector2.left * speed;
    }
}
