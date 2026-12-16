using UnityEngine;
using System.Collections.Generic;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;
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

}
