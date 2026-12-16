# In Depth Explanation
This doc contains a slightly more in depth explanation to the code, showcasing my process on how I coded this component.
## Example Scene
Open the scene `ExampleForSpriteAttributeSwapper` inside of the scenes folder which is inside the `Component3 - SpriteAttributeSwapper` folder. In this scene there is a floor and above it is a character and a sun in the sky.

## Scripts
### SpriteAttributeSwapper
This script uses Unity Events, much like a lot of the other components in this module, they are just really useful for communicating between components without having them directly connected to each other.

First we need to have fields to reference the sprites that we want to switch between which we do using `SerializeFields` as well as having a reference to the `SpriteRenderer` as shown:
```.cs
    [SerializeField] private Sprite spriteA;
    [SerializeField] private Sprite spriteB;

    [SerializeField] private SpriteRenderer spriteRenderer;
```
This gives us fields in the inspector to add our sprites to and the Sprite Renderer of the player.

We then create two methods, one called `ChangeToHuman()` and one called `ChangeToWolf()`, inside of these methods we make it so that when that method is called, the sprite renderer changes the sprite as shown:

```.cs
public void ChangeToHuman()
    {
        Debug.Log("human");
        spriteRenderer.sprite = spriteA;
    }

    public void ChangeToWolf()
    {
        Debug.Log("wolf");
        spriteRenderer.sprite = spriteB;
    }
```
[Note]
The Debug Logs are to make sure that correct method is called at the correct time.

The next thing that needs to be done is to make sure that when the player changes between a human and wolf, we can change the speed and jump height of the player. We do this using Unity Events, we create two Unity Events at the top of the script that can pass floats:

```.cs
    [SerializeField] private UnityEvent<float> ChangeSpeed;
    [SerializeField] private UnityEvent<float> ChangeJump;
```
We then add it to the earlier methods and add a value that gets told to the movement component through Unity Events changing the attributes of the player's movement:

```.cs
public void ChangeToHuman()
    {
        ChangeSpeed.Invoke(5);
        ChangeJump.Invoke(5);
        Debug.Log("human");
        spriteRenderer.sprite = spriteA;
    }

    public void ChangeToWolf()
    {
        ChangeSpeed.Invoke(10);
        ChangeJump.Invoke(10);
        Debug.Log("wolf");
        spriteRenderer.sprite = spriteB;
    }
```
## Test Scripts
### Player Movement
This script is a copy paste of a different component which made it really easy for this test.

### Timer
This is also a copy of a previous component, which help when testing the linking of the components.

This script is then attached to the player and then inside of the Unity Events, you need to reference the Player Movement script so that the attributes can be changed, then to change the sprites, you need to go to the timer script in the timer object and make sure that in the Unity Events of that object, the Sprite Swapper is referenced.