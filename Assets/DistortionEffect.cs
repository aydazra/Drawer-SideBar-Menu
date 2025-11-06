using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DistortionEffect : MonoBehaviour
{
    private RectTransform rt;
    private float time;

    void Start()
    {
        rt = GetComponent<RectTransform>();
    }

    void Update()
    {
        time += Time.deltaTime * 2f;
        float scale = 1f + Mathf.Sin(time) * 0.1f;
        rt.localScale = Vector3.one * scale;

        rt.Rotate(Vector3.forward, Time.deltaTime * 20f);
    }
}
