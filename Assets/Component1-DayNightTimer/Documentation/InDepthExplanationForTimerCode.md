# In Depth Explanation
This doc contains a slightly more in depth explanation to the code, showcasing my process on how I coded this component.
## Example Scene
Open the scene `ExampleForTimer` in the `Scenes` folder which is inside of the `Component1-DayNightTimer` folder . This shows an object with a script on it that calls a funtion every x amount of time.
## Scripts
### DayNightCycleTimer
This script is found inside of the `scripts` folder which is inside the `Component1-DayNightTimer` folder. It is a very simple script that uses the function `InvokeRepeating` to repeat a function at a set interval until turned off.
When used inside of the script, it is used in `void Start` and after writing `InvokeRepeating`, you then write the name of the function you wish to call and then the time you wait before first calling it and then the interval between repeating the function as shown below:

```.cs
 void Start()
    {
        InvokeRepeating(nameof(DayNightTimer), timerStart, timerBetween);
    }
```
I wanted to be able to change the variables of time within Unity so instead of writing values, I instead created two public floats which I then put instead of values so I could adjust them in Unity:

```.cs
  public float timerStart;
  public float timerBetween;
```
After that, I then write the method for `DayNightTimer` and when I first wrote it I wanted to make sure it worked so I added a `Debug.Log("Hi")` so it would show up in the console:

```.cs
void DayNightTimer()
    {
       Debug.Log("Hi")
    }
```
This helped me figure out if it worked which it did, but then I realised that I need this component either call two functions or to trigger a true and false function because I needed it to activate day and then night and then keep repeating, so I asked Paul and he suggested that I use an `if` statement to check that if it is day then make the function false and if the function is false then make it true, and we did this by first making a `bool` the said:

```.cs
bool day = true;
```
and then within the method of `DayNightTimer`, we put an `if` statement that would alternate between day and night and we added debugs to check it was all working:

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
As far as I know, this component seems to be done for now unless I have some problems with it later down the line.

## Updated Code
The Timer has been updated so when day and night is triggered, it activates a `Unity Event` which will allow it to be used with other components later down the line. So now the `DayNightTimer` method looks like this:

```.cs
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
The only other thing left to do is put the script onto an object in Unity and then adjust the timer values inside the inspector.