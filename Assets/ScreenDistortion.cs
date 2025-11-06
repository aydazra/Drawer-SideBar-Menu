using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ScreenDistortion : MonoBehaviour
{
    [Header("⚙️ AYARLAR")]
    [SerializeField] private float distortionSpeed = 2f;
    [SerializeField] private float distortionAmount = 20f;
    [SerializeField] private bool autoStart = true;

    private RectTransform[] children;
    private Vector3[] originalPositions;
    private float time;

    void Start()
    {
        // Canvas'taki tüm UI elementlerini al
        children = GetComponentsInChildren<RectTransform>();
        originalPositions = new Vector3[children.Length];

        for (int i = 0; i < children.Length; i++)
        {
            originalPositions[i] = children[i].anchoredPosition;
        }

        if (autoStart)
        {
            StartDistortion();
        }
    }

    void Update()
    {
        if (!autoStart) return;

        time += Time.deltaTime * distortionSpeed;

        // Her UI elementini hafif hareket ettir
        for (int i = 0; i < children.Length; i++)
        {
            if (children[i] == transform) continue;

            float offsetX = Mathf.Sin(time + i) * distortionAmount;
            float offsetY = Mathf.Cos(time * 0.7f + i) * distortionAmount * 0.5f;

            Vector3 distortedPos = originalPositions[i] + new Vector3(offsetX, offsetY, 0);
            children[i].anchoredPosition = Vector2.Lerp(
                children[i].anchoredPosition,
                distortedPos,
                Time.deltaTime * 2f
            );
        }
    }

    public void StartDistortion()
    {
        autoStart = true;
    }

    public void StopDistortion()
    {
        autoStart = false;

        // Elementleri orijinal pozisyonlarına döndür
        for (int i = 0; i < children.Length; i++)
        {
            // DOAnchorPos kullan (daha basit)
            children[i].DOAnchorPos(originalPositions[i], 0.5f)
                .SetEase(Ease.OutQuad);
        }
    }
}
