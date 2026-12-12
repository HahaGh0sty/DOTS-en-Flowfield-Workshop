using System;
using JUtils;

using UnityEngine;
using UnityEngine.UI;



namespace UI
{
    public class Bar : MonoBehaviour
    {
        [SerializeField] private Image _bar;
        
        [Range(0,1)]
        [SerializeField] private float _percentage = 1f;
        
        private Image _background;


        private void OnValidate()
        {
            SetValue(_percentage);
        }


        private void Awake()
        {
            _background = GetComponent<Image>();
        }
        
        
        public void SetValue(float value)
        {
            _percentage = value;
            _bar.transform.localScale = _bar.transform.localScale.With(value);
        }
    }
}
