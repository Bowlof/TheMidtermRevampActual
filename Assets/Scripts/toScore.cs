using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class toScore : MonoBehaviour
{
   [SerializeField] private Collector collector; //player collector
   [SerializeField] private CamPlayerFollow camFollow; //score manager

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            if(collector != null && camFollow != null)
            {
                collector.ScoreAll(camFollow);
                Debug.Log("Scoring all collected items.");
            }
        }
    }
}