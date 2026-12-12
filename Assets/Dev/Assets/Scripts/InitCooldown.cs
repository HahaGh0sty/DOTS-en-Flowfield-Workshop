using System;
using System.Collections;
using UnityEngine;



namespace Dev.__Assets.Scripts
{
    public class InitCooldown : MonoBehaviour
    {
        [SerializeField] private int _waitFrames = 5;


        private void Awake()
        {
            foreach (Transform child in transform) {
                child.gameObject.SetActive(false);
            }
        }


        private IEnumerator Start()
        {
            foreach (Transform child in transform) {
                for (int i = _waitFrames; i --> 0;)
                    yield return null;
                
                child.gameObject.SetActive(true);
            }
        }
    }
}
