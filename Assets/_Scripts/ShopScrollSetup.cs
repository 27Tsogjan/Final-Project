/*  ShopScrollSetup.cs
    Keeps the shop item list scrolling vertically.
    Put this on the ItemScrollView object (the one with the Scroll Rect).

    On start it sets up the Viewport, Content, layout and scrollbar so
    rows stack from the top, the list is clipped to the viewport, and a
    scrollbar appears only when the rows are taller than the viewport.
*/

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ShopScrollSetup : MonoBehaviour
{
    [Header("List Layout")]
    [SerializeField] private float rowSpacing = 4f;
    [SerializeField] private int padding = 6;

    [Header("Scrolling")]
    [SerializeField] private float scrollSensitivity = 20f;

    private ScrollRect scrollRect;

    private void Awake() {
        scrollRect = GetComponent<ScrollRect>();
        Configure();
    }

    private void Configure() {
        RectTransform viewport = scrollRect.viewport;
        RectTransform content = scrollRect.content;

        if (viewport == null || content == null) {
            Debug.LogWarning("ShopScrollSetup: assign Viewport and Content on the Scroll Rect.", this);
            return;
        }

        // Scroll Rect: vertical only
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = scrollSensitivity;

        // Layout components on the viewport or scroll view stretch it to fit every row,
        // so nothing gets clipped and nothing scrolls. They belong on Content only.
        foreach (ContentSizeFitter fitter in viewport.GetComponents<ContentSizeFitter>()) {
            Destroy(fitter);
        }

        foreach (LayoutGroup group in viewport.GetComponents<LayoutGroup>()) {
            Destroy(group);
        }

        foreach (ContentSizeFitter fitter in GetComponents<ContentSizeFitter>()) {
            Destroy(fitter);
        }

        foreach (LayoutGroup group in GetComponents<LayoutGroup>()) {
            Destroy(group);
        }

        // Viewport fills the scroll view and clips anything outside it
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.pivot = new Vector2(0f, 1f);

        if (scrollRect.verticalScrollbar == null) {
            viewport.offsetMin = Vector2.zero;
            viewport.offsetMax = Vector2.zero;
        }

        if (viewport.GetComponent<RectMask2D>() == null && viewport.GetComponent<Mask>() == null) {
            viewport.gameObject.AddComponent<RectMask2D>();
        }

        // Content hangs from the top and grows downward
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(0f, content.sizeDelta.y);

        // Only one layout group can sit on an object
        LayoutGroup existing = content.GetComponent<LayoutGroup>();

        if (existing != null && !(existing is VerticalLayoutGroup)) {
            Debug.LogWarning("ShopScrollSetup: Content has a " + existing.GetType().Name +
                             ". Remove it so a Vertical Layout Group can be used.", content);
            return;
        }

        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();

        if (layout == null) {
            layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        }

        layout.spacing = rowSpacing;
        layout.padding = new RectOffset(padding, padding, padding, padding);
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter contentFitter = content.GetComponent<ContentSizeFitter>();

        if (contentFitter == null) {
            contentFitter = content.gameObject.AddComponent<ContentSizeFitter>();
        }

        contentFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Scrollbar: shown only when the list is taller than the viewport
        if (scrollRect.verticalScrollbar != null) {
            scrollRect.verticalScrollbar.gameObject.SetActive(true);
            scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        }

        if (scrollRect.horizontalScrollbar != null) {
            scrollRect.horizontalScrollbar.gameObject.SetActive(false);
            scrollRect.horizontalScrollbar = null;
        }
    }
}