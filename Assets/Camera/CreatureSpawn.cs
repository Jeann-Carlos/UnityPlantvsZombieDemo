using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using monsterList;

/// <summary>
/// Spawns a random monster in a random lane at the left edge of the camera every
/// <see cref="waitTime"/> seconds.
/// </summary>
/// <remarks>
/// The monsters in the scene named in <see cref="MonsterList"/> are templates. They are hidden
/// at start, so they do not keep moving off screen, and each spawn is an active copy of one.
/// </remarks>
public class CreatureSpawn : MonoBehaviour
{
    const int Lanes = 6;

    public int waitTime = 3;
    public float spawnOnX;
    public float spawnOnY;

    readonly List<GameObject> templates = new List<GameObject>();

    void Start()
    {
        Bounds bounds = GetComponent<Collider2D>().bounds;
        spawnOnX = bounds.center.x + .7f - bounds.extents.x;
        spawnOnY = bounds.center.y + 2 - bounds.extents.y;

        foreach (string monsterName in MonsterList.monsterList)
        {
            GameObject template = GameObject.Find(monsterName);
            if (template == null)
            {
                Debug.LogWarning("CreatureSpawn: there is no active monster named " + monsterName + " in the scene.", this);
                continue;
            }
            template.SetActive(false);
            templates.Add(template);
        }

        if (templates.Count > 0)
            StartCoroutine(SpawnRandomMonsters());
    }

    IEnumerator SpawnRandomMonsters()
    {
        var wait = new WaitForSeconds(waitTime);
        while (true)
        {
            GameObject template = templates[Random.Range(0, templates.Count)];
            int lane = Random.Range(0, Lanes);
            GameObject monster = Instantiate(template, new Vector3(spawnOnX, spawnOnY + lane, 0), Quaternion.identity);
            monster.SetActive(true);
            yield return wait;
        }
    }
}
