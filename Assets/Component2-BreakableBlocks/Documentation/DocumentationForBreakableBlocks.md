# Component 2 - BreakableBlocks
## What is it?
This is a component package that contains a script called `BreakableBlocks`, what this script does is that everytime an object hits a block with this script on it at a certain time of day, the block will break. If hit during the day, the block will remain normal, if hit at night, it will break.

[Note]
The time of day is determined by the timer script I made in a previous component, in this pakage there is an example script that contains a timer in it so that we can test the blocks.

## How it works?
This script uses a `Unity Event` called hit which then activates through a `OnCollisionEnter2D` which is a method that checks if an object enters a collision box, which the blocks in the scene have. Inside of the `OnCollisionEnter2D` method, it invokes the Uniy Event breaking the block as shown:
```.cs
 private void OnCollisionEnter2D(Collision2D other)
    {
        if (!isDay)
        {
            hit?.Invoke();
        }
        
    }
```
That is what causes the blocks to break.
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
[Note]
The `!isDay` means that it is not day as the ! changes its truth value from true to false or vice versa.

There is a then a test script called `Test Blocks` this script contains a simple timer to simulate day and night, it uses Unity Events to differentiate between night and day, like my other component. It also activates two balls one after the other, to show that during the day, if the ball hits it, the block won't break but it will at night.

It uses a `Coroutine` to simulate the timer as shown: 
```.cs
    [SerializeField] private GameObject ball1;
    [SerializeField] private GameObject ball2;
    [SerializeField] private UnityEvent onNight;
    [SerializeField] private UnityEvent onDay;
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

## How to use?
Create the blocks you wish to break on impact and attach the script to them, also make sure they have a `Collider2D` on them, I have my blocks as prefabs so I can add as many as I want but it's not necessary. Then add your player, it needs a `Rigidbody2D` and a `Collider2D`, I have two players in my scene but agin its not necessary for it to work.

Then create an empty game object and attach either your timer script or in my case, the test script. You can call this object whatever you want, I called mine `TestBlocks`. When you attach your script to object, two Unity Events should appear called `OnNight()` and `OnDay()`, in my case, two other slots appear for the two balls, if you just use a timer script they want appear but if you are using my test script, just drag the balls into the slots.

Inside both of the Unity Events, drag in the block objects and set the function to `BreakableBlocks.SetDay`, and that's it, when you then press play, after a few seconds, a ball will appear and land on the first block, nothing will happen to that block because it is during the day but then after a few seconds the second ball will drop because according to the timer it is night, the block it hits will break.

## How to Expand?
At the moment, the blocks will break if anything with a collider hits them whether it be the player or an enemy, so a way to expand on it would be to make it so that only if for example the player hits them do they break. Another thing could be to add a particle system so that when the break, you could have some breaking particle effect.

Anothing could be to make only break if hit from a specific side, I needed them to be broken no matter what side you hit them from but you could code it to specify which side it needs to be from to be broken.

[Note]
See InDepthDoc for more info on the code itself.