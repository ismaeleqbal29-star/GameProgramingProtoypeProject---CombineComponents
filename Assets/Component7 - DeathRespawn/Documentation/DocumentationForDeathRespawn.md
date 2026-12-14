# Component 7 - DeathRespawn
## What is it?
This is a component package that contains a scene called `ExampleDeathRespawn` and a script called `PlayerRespawn` as well as a test script which is just player movement. In the scene, there is a floor with a hole in and a player floating just above the floor, there is also an invisable game object which acts as the death plane. This script creates a death plane that when the player comes in contact with it, they have to respawn and it also creates the respawn place.
## How it works?
The script itself is very simple, it uses a `Vector3` which we call `respawnPoint` for the respawn area, the vector3 is for all of coordinate values, because we are in a 2D game, realistically we only need a vector two as we don't have a z axis but the tutorial used vector3 so I did the same. Then we create a method called `RespawnNow()` and in this we change the current position of the player to the position of the `respawnPoint` as shown:
```.cs
 public void RespawnNow()
    {
        transform.position = respawnPoint;
    }
```

Finally we just need a way to activate the method and we do this using a `OnCollisionEnter2D` method where we check if the player makes contact with an object with the tag `Death`, then it activates the method, teleporting the player to the respawn point:
```.cs
private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Death")
        {
            RespawnNow();
        }
    }
```
## How to use?
Make sure that the movement script works with the player and add an empty gameobject with a box collider to the scene and position it where you want the death plane to be and make sure it has the tag of death. Then attach the player respawn script to the player and type in the coordinates of where you want the player to respawn. After doing all of that, it should work, if you fall into the hole and touch the collider, you will be teleported to the respawn area.

[Note]
You don't need the player to move in order to test this script but it might be easier and helpful.
## How to Expand?
In the video, the guy goes further and creates working checkpoints and makes sure that the player respawns at the correct place depending on whether he hit a checkpoint or not, I didn't want to do that so I just left it as is but it is something that could be added. Also if your character has a health system, making it when they lose all of their health, they also respawn, not just when they fall out of the world.