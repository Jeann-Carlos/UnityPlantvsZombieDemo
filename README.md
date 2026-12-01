# Unity Lane Defense Prototype

A small 2D lane-defense prototype in Unity, inspired by Plants vs. Zombies. Monsters spawn in six lanes on the left of the screen and walk to the right, and a pea shooter on the right fires projectiles at them. I built it in January 2022 as a starting point for trying out performance techniques in Unity, such as object pooling and the Data-Oriented Technology Stack (DOTS).

![The prototype running in the Unity editor](https://user-images.githubusercontent.com/56929989/151655006-6bf82926-154f-4674-b874-19e312aa26c8.png)

## Features

- **Monster spawner**: every few seconds, a random monster type appears in a random lane at the left edge of the camera.
- **Two monster types**: a base monster and a faster angry monster, each with a constant speed that can be changed in the Inspector.
- **Pea shooter tower** that fires a projectile to the left every few seconds.
- **Hits**: when a projectile touches a monster, both are destroyed.
- **Cleanup**: anything that leaves the camera's bounds is destroyed, so off-screen projectiles and monsters do not pile up.

## Tech stack

- Unity 2020.3 LTS (2020.3.25f1) with the 2D packages
- C# scripts on MonoBehaviour components
- Unity 2D physics (Rigidbody2D, trigger colliders)

## Getting started

1. Install Unity Hub and Unity **2020.3.25f1**, or a later 2020.3 LTS release.
2. Clone the repository:

   ```sh
   git clone https://github.com/Jeann-Carlos/UnityPlantvsZombieDemo.git
   ```

3. In Unity Hub, choose **Open**, select the cloned folder, and let Unity import the assets.
4. Open `Assets/Camera/SampleScene.unity` and press **Play**.

Unity regenerates the `Library` folder and any project settings that are not in the repository on the first import.

## Configuration

| Component | Field | Default | Meaning |
| --- | --- | --- | --- |
| `CreatureSpawn` (on the camera) | `waitTime` | 1 in the scene | Seconds between spawns. |
| `peaShooterScript` | `shootWaitTime` | 3 | Seconds between shots. |
| `peaShooterScript` | `peaShooterProjectile` | scene template | Projectile to copy for each shot. |
| `baseMonsterScript` | `speed` | 0.1 | Walking speed. |
| `angryBaseMonsterScript` | `speed` | 0.2 | Walking speed. |
| `peaShooterProjectileScript` | `speed` | 10 | Projectile speed. |

Projectiles must have the `Projectile` tag, which is defined in `ProjectSettings/TagManager.asset`.

## How it works

1. The scene holds one copy of each monster and of the projectile, placed just above the visible area. At start, the spawner and the pea shooter hide these copies and use them only as templates.
2. `CreatureSpawn` picks a template named in `MonsterList` and a lane, and creates an active copy at the left edge of the camera.
3. Each monster sets its Rigidbody2D velocity to the right. Each projectile sets its velocity to the left.
4. A monster's trigger collider destroys the monster and the projectile when a `Projectile` enters it.
5. The camera has a trigger collider the size of the screen. `cameraBoundsScrips` destroys anything that leaves it.

| Script | Role |
| --- | --- |
| `Assets/Camera/CreatureSpawn.cs` | Spawns monsters on a timer. |
| `Assets/Camera/cameraBoundsScrips.cs` | Destroys objects that leave the screen. |
| `Assets/Monsters/MonsterList.cs` | Names of the monster templates. |
| `Assets/Monsters/*/*Script.cs` | Monster movement and hits. |
| `Assets/playerTowers/peaShooter/*.cs` | Tower firing and projectile movement. |

## Tests

There are no automated tests. To check the game, play the scene and confirm that monsters spawn in different lanes, projectiles destroy the monsters they hit, and objects that leave the screen are removed from the Hierarchy.

## Planned work

These were the goals for the prototype and are not implemented yet:

- **Object pooling**: reuse monsters and projectiles instead of creating and destroying them, to reduce garbage collection.
- **DOTS**: move movement and collisions to Entities, the Job System and the Burst compiler.

## Project structure

```
Assets/Camera/          scene, spawner and camera bounds
Assets/Monsters/        monster prefabs and scripts
Assets/playerTowers/    pea shooter sprites and scripts
Assets/Sprites/         character sprite
Packages/               Unity package manifest
ProjectSettings/        Unity version and tags
```

## License and credits

- The code is released under the MIT license. See [`LICENSE`](LICENSE).
- The images are not covered by that license. The pea shooter in `Assets/playerTowers/peaShooter/peaShooter.png` is Plants vs. Zombies 2 artwork owned by PopCap Games and Electronic Arts, and the sources of the projectile image and the character sprite sheet were not recorded.
