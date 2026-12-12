using System;

using UnityEngine;



public class DestroyParticle : MonoBehaviour
{
    private ParticleSystem _particle;
    private AudioSource    _audio;

    private void Awake()
    {
        _particle = GetComponent<ParticleSystem>();
        _audio    = GetComponent<AudioSource>();
    }
    
    
    private void Update()
    {
        if (_particle && _particle.IsAlive() || _audio && _audio.isPlaying)
            return;
        
        Destroy(gameObject);
    }
}
