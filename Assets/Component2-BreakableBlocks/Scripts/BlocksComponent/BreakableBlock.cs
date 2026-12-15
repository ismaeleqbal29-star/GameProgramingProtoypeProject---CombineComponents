using UnityEngine;
using UnityEngine.Events;
using System;
public class BreakableBlock : MonoBehaviour
{
    [SerializeField]
    private UnityEvent hit;

    private bool isDay;

    public void SetDay(bool day)
    {
        Debug.Log($"set day to {day}");
        isDay = day;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!isDay)
        {
            hit?.Invoke();
        }
        
    }

}
