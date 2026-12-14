# In Depth Explanation
This doc contains a slightly more in depth explanation to the code, showcasing my process on how I coded this component.
## Example Scene
Open the scene `ExampleForBreakableBlocks` inside of the `Scenes` folder inside of the `Component2-BreakableBlocks` folder, this shows two blocks inside of the scene and two balls that have been turned off for now.

## Scripts
### BreakableBlocks
This Script takes advantage of `Unity Events` to make this quite simple which is nice, to make the blocks break, it can be found inside of the `BlocksComponent` folder which is inside the `Scripts` folder inside of the `Component2-BreakableBlocks` folder.
I created an `Event` called `hit`, as shown:

```.cs
[SerializeField]
    private UnityEvent hit;
```

Then I simply used a `OnCollisionEnter2D` method so that when an object enters the collider of the block it will trigger the Event which looks like this:

```.cs
 private void OnCollisionEnter2D(Collision2D other)
    {
         
        hit?.Invoke();
        
    }
```

Then to make sure it only triggered the Event when it is night, we added a `bool` called `isDay` and then below that we added a method called `SetDay` as shown:

```.cs
private bool isDay;

    public void SetDay(bool day)
    {
        isDay = day;
    }
```
This allows us to check whether it is day or not, then we change the block breaking part of the code to have an `if` statement that says, if it is not day then trigger the Event that will break the block:
```.cs
 private void OnCollisionEnter2D(Collision2D other)
    {
        if (!isDay)
        {
            hit?.Invoke();
        }
        
    }
```
The `!isDay` means that it is not day as the ! means not or false.

This Component is now done, next I'll explain the test script we made to make sure it would only trigger at night.

### TestBlocks

This script was used to test the breakable blocks component, it is found inside the `TestExample` folder which is inside the `Scripts` folder inside of the `Component2-BreakableBlocks` folder.
it activates two balls at different intervals that then drop onto the blocks, when the first one drops, it is day so it just lands on top of the block and then when the second one drops, it is night so when it hits the block, the blocks breaks. 

This test script uses Unity Events to turn the balls on and also to simulate the timer components day night cycle.

```.cs
 [SerializeField]
    private GameObject ball1;

    [SerializeField]
    private GameObject ball2;

    [SerializeField]
   private UnityEvent onNight;
   [SerializeField]
   private UnityEvent onDay;
```

It also uses a `Coroutine` to wait a few seconds before changing between times of day and dropping the balls, it will wait a few seconds, then change the time of day to day as by default it starts at night and subsequently after drop the ball, then wait few more seconds and then change back to night and drop the other ball:

```.cs
 IEnumerator Start()
    {
        yield return new WaitForSeconds (1f);
        onDay?.Invoke();
        ball1.SetActive (true);
        yield return new WaitForSeconds (1f);
        onNight?.Invoke();
        ball2.SetActive (true);

    }
```
This test script was then attached to an empty game object in the hierachy. Then in the Unity Events, there is an onNight and onDay Event, in which you must link the `blocks` which are in the hierachy and then select the correct function, which in my case is the `BreakableBlocks.SetDay`, then to make sure that the blocks dissapear at the right time, in the events there will be a checkbox, for onNight you leave the box unchecked and for onDay you check it, I believe this means that when the function runs, if the box is unchecked, the block will be deactivated and if it is checked then it will stay active.  