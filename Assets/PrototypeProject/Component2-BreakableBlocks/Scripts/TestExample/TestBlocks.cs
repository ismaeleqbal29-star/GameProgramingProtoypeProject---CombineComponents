using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class TestBlocks : MonoBehaviour
{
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
}
