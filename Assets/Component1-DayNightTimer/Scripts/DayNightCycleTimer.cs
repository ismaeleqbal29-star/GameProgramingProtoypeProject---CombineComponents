using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
public class DayNightCycleTimer : MonoBehaviour
{
     public float timerStart;
   public float timerBetween;

   [SerializeField] private UnityEvent onNight;
   [SerializeField] private UnityEvent onDay;
   bool day = true;
    void Start()
    {
        InvokeRepeating(nameof(DayNightTimer), timerStart, timerBetween);
    }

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

    
    
}
