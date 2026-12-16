# Component 1 - DayNightCycleTimer
## What is it?
This is a component package that contains a script called `DayNightCycleTimer`, what this script does is that every set amount of time, it will call a function, either day or night and alternate between the two infinitly or until a function is called to stop it.

[Note]
The function that is called is only one function called `Day`, what makes it alternate between day and night is that, the script alternatively switches between true and false. Making it seem that it is two functions when in reality it is only one.

## How it works?
In order to call the function at set interval repeatedly, this script makes use of the method `InvokeRepeating` which has three parameters: `methodName`, `time` and `repeatRate`.

methodName allows you to create a method in which you can do whatever you need to, time is the value of how long to wait before starting the function, and repeatRate is how long to wait in between when repeating.

In the case of this script, I created public variables for time and repeatRate so I could change those values inside of Unity as shown:

```.cs
void Start()
    {
        InvokeRepeating(nameof(DayNightTimer), timerStart, timerBetween);
    }
```
Within the `DayNightTimer` method, I used a `boolean` for day, so that when it was day, it would be `bool day = true` and when it was night, it would be false. To allow it to alternate, I used an `if` statement that stated, if day is true then it is day, if day is false then it is night:

```.cs
void DayNightTimer()
    {
        day = !day;
        if (day)
        {
         Debug.Log("day");
        }
        else
        {
            Debug.Log("night");
        }
    }
```
I then added `Debug.Log` to make sure everything was working as it was supposed to.

Finally to make sure that it could be used with other components, I added `Unity Events` so that you could hook other components into it without them being dependable on each other.

```.cs
    [SerializeField] private UnityEvent onNight;
    [SerializeField] private UnityEvent onDay;

void DayNightTimer()
    {
        day = !day;
        if (day)
        {
         Debug.Log("day");
            onDay?.Invoke();
        }
        else
        {
            Debug.Log("night");
            onNight?.Invoke();
        }
    }
```
So in day, it is `onDay?.Invoke()` and in night it is `onNight?.Invoke()`. This means that when either day or night is called, they can call another function if needed.

## How to use
Just apply the script to an empty game object, in my case, I attached it to a game object called `Timer`, you can then attach other scripts or game objects, into the events as needed, in this specific project, it isn't demonstrated but is demonstrated in other projects, the only way to see this script working is in the console, if working properly, every (in my case) 2 seconds, a message will appear in the console, alternating between day and night. The time between functions and the time before starting can be adjusted in the inspector, in the fields `timerStart` and `timerBetween`.

## How to expand
This timer could be expanded to add other functions to it as currently it only has what is essentially an on off switch between day and night, or it could be limited to just one function, depending on your need for it, this was coded to be as simple as possible, making great use of `InvokeRepeating`.

[Note]
See InDepthDoc for more info on the code itself.