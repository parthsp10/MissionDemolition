using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCam : MonoBehaviour
{
    // The target the camera is currently following
    static Transform POI;

    [Header("Follow")]
    public Vector3 offset = new Vector3(0, 2f, -20f);
    public Vector2 minXY = new Vector2(-5f, -2f);
    [Range(0.01f, 0.2f)] public float easing = 0.05f;

    [Header("Return-to-Slingshot")]
    public Transform slingshot;          // assign in Inspector
    [Range(0.5f, 5f)] public float followSeconds = 2.5f;   // how long to follow the projectile
    public float speedThreshold = 0.5f;  // if projectile slows below this, snap back

    float followUntil = -1f;             // world time until which we follow the projectile

    /// <summary>
    /// Set the point of interest for the camera.
    /// If it's a projectile (has a Rigidbody and isn't the slingshot), start a timed follow.
    /// </summary>
    public static void SetPOI(Transform t)
    {
        POI = t;

        var cam = Camera.main ? Camera.main.GetComponent<FollowCam>() : null;
        if (cam == null) return;

        if (t != null && t != cam.slingshot && t.GetComponent<Rigidbody>() != null)
        {
            // Follow a projectile for a limited time
            cam.followUntil = Time.time + cam.followSeconds;
        }
        else
        {
            // Follow slingshot (or nothing) indefinitely
            cam.followUntil = -1f;
        }
    }

    void LateUpdate()
    {
        // If we're following a projectile, decide when to go back to the slingshot
        if (POI != null && slingshot != null && POI != slingshot)
        {
            bool timerExpired = (followUntil > 0f && Time.time > followUntil);

            bool nearlyStopped = false;
            var rb = POI.GetComponent<Rigidbody>();
            if (rb != null) nearlyStopped = rb.isKinematic || rb.velocity.magnitude < speedThreshold;

            if (timerExpired || nearlyStopped)
            {
                POI = slingshot;
                followUntil = -1f;
            }
        }

        Vector3 dest = (POI != null) ? POI.position : Vector3.zero;
        dest.x = Mathf.Max(minXY.x, dest.x);
        dest.y = Mathf.Max(minXY.y, dest.y);
        dest += offset;

        float t = 1f - Mathf.Pow(1f - easing, Time.deltaTime * 60f);
        transform.position = Vector3.Lerp(transform.position, dest, t);
    }
}
