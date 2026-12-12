using System;
using Enemies;
using TMPro;

using UnityEngine;



namespace UI
{
    public class WaveCounter : MonoBehaviour
    {
        private TMP_Text _text;
        
        
        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }


        private void FixedUpdate()
        {
            _text.text = $"Wave: {WaveSpawner.instance.currentWave}";
        }
    }
}
