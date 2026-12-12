using System;

using Managers;

using TMPro;

using UnityEngine;



namespace UI.Power
{
    public class PowerManager : MonoBehaviour
    {
        [SerializeField] private Bar      _powerBar;
        [SerializeField] private TMP_Text _powerText;
        [SerializeField] private TMP_Text _consumptionText;


        private void FixedUpdate()
        {
            // if (MainBase.instance == null) return;
            //
            // _powerBar.SetValue(MainBase.instance.powerRatio);
            // _powerText.text       = MainBase.instance.powerOutput.ToString();
            // _consumptionText.text = MainBase.instance.powerConsumption.ToString();
        }
    }
}
