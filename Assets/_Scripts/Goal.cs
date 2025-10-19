using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goal : MonoBehaviour
{
    [Tooltip("If true: use trigger collider + OnTriggerEnter. If false: solid collider + OnCollisionEnter.")]
    public bool useTrigger = false;

    void OnCollisionEnter(Collision c)
    {
        if (useTrigger) return;
        if (c.gameObject.GetComponent<Projectile>())
        {
            FindObjectOfType<MissionDemolition>()?.NotifyWin();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!useTrigger) return;
        if (other.GetComponent<Projectile>())
        {
            FindObjectOfType<MissionDemolition>()?.NotifyWin();
        }
    }
}
