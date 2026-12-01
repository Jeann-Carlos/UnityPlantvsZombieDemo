using UnityEngine;

/// <summary>
/// Walks right at a constant speed. When a projectile hits it, both the monster and the
/// projectile are destroyed.
/// </summary>
public class angryBaseMonsterScript : MonoBehaviour
{
    [SerializeField] float speed = .2f;

    void Start()
    {
        GetComponent<Rigidbody2D>().velocity = Vector2.right * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Projectile"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
