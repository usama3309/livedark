using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public  class triggerLight :MonoBehaviour
    {
        [SerializeField] private GameObject lightDeafult, lightChamber;
         void Start()
        {
            lightDeafult.SetActive(true);
            lightChamber.SetActive(false);
        }
        private void OnTriggerEnter2D()
        {

                lightDeafult.SetActive(false);
                lightChamber.SetActive(true);

            CancelInvoke("ResetLights");

            // 3. Schedule the reset in 5 seconds
            Invoke("ResetLights", 5f);
        }

        private void ResetLights()
        {
            Debug.Log("5 seconds up! Resetting...");
            lightDeafult.SetActive(true);
            lightChamber.SetActive(false);
        }

    }
}
