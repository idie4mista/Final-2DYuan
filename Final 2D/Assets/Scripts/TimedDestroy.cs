using System.Runtime.CompilerServices;
using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float ExplosionLifetime = 5.0f;
    private float time;
    private void OnEnable()
    {
        time = ExplosionLifetime;
    }
    void Update()
    {
        time -= Time.deltaTime;
        if (time <= 0.0f)
        {
            gameObject.SetActive(false);
        }

    }
}

