using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI References")]
    public RectTransform iconRect;
    public Image iconImage;
    public Sprite customIconSprite;
    public Vector2 iconSize = new Vector2(56f, 56f);

    [Header("Glow Settings")]
    public Color glowColor = new Color(1f, 0.85f, 0.25f, 0.9f);
    public float pulseSpeed = 4f;
    public float pulseScaleAmount = 0.12f;

    private Camera mainCamera;
    private Interactable currentTarget;
    private Action onLeftClickCallback;
    private Image glowImage;
    private RectTransform glowRect;

    public void Initialize(Action onLeftClick)
    {
        onLeftClickCallback = onLeftClick;
        mainCamera = Camera.main;

        EnsureEventSystemExists();
        EnsureUIIconExists();
        Hide();
    }

    public void Show(Interactable target)
    {
        currentTarget = target;
        if (iconRect != null && !iconRect.gameObject.activeSelf)
        {
            iconRect.gameObject.SetActive(true);
        }
        UpdatePosition();
    }

    public void Hide()
    {
        currentTarget = null;
        if (iconRect != null && iconRect.gameObject.activeSelf)
        {
            iconRect.gameObject.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        if (currentTarget != null && iconRect != null && iconRect.gameObject.activeSelf)
        {
            UpdatePosition();
            UpdateGlowEffect();
        }
    }

    private void UpdateGlowEffect()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * pulseSpeed);

        if (glowImage != null)
        {
            Color c = glowColor;
            c.a = Mathf.Lerp(0.45f, glowColor.a, pulse);
            glowImage.color = c;
        }

        if (glowRect != null)
        {
            float scale = 1f + pulse * pulseScaleAmount;
            glowRect.localScale = new Vector3(scale, scale, 1f);
        }

        if (iconImage != null)
        {
            iconImage.color = Color.Lerp(Color.white, new Color(1f, 0.96f, 0.7f, 1f), pulse);
        }
    }

    private void UpdatePosition()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        Vector3 worldPos = currentTarget.GetIconWorldPosition();
        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldPos);

        if (screenPos.z < 0f)
        {
            iconRect.gameObject.SetActive(false);
            return;
        }

        if (!iconRect.gameObject.activeSelf)
        {
            iconRect.gameObject.SetActive(true);
        }

        iconRect.position = screenPos;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && currentTarget != null)
        {
            onLeftClickCallback?.Invoke();
        }
    }

    private void EnsureEventSystemExists()
    {
        if (FindAnyObjectByType<EventSystem>() != null)
            return;

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();
    }

    private void EnsureUIIconExists()
    {
        if (iconRect != null)
        {
            if (iconImage == null)
            {
                iconImage = iconRect.GetComponent<Image>();
            }
            EnsureGlowHaloExists();

            if (iconRect.GetComponent<InteractionIconClickForwarder>() == null && iconRect.GetComponent<InteractionUI>() == null)
            {
                // Forward clicks from the assigned icon object to this InteractionUI
                var forwarder = iconRect.gameObject.AddComponent<InteractionIconClickForwarder>();
                forwarder.SetTarget(this);
            }
            return;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("InteractionCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        else if (canvas.GetComponent<GraphicRaycaster>() == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        GameObject iconObj = new GameObject("InteractionIcon");
        iconObj.transform.SetParent(canvas.transform, false);

        iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.sizeDelta = iconSize;

        iconImage = iconObj.AddComponent<Image>();
        iconImage.sprite = customIconSprite != null ? customIconSprite : CreateDefaultIconSprite();
        iconImage.raycastTarget = true;

        Button button = iconObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0.92f);
        colors.highlightedColor = new Color(1f, 0.92f, 0.45f, 1f);
        colors.pressedColor = new Color(0.8f, 0.7f, 0.25f, 1f);
        button.colors = colors;

        var forwarderComp = iconObj.AddComponent<InteractionIconClickForwarder>();
        forwarderComp.SetTarget(this);

        EnsureGlowHaloExists();
    }

    private void EnsureGlowHaloExists()
    {
        if (iconRect == null || glowImage != null)
            return;

        GameObject glowObj = new GameObject("GlowHalo");
        glowObj.transform.SetParent(iconRect, false);
        glowObj.transform.SetAsFirstSibling();

        glowRect = glowObj.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.offsetMin = new Vector2(-18f, -18f);
        glowRect.offsetMax = new Vector2(18f, 18f);

        glowImage = glowObj.AddComponent<Image>();
        glowImage.sprite = CreateGlowSprite();
        glowImage.color = glowColor;
        glowImage.raycastTarget = false;
    }

    private static Sprite CreateGlowSprite()
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float maxRadius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                float t = Mathf.Clamp01(1f - (dist / maxRadius));
                float alpha = t * t;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private static Sprite CreateDefaultIconSprite()
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float outerRadius = size * 0.46f;
        float innerRadius = size * 0.36f;
        float dotRadius = size * 0.14f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                Color color = Color.clear;

                if (dist <= outerRadius)
                {
                    if (dist >= innerRadius || dist <= dotRadius)
                    {
                        color = Color.white;
                    }
                    else
                    {
                        color = new Color(0.15f, 0.15f, 0.15f, 0.75f);
                    }
                }

                tex.SetPixel(x, y, color);
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}

public class InteractionIconClickForwarder : MonoBehaviour, IPointerClickHandler
{
    private InteractionUI owner;

    public void SetTarget(InteractionUI target)
    {
        owner = target;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        owner?.OnPointerClick(eventData);
    }
}
