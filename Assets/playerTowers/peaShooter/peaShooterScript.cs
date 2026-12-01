using System.Collections;
using UnityEngine;

/// <summary>
/// Fires a copy of <see cref="peaShooterProjectile"/> to the left every
/// <see cref="shootWaitTime"/> seconds.
/// </summary>
/// <remarks>
/// If the projectile is an object in the scene rather than a prefab, it is hidden at start and
/// used only as a template.
/// </remarks>
public class peaShooterScript : MonoBehaviour
{
    public GameObject peaShooterProjectile;
    [SerializeField] float shootWaitTime = 3;

    void Start()
    {
        if (peaShooterProjectile == null)
        {
            Debug.LogWarning("peaShooterScript: no projectile is assigned.", this);
            return;
        }
        if (peaShooterProjectile.scene.IsValid())
            peaShooterProjectile.SetActive(false);
        StartCoroutine(Shoot());
    }

    IEnumerator Shoot()
    {
        var wait = new WaitForSeconds(shootWaitTime);
        while (true)
        {
            Vector3 position = new Vector3(transform.position.x - .5f, transform.position.y + .1f, 0);
            GameObject projectile = Instantiate(peaShooterProjectile, position, Quaternion.identity);
            projectile.SetActive(true);
            yield return wait;
        }
    }
}
