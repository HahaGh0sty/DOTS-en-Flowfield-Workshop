using System;
using System.Reflection;
using Buildings.BuildSystem;
using UnityEngine;
using Object = UnityEngine.Object;



namespace Dev.__Assets.Scripts
{
    public class HackyBind : MonoBehaviour
    {
        [SerializeField] private Object _target;
        [SerializeField] private string _fieldName;
        [SerializeField] private Object _value;


        private void Awake()
        {
            FieldInfo field = _target.GetType().GetField(_fieldName);
            field.SetValue(_target, _value);
        }
    }
}
