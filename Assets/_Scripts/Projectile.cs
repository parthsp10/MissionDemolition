using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(TrailRenderer))]
public class Projectile : MonoBehaviour
{
    Rigidbody rb;
    TrailRenderer tr;
    AudioSource sfx;

    // --- Auto-destroy fields ---
    private bool launched = false;
    private float stopTimer = 0f;
    private float lifetime = 0f;

    [Header("Auto-Destruction Settings")]
    [Tooltip("Minimum speed before the ball is considered stopped.")]
    public float minSpeed = 0.5f;

    [Tooltip("Seconds to wait before destroying the ball after it stops.")]
    public float timeBeforeDestroy = 2.5f;

    [Tooltip("Maximum lifetime of the projectile in seconds.")]
    public float maxLifetime = 15f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        tr = GetComponent<TrailRenderer>();
        sfx = GetComponent<AudioSource>();
    }

    public void Prepare()
    {
        rb.isKinematic = true;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        tr.Clear();
    }

    public void Launch(Vector3 velocity)
    {
        rb.isKinematic = false;
        rb.velocity = velocity;
        FollowCam.SetPOI(transform);
        launched = true;

        if (sfx)
        {
            sfx.loop = true;
            sfx.playOnAwake = false;
            sfx.volume = 0f;
            sfx.pitch = 1f;
            sfx.Play();
        }
    }

    void Update()
    {
        if (sfx)
        {
            float speed = rb.velocity.magnitude;
            sfx.volume = Mathf.Clamp01(speed / 30f);
            sfx.pitch = Mathf.Lerp(0.85f, 1.4f, Mathf.Clamp01(speed / 30f));
        }

        // --- Auto-destroy logic ---
        if (!launched) return;

        lifetime += Time.deltaTime;

        if (rb.velocity.magnitude < minSpeed)
            stopTimer += Time.deltaTime;
        else
            stopTimer = 0f;

        if (stopTimer >= timeBeforeDestroy || lifetime >= maxLifetime)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision c)
    {
        float v = c.relativeVelocity.magnitude;
        float mag = Mathf.Clamp01(v / 20f) * 0.3f;           // 0..0.3
        float dur = Mathf.Lerp(0.08f, 0.2f, Mathf.Clamp01(v / 20f));
        StartCoroutine(CamShake(dur, mag));
    }

    IEnumerator CamShake(float dur, float mag)
    {
        var cam = Camera.main.transform;
        Vector3 orig = cam.position;
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            cam.position = orig + (Vector3)Random.insideUnitCircle * mag;
            yield return null;
        }
        cam.position = orig;
    }
}
