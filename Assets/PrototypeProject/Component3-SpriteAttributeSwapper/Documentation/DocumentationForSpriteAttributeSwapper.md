# Component 3 - SpriteAttributeSwapper
## What is it?
This is a Component package that contains a script called `SpriteAttributeSwapper`, what this does is it will swap between two sprites based on a timer and change the attibutes of player's movement. It also has two test scripts to demonstrate the player movement changes and a timer script so that swapper activates when the timer tells it to.
## How it works?
This script uses Unity Events to change the attributes of the player and uses the sprite renderer to change the sprites. There are five SerializeFields created at the top of the script, two of them reference the sprites that are being swapped between, two of them are Unity Events, one changes the speed of the player and the other changes the jump height, finally the last field references the Sprite Renderer:
```.cs
    [SerializeField] private UnityEvent<float> ChangeSpeed;
    [SerializeField] private UnityEvent<float> ChangeJump;
    [SerializeField] private Sprite spriteA;
    [SerializeField] private Sprite spriteB;

    [SerializeField] private SpriteRenderer spriteRenderer;
```
Below that are two methods, `ChangeToHuman()` and `ChangeToWolf()`, these invoke the Unity Events and changes the sprite:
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
## How to use?
First attach the `SpriteAttributeSwapper` script to the player and in the Unity events, link the player movement script, making sure that the function `PlayerMovement.SetSpeed` is being called in the `Change Speed` event and the `PlayerMovement.SetJump` is being called in the `Change Jump` event. Then make sure in the same game object that the sprites have been added to the correct fields and the sprite renderer has been referenced. Then in the Timer game object, reference the `SpriteAttributeSwapper` script in the Unity events `OnNight()` and `OnDay()`, making sure the functions `SpriteAttributeSwapper.ChangeToWolf` is in the `OnNight()` event and the `SpriteAttributeSwapper.ChangeToHuman` is in the `OnDay()` event.
## How to Expand?
Maybe add more attributes that can be changed for example how the camera follows the player, could add more sprites which in turn adds more attributes.

[Note]
See InDepthDoc for more info on the code itself.