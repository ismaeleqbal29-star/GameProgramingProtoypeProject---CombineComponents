using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
public class SpriteAttributeSwapper : MonoBehaviour
{
    [SerializeField] private UnityEvent<float> ChangeSpeed;
    [SerializeField] private UnityEvent<float> ChangeJump;
    [SerializeField] private Sprite spriteA;
    [SerializeField] private Sprite spriteB;

    [SerializeField] private SpriteRenderer spriteRenderer;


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
    
}

