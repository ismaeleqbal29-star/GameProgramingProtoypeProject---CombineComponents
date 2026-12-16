# Component 6 - Camera Follow
## What is it?
This is a Component Package containing a scene called `ExampleCamera` and two scripts, `PlayerMovement` and `CameraFollow`, the player movement is for testing and the camera follow insures that the camera follows where the player goes.
## How it works?
It takes the position of the player and sets the camera's to be the same, to give the option between following the player in both the x coordinates and the y coordinates, we use a `bool` so that you can choose which you want to follow.
```.cs
    [SerializeField] private Transform player;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;
```
We then do the tracking in `void Update()` which means it tracks the player every frame, and then in void Update, we use two `if` statements one for x and one for x and they check if the tracking x or y why has been chosen and if so, follow the coordinates:
```.cs
private void Update()
    {
        Vector3 position = transform.position;
        if (followX)
        {
            position.x = player.position.x;
        }
        if (followY)
        {
            position.y = player.position.y;
        }
        transform.position = position;
    }
```
## How to use?
In the scene, create a player and attach the a movement script to him, then attach the camera follow to the main camera, and in empty field that says, drag the player there, by doing that it takes the Transform position of the player, finally just check either y or x or both, to track the player in that axis.
## How to Expand?
When I coded this, I followed the video he made, and in that video, he aligned the camera to show more in front of the player whereas I have it where the player is in the middle, so that is something that could be added, I just wanted to do a simple thing. Also in the same video, he makes it so that when the player changes direction, the camera adjusts so that, we can always see in front of the player, again this was an extra component so I didn't do much with it, but these are things that can be added.