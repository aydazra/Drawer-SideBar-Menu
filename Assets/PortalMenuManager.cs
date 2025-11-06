using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;
using Sequence = DG.Tweening.Sequence; // Namespace çakışmasını çöz

public class PortalMenuManager : MonoBehaviour
{
    [Header("🌀 PORTAL REFERANSLARI")]
    [SerializeField] private RectTransform portalCore;
    [SerializeField] private RectTransform portalRing1;
    [SerializeField] private RectTransform portalRing2;
    [SerializeField] private CanvasGroup portalCoreCanvas;
    [SerializeField] private CanvasGroup portalRing1Canvas;
    [SerializeField] private CanvasGroup portalRing2Canvas;
    [SerializeField] private ParticleSystem energyParticles;
    [SerializeField] private ParticleSystem spiralParticles;

    [Header("🔘 BUTONLAR")]
    [SerializeField] private List<PortalButton> buttons = new List<PortalButton>();
    [SerializeField] private bool autoFindButtons = true;

    [Header("⚙️ ANİMASYON AYARLARI")]
    [SerializeField] private float portalOpenDuration = 1.5f;
    [SerializeField] private float buttonLaunchDelay = 0.2f;
    [SerializeField] private float portalRotationSpeed = 30f;

    [Header("📍 BUTON POZİSYONLARI")]
    [SerializeField] private float buttonRadius = 400f;
    [SerializeField] private bool useCircularLayout = true;

    [Header("🔊 SES EFEKTLERİ (Opsiyonel)")]
    [SerializeField] private AudioClip portalOpenSound;
    [SerializeField] private AudioClip buttonLaunchSound;
    [SerializeField] private AudioClip buttonClickSound;

    private bool isPortalOpen = false;
    private bool isAnimating = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        // Referansları otomatik bul
        AutoFindReferences();

        // Butonları otomatik bul
        if (autoFindButtons)
        {
            buttons.Clear();
            buttons.AddRange(GetComponentsInChildren<PortalButton>(true));

            // Buton bilgilerini ayarla
            string[] buttonLabels = { "BAŞLA", "AYARLAR", "SKOR", "YARDIM", "ÇIKIŞ" };
            for (int i = 0; i < buttons.Count && i < buttonLabels.Length; i++)
            {
                buttons[i].SetButtonData(buttonLabels[i], i);
            }
        }

        // Başlangıçta her şey kapalı
        HidePortal();
        HideAllButtons();

        Debug.Log($"🌀 Portal hazır! {buttons.Count} buton bulundu.");

        // 0.5 saniye sonra portalı aç
        DOVirtual.DelayedCall(0.5f, () => OpenPortal());
    }

    void Update()
    {
        // Portal sürekli dönsün
        if (isPortalOpen && portalCore != null)
        {
            portalCore.Rotate(Vector3.forward, portalRotationSpeed * Time.deltaTime);
        }

        if (portalRing1 != null)
        {
            portalRing1.Rotate(Vector3.forward, -portalRotationSpeed * 0.7f * Time.deltaTime);
        }

        if (portalRing2 != null)
        {
            portalRing2.Rotate(Vector3.forward, portalRotationSpeed * 0.5f * Time.deltaTime);
        }
    }

    void AutoFindReferences()
    {
        if (portalCore == null)
            portalCore = transform.Find("PortalCore")?.GetComponent<RectTransform>();

        if (portalRing1 == null)
            portalRing1 = transform.Find("PortalRing1")?.GetComponent<RectTransform>();

        if (portalRing2 == null)
            portalRing2 = transform.Find("PortalRing2")?.GetComponent<RectTransform>();

        if (portalCoreCanvas == null)
            portalCoreCanvas = portalCore?.GetComponent<CanvasGroup>();

        if (portalRing1Canvas == null)
            portalRing1Canvas = portalRing1?.GetComponent<CanvasGroup>();

        if (portalRing2Canvas == null)
            portalRing2Canvas = portalRing2?.GetComponent<CanvasGroup>();

        if (energyParticles == null)
            energyParticles = portalCore?.Find("EnergyParticles")?.GetComponent<ParticleSystem>();

        if (spiralParticles == null)
            spiralParticles = portalCore?.Find("SpiralParticles")?.GetComponent<ParticleSystem>();
    }

    // Portalı gizle
    void HidePortal()
    {
        if (portalCoreCanvas != null) portalCoreCanvas.alpha = 0;
        if (portalRing1Canvas != null) portalRing1Canvas.alpha = 0;
        if (portalRing2Canvas != null) portalRing2Canvas.alpha = 0;

        if (portalCore != null) portalCore.localScale = Vector3.zero;
        if (portalRing1 != null) portalRing1.localScale = Vector3.zero;
        if (portalRing2 != null) portalRing2.localScale = Vector3.zero;
    }

    // Tüm butonları gizle
    void HideAllButtons()
    {
        foreach (var btn in buttons)
        {
            btn.transform.localScale = Vector3.zero;
        }
    }

    // Portalı aç
    public void OpenPortal()
    {
        if (isAnimating) return;

        isAnimating = true;
        isPortalOpen = true;

        // Ses
        if (portalOpenSound != null)
            audioSource.PlayOneShot(portalOpenSound);

        Debug.Log("🌀 Portal açılıyor...");

        // YENI: Kamera titreşimi
        Camera.main.transform.DOShakePosition(1f, 0.3f, 20);
        Camera.main.transform.DOShakeRotation(1f, 2f, 20);

        Sequence openSeq = DOTween.Sequence();

        // YENI: Tüm halkaları önce biraz küçült (anticipation)
        openSeq.Append(portalCore.DOScale(Vector3.one * 0.5f, 0.2f));

        // 1. Portal Core PATLAR gibi büyür
        openSeq.Append(portalCore.DOScale(Vector3.one * 1.3f, 0.3f)
            .SetEase(Ease.OutBack));
        openSeq.Append(portalCore.DOScale(Vector3.one, 0.2f)
            .SetEase(Ease.OutElastic));
        openSeq.Join(portalCoreCanvas.DOFade(1f, 0.3f));

        // YENI: Core parlaması
        if (portalCore.GetComponent<Image>() != null)
        {
            var coreImg = portalCore.GetComponent<Image>();
            openSeq.Insert(0.3f, coreImg.DOColor(Color.white, 0.2f));
            openSeq.Insert(0.5f, coreImg.DOColor(new Color(0.4f, 0f, 0.8f, 0.8f), 0.3f));
        }

        // 2. Ring 1 dışarıya doğru genişler
        openSeq.Append(portalRing1.DOScale(Vector3.one * 1.2f, 0.3f)
            .SetEase(Ease.OutBack));
        openSeq.Append(portalRing1.DOScale(Vector3.one, 0.15f));
        openSeq.Join(portalRing1Canvas.DOFade(1f, 0.2f));

        // 3. Ring 2 genişler
        openSeq.Append(portalRing2.DOScale(Vector3.one * 1.2f, 0.3f)
            .SetEase(Ease.OutBack));
        openSeq.Append(portalRing2.DOScale(Vector3.one, 0.15f));
        openSeq.Join(portalRing2Canvas.DOFade(1f, 0.2f));

        // 4. Particle sistemlerini PATLATARAK aktifleştir
        openSeq.AppendCallback(() => {
            if (energyParticles != null)
            {
                energyParticles.Play();
                energyParticles.Emit(100); // Büyük patlama
            }
            if (spiralParticles != null)
            {
                spiralParticles.Play();
                spiralParticles.Emit(50);
            }
        });

        // 5. Butonları fırlat
        openSeq.AppendInterval(0.3f);
        openSeq.AppendCallback(() => LaunchButtons());

        openSeq.OnComplete(() => {
            isAnimating = false;
            Debug.Log("✅ Portal açıldı!");
        });
    }

    // Butonları portaldan fırlat
    void LaunchButtons()
    {
        if (buttonLaunchSound != null)
            audioSource.PlayOneShot(buttonLaunchSound);

        for (int i = 0; i < buttons.Count; i++)
        {
            Vector3 targetPos = CalculateButtonPosition(i, buttons.Count);
            float delay = i * buttonLaunchDelay;

            buttons[i].LaunchFromPortal(Vector3.zero, targetPos, delay);
        }
    }

    // Buton pozisyonunu hesapla
    Vector3 CalculateButtonPosition(int index, int totalButtons)
    {
        if (useCircularLayout)
        {
            // Dairesel düzen
            float angle = (360f / totalButtons) * index;
            float angleRad = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(angleRad) * buttonRadius;
            float y = Mathf.Sin(angleRad) * buttonRadius;

            return new Vector3(x, y, 0);
        }
        else
        {
            // Grid düzen
            int columns = Mathf.CeilToInt(Mathf.Sqrt(totalButtons));
            int row = index / columns;
            int col = index % columns;

            float spacing = 220f;
            float offsetX = -(columns - 1) * spacing * 0.5f;
            float offsetY = (columns - 1) * spacing * 0.5f;

            return new Vector3(
                offsetX + col * spacing,
                offsetY - row * spacing,
                0
            );
        }
    }

    // Buton tıklandığında
    public void OnButtonClicked(PortalButton button)
    {
        if (isAnimating) return;

        isAnimating = true;

        // Ses
        if (buttonClickSound != null)
            audioSource.PlayOneShot(buttonClickSound);

        Debug.Log($"🎯 {button.buttonLabel} seçildi! Portala çekiliyor...");

        // Seçilen butonu portala çek
        button.ReturnToPortal(() => {
            // Buton portala girdiğinde
            Debug.Log($"✅ {button.buttonLabel} işlemi tamamlandı!");

            // 1 saniye bekle sonra tekrar aç
            DOVirtual.DelayedCall(1f, () => {
                ReopenPortal();
            });
        });

        // Diğer butonları hafif titret
        foreach (var btn in buttons)
        {
            if (btn != button)
            {
                btn.transform.DOShakePosition(0.5f, 10f, 20);
            }
        }
    }

    // Portalı kapat
    public void ClosePortal()
    {
        if (isAnimating) return;

        isAnimating = true;
        isPortalOpen = false;

        Debug.Log("🌀 Portal kapanıyor...");

        // Önce butonları geri çek
        for (int i = 0; i < buttons.Count; i++)
        {
            float delay = i * 0.1f;
            DOVirtual.DelayedCall(delay, () => {
                buttons[i].ReturnToPortal();
            });
        }

        // Sonra portalı kapat
        float totalButtonTime = buttons.Count * 0.1f + 0.8f;

        Sequence closeSeq = DOTween.Sequence();
        closeSeq.AppendInterval(totalButtonTime);

        // Ring 2 küçül
        closeSeq.Append(portalRing2.DOScale(Vector3.zero, 0.4f)
            .SetEase(Ease.InBack));
        closeSeq.Join(portalRing2Canvas.DOFade(0f, 0.3f));

        // Ring 1 küçül
        closeSeq.Append(portalRing1.DOScale(Vector3.zero, 0.4f)
            .SetEase(Ease.InBack));
        closeSeq.Join(portalRing1Canvas.DOFade(0f, 0.3f));

        // Core küçül
        closeSeq.Append(portalCore.DOScale(Vector3.zero, 0.5f)
            .SetEase(Ease.InBack));
        closeSeq.Join(portalCoreCanvas.DOFade(0f, 0.4f));

        // Particle'ları durdur
        closeSeq.AppendCallback(() => {
            if (energyParticles != null) energyParticles.Stop();
            if (spiralParticles != null) spiralParticles.Stop();
        });

        closeSeq.OnComplete(() => {
            isAnimating = false;
            Debug.Log("✅ Portal kapandı!");
        });
    }

    // Portalı yeniden aç
    void ReopenPortal()
    {
        isAnimating = false;

        // Tüm butonları göster
        foreach (var btn in buttons)
        {
            btn.transform.localScale = Vector3.zero;
        }

        // Portalı tekrar aç
        LaunchButtons();

        isAnimating = false;
    }

    // Manuel olarak portalı aç/kapat
    public void TogglePortal()
    {
        if (isPortalOpen)
            ClosePortal();
        else
            OpenPortal();
    }

    // Belirli bir butonu programatik olarak tetikle
    public void SelectButton(int index)
    {
        if (index >= 0 && index < buttons.Count)
        {
            OnButtonClicked(buttons[index]);
        }
    }
}
