using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    float lifetime;
    // Use this for initialization
    void Start()
    {
        lifetime = GetComponentInChildren<ParticleSystem>().main.startLifetimeMultiplier;
    }

    // Update is called once per frame
    void Update()
    {
        lifetime -= Time.deltaTime;
        if (lifetime <= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
