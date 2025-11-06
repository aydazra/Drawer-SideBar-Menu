using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;

public class PortalButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("📦 REFERANSLAR")]
    [SerializeField] private Image buttonBackground;
    [SerializeField] private Image icon;
    [SerializeField] private Image glowEffect;
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private CanvasGroup glowCanvas;
    [SerializeField] private ParticleSystem buttonTrail;

    [Header("🎨 RENKLER")]
    [SerializeField] private Color normalColor = new Color(0.08f, 0.08f, 0.2f, 0.86f);
    [SerializeField] private Color hoverColor = new Color(0, 0.6f, 1f, 1f);
    [SerializeField] private Color glowColor = new Color(0, 1f, 1f, 0.5f);

    [Header("📊 VERİ")]
    public string buttonLabel = "BUTON";
    public int buttonIndex = 0;

    [Header("🎬 ANİMASYON")]
    [SerializeField] private float hoverScale = 1.15f;
    [SerializeField] private float clickScale = 1.3f;

    private RectTransform rectTransform;
    private Vector3 targetPosition;
    private Vector3 originalScale;
    private bool isActive = false;
    private bool isHovered = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        // Referansları otomatik bul
        if (buttonBackground == null)
            buttonBackground = GetComponent<Image>();

        if (icon == null)
            icon = transform.Find("Icon")?.GetComponent<Image>();

        if (glowEffect == null)
            glowEffect = transform.Find("GlowEffect")?.GetComponent<Image>();

        if (glowCanvas == null)
            glowCanvas = glowEffect?.GetComponent<CanvasGroup>();

        if (buttonText == null)
            buttonText = GetComponentInChildren<TextMeshProUGUI>();

        if (buttonTrail == null)
            buttonTrail = GetComponentInChildren<ParticleSystem>();
    }

    void Start()
    {
        originalScale = Vector3.one;

        // Yazıyı ayarla
        if (buttonText != null)
            buttonText.text = buttonLabel;

        // Glow'u kapat
        if (glowCanvas != null)
            glowCanvas.alpha = 0;

        // Particle'ı kapat
        if (buttonTrail != null)
        {
            var emission = buttonTrail.emission;
            emission.rateOverTime = 0;
        }
    }

    // Portaldan fırlama animasyonu
    public void LaunchFromPortal(Vector3 portalPosition, Vector3 targetPos, float delay)
    {
        targetPosition = targetPos;

        // Başlangıçta merkezdeyiz ve görünmeziz
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.localScale = Vector3.zero;

        // Particle trail'i aç
        if (buttonTrail != null)
        {
            var emission = buttonTrail.emission;
            emission.rateOverTime = 50;
        }

        // Animasyon sequence
        Sequence launchSeq = DOTween.Sequence();

        // Gecikme
        launchSeq.AppendInterval(delay);

        // YENI: Portal açılırken parlama efekti
        if (glowCanvas != null)
        {
            glowCanvas.alpha = 1f;
            launchSeq.Append(glowCanvas.DOFade(0f, 0.3f));
        }

        // 1. Merkezdeki portaldan büyüyerek çık - DAHA ETKİLEYİCİ
        launchSeq.Append(
            rectTransform.DOScale(originalScale * 0.5f, 0.3f)
            .SetEase(Ease.OutBack)
        );

        // YENI: Rastgele döndürme
        launchSeq.Join(
            rectTransform.DORotate(new Vector3(0, 0, Random.Range(-180f, 180f)), 0.3f)
        );

        // 2. Hedef pozisyona fırla - DAHA HIZLI VE ETKİLEYİCİ
        launchSeq.Append(
            rectTransform.DOAnchorPos(targetPosition, 0.6f)
            .SetEase(Ease.OutBack)
        );

        // 3. Normal boyuta büyü - DAHA ELASTIK
        launchSeq.Join(
            rectTransform.DOScale(originalScale * 1.2f, 0.4f)
            .SetEase(Ease.OutElastic)
        );

        launchSeq.Append(
            rectTransform.DOScale(originalScale, 0.2f)
            .SetEase(Ease.OutQuad)
        );

        // 4. Dönmeyi sıfırla
        launchSeq.Join(
            rectTransform.DORotate(Vector3.zero, 0.6f)
            .SetEase(Ease.OutElastic)
        );

        // YENI: Renkli flash efekti
        if (buttonBackground != null)
        {
            Color originalColor = buttonBackground.color;
            launchSeq.Insert(delay, buttonBackground.DOColor(Color.cyan, 0.3f));
            launchSeq.Insert(delay + 0.3f, buttonBackground.DOColor(originalColor, 0.5f));
        }

        // Bitince particle'ı kapat
        launchSeq.OnComplete(() => {
            isActive = true;
            if (buttonTrail != null)
            {
                var emission = buttonTrail.emission;
                emission.rateOverTime = 0;
            }
        });
    }

    // Portala geri çekilme animasyonu
    public void ReturnToPortal(System.Action onComplete = null)
    {
        isActive = false;

        // Particle trail'i aç
        if (buttonTrail != null)
        {
            var emission = buttonTrail.emission;
            emission.rateOverTime = 50;
        }

        Sequence returnSeq = DOTween.Sequence();

        // 1. Büyüyerek parla
        returnSeq.Append(
            rectTransform.DOScale(originalScale * 1.3f, 0.2f)
            .SetEase(Ease.OutQuad)
        );

        // 2. Merkeze doğru hızla çekil
        returnSeq.Append(
            rectTransform.DOAnchorPos(Vector2.zero, 0.6f)
            .SetEase(Ease.InExpo)
        );

        // 3. Küçülerek kaybol
        returnSeq.Join(
            rectTransform.DOScale(Vector3.zero, 0.6f)
            .SetEase(Ease.InBack)
        );

        // 4. Hızlı dönme
        returnSeq.Join(
            rectTransform.DORotate(new Vector3(0, 0, -720), 0.6f, RotateMode.FastBeyond360)
            .SetEase(Ease.InQuad)
        );

        // Glow efekti
        if (glowCanvas != null)
        {
            glowCanvas.DOFade(1f, 0.3f);
            glowCanvas.DOFade(0f, 0.3f).SetDelay(0.3f);
        }

        returnSeq.OnComplete(() => {
            if (buttonTrail != null)
            {
                var emission = buttonTrail.emission;
                emission.rateOverTime = 0;
            }
            onComplete?.Invoke();
        });
    }

    // HOVER
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isActive) return;

        isHovered = true;

        // Büyüt
        rectTransform.DOScale(originalScale * hoverScale, 0.25f)
            .SetEase(Ease.OutBack);

        // Renk değiştir
        if (buttonBackground != null)
        {
            buttonBackground.DOColor(hoverColor, 0.2f);
        }

        // Glow aç
        if (glowCanvas != null)
        {
            glowCanvas.DOFade(0.8f, 0.2f);
        }

        // Hafif particle
        if (buttonTrail != null)
        {
            var emission = buttonTrail.emission;
            emission.rateOverTime = 10;
        }

        // Hafif titreşim
        rectTransform.DOShakePosition(0.3f, 5f, 20);
    }

    // HOVER EXIT
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isActive) return;

        isHovered = false;

        // Normal boyut
        rectTransform.DOScale(originalScale, 0.25f)
            .SetEase(Ease.OutBack);

        // Normal renk
        if (buttonBackground != null)
        {
            buttonBackground.DOColor(normalColor, 0.2f);
        }

        // Glow kapat
        if (glowCanvas != null)
        {
            glowCanvas.DOFade(0f, 0.2f);
        }

        // Particle kapat
        if (buttonTrail != null)
        {
            var emission = buttonTrail.emission;
            emission.rateOverTime = 0;
        }
    }

    // CLICK
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isActive) return;

        Debug.Log($"🎯 {buttonLabel} tıklandı!");

        // Pulse efekti
        Sequence clickSeq = DOTween.Sequence();
        clickSeq.Append(rectTransform.DOScale(originalScale * clickScale, 0.15f));
        clickSeq.Append(rectTransform.DOScale(originalScale * hoverScale, 0.15f));

        // Flash efekti
        if (glowCanvas != null)
        {
            glowCanvas.alpha = 1f;
            glowCanvas.DOFade(0.5f, 0.3f);
        }

        // Particle patlaması
        if (buttonTrail != null)
        {
            buttonTrail.Emit(30);
        }

        // Manager'a bildir
        PortalMenuManager manager = GetComponentInParent<PortalMenuManager>();
        if (manager != null)
        {
            manager.OnButtonClicked(this);
        }
    }

    // Buton bilgilerini ayarla
    public void SetButtonData(string label, int index)
    {
        buttonLabel = label;
        buttonIndex = index;

        if (buttonText != null)
            buttonText.text = label;
    }
}