using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class StarburstRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private bool pulseEffect = true;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.2f;

    private RectTransform rt;
    private Image img;
    private Vector3 originalScale;

    void Start()
    {
        rt = GetComponent<RectTransform>();
        img = GetComponent<Image>();
        originalScale = rt.localScale;

        // Sürekli pulse (nabýz)
        if (pulseEffect)
        {
            rt.DOScale(originalScale * (1f + pulseAmount), pulseSpeed)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        // Renk animasyonu
        img.DOColor(new Color(0, 1f, 1f), 1f)
            .SetLoops(-1, LoopType.Yoyo);
    }

    void Update()
    {
        rt.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
    }
}
