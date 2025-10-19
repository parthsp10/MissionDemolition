using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudCrafter : MonoBehaviour
{
    [Header("Set in Inspector")]
    public int numClouds = 40;
    public GameObject cloudPrefab;                 
    public Vector3 cloudPosMin = new Vector3(-50, -5, 10);
    public Vector3 cloudPosMax = new Vector3(150, 100, 10);
    public float cloudScaleMin = 1f;
    public float cloudScaleMax = 3f;
    public float cloudSpeedMult = 0.5f;

    GameObject[] clouds;

    void Awake()
    {
        if (!cloudPrefab)
        {
            Debug.LogWarning("CloudCrafter: cloudPrefab not assigned.");
            return;
        }

        clouds = new GameObject[numClouds];
        for (int i = 0; i < numClouds; i++)
        {
            GameObject c = Instantiate(cloudPrefab, transform);

            float u = Random.value;                       
            float scale = Mathf.Lerp(cloudScaleMin, cloudScaleMax, u);

            Vector3 pos = Vector3.zero;
            pos.x = Random.Range(cloudPosMin.x, cloudPosMax.x);
            pos.y = Mathf.Lerp(cloudPosMin.y, Random.Range(cloudPosMin.y, cloudPosMax.y), u);
            pos.z = 100f - 90f * u;                        

            c.transform.position = pos;
            c.transform.localScale = Vector3.one * scale;

            clouds[i] = c;
        }
    }

    void Update()
    {
        if (clouds == null) return;
        foreach (var c in clouds)
        {
            if (!c) continue;
            float scale = c.transform.localScale.x;
            Vector3 p = c.transform.position;
            p.x -= scale * Time.deltaTime * cloudSpeedMult; 
            if (p.x <= cloudPosMin.x) p.x = cloudPosMax.x;  
            c.transform.position = p;
        }
    }
}
