using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slingshot : MonoBehaviour
{
    [Header("Setup")]
    public Transform launchPoint;               // child at the cup
    public GameObject projectilePrefab;         // Projectile prefab
    [Range(1f, 6f)] public float maxPull = 3f;  // pull distance
    [Range(6f, 20f)] public float velocityMult = 12f;

    [Header("Rubber Bands (LineRenderers)")]
    public Transform bandLeft;                  // left fork tip
    public Transform bandRight;                 // right fork tip
    public LineRenderer lrLeft;                 // left line renderer
    public LineRenderer lrRight;                // right line renderer

    [Header("Trajectory Preview")]
    public LineRenderer aimLine;                // line renderer for arc
    [Range(10, 60)] public int aimSamples = 30;
    [Range(0.02f, 0.12f)] public float aimTimeStep = 0.06f;

    [Header("Audio")]
    public AudioSource sfxSource;               // on Slingshot
    public AudioClip sfxSnap;                   // short snap/thwip

    // runtime
    Projectile projectile;
    bool aiming = false;
    Vector3 launchPos;

    void Start()
    {
        launchPos = launchPoint.position;
        if (launchPoint) launchPoint.gameObject.SetActive(false);

        // init bands to cup
        if (lrLeft)
        {
            lrLeft.positionCount = 2;
            lrLeft.useWorldSpace = true;
            lrLeft.SetPosition(0, bandLeft ? bandLeft.position : transform.position);
            lrLeft.SetPosition(1, launchPos);
        }
        if (lrRight)
        {
            lrRight.positionCount = 2;
            lrRight.useWorldSpace = true;
            lrRight.SetPosition(0, bandRight ? bandRight.position : transform.position);
            lrRight.SetPosition(1, launchPos);
        }

        if (aimLine)
        {
            aimLine.useWorldSpace = true;
            aimLine.positionCount = 0; // hidden
        }
    }

    void OnMouseEnter()  { if (launchPoint) launchPoint.gameObject.SetActive(true); }
    void OnMouseExit()   { if (!aiming && launchPoint) launchPoint.gameObject.SetActive(false); }

    void OnMouseDown()
    {
        aiming = true;
        var go = Instantiate(projectilePrefab, launchPos, Quaternion.identity);
        projectile = go.GetComponent<Projectile>();
        projectile.Prepare();
    }

    void Update()
    {
        if (!aiming || projectile == null)
        {
            if (lrLeft)  lrLeft.SetPosition(1, launchPos);
            if (lrRight) lrRight.SetPosition(1, launchPos);
            if (aimLine) aimLine.positionCount = 0;
            return;
        }

        // mouse world point at slingshot Z
        Vector3 m = Input.mousePosition;
        m.z = Mathf.Abs(Camera.main.transform.position.z - launchPos.z);
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(m);

        Vector3 pull = mouseWorld - launchPos;
        if (pull.magnitude > maxPull) pull = pull.normalized * maxPull;

        Vector3 projPos = launchPos + pull;
        projectile.transform.position = projPos;

        // bands → projectile
        if (lrLeft)
        {
            lrLeft.SetPosition(0, bandLeft ? bandLeft.position : transform.position);
            lrLeft.SetPosition(1, projPos);
        }
        if (lrRight)
        {
            lrRight.SetPosition(0, bandRight ? bandRight.position : transform.position);
            lrRight.SetPosition(1, projPos);
        }

        // trajectory preview
        if (aimLine)
        {
            aimLine.positionCount = aimSamples;
            Vector3 v0 = -pull * velocityMult;
            for (int i = 0; i < aimSamples; i++)
            {
                float t = i * aimTimeStep;
                Vector3 p = launchPos + v0 * t + 0.5f * Physics.gravity * (t * t);
                aimLine.SetPosition(i, p);
            }
        }

        // release to launch
        if (Input.GetMouseButtonUp(0))
        {
            aiming = false;
            if (launchPoint) launchPoint.gameObject.SetActive(false);

            Vector3 velocity = -(projPos - launchPos) * velocityMult;
            projectile.Launch(velocity);

            if (sfxSource && sfxSnap) sfxSource.PlayOneShot(sfxSnap, 0.9f);

            MissionDemolition.NotifyShotFired();

            if (lrLeft)  lrLeft.SetPosition(1, launchPos);
            if (lrRight) lrRight.SetPosition(1, launchPos);
            if (aimLine) aimLine.positionCount = 0;
        }
    }
}
