#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using Il2Cpp;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AffinityHudTFT
{
    internal sealed class AffinityHudController
    {
        private sealed class RowWidgets
        {
            public GameObject Root = null!;
            public RectTransform Rect = null!;
            public GameObject BannerObj = null!;
            public Image BannerBg = null!;
            public Image TierRim = null!;
            public Image ShimmerOverlay = null!;
            public RectTransform ShimmerRect = null!;
            public Image HexImage = null!;
            public Image JadeRefraction = null!;
            public RectTransform JadeRefractionRect = null!;
            public Image EmblemImage = null!;
            public readonly Image[] JadeCornerStars = new Image[3];
            public readonly RectTransform[] JadeCornerStarRects = new RectTransform[3];
            public readonly Image[] JadeBannerMotes = new Image[5];
            public readonly RectTransform[] JadeBannerMoteRects = new RectTransform[5];
            public GameObject CountPillObj = null!;
            public Image CountPillBg = null!;
            public TextMeshProUGUI CountText = null!;
            public GameObject TextColumnObj = null!;
            public TextMeshProUGUI NameText = null!;
            public TextMeshProUGUI ThresholdsText = null!;
            public AffinityEntry? BoundEntry;
        }

        // Base layout metrics (1920x1080 ScreenSpaceOverlay reference)
        private const float ExpandedRowWidth = 278f;
        private const float ExpandedRowHeight = 54f;
        private const float ExpandedRowSpacing = 7f;
        private const float CollapsedRowWidth = 48f;
        private const float CollapsedRowHeight = 46f;
        private const float CollapsedRowSpacing = 5f;
        private const float ToggleRowOffset = 32f;
        private const float TooltipWidth = 486f;

        private SynergyDisplay? _vanillaDisplay;
        private GameObject? _overlayCanvasObj;
        private Canvas? _overlayCanvas;
        private RectTransform? _overlayCanvasRect;
        private TMP_FontAsset? _fontAsset;

        private GameObject? _hudRoot;
        private RectTransform? _hudRect;
        private RectTransform? _toggleBtnRect;
        private TextMeshProUGUI? _toggleBtnText;
        private RectTransform? _rowsContainerRect;

        // TFT-style bottom pagination arrows (no "1/2" text)
        private GameObject? _pagerRoot;
        private RectTransform? _pagerRect;
        private RectTransform? _prevPageRect;
        private Image? _prevPageBg;
        private TextMeshProUGUI? _prevPageText;
        private RectTransform? _nextPageRect;
        private Image? _nextPageBg;
        private TextMeshProUGUI? _nextPageText;

        private readonly List<RowWidgets> _rows = new();
        private readonly List<AffinityEntry> _allEntries = new();
        private readonly List<AffinityEntry> _visibleEntries = new();

        // Tooltip widgets
        private GameObject? _tooltipRoot;
        private RectTransform? _tooltipRect;
        private Image? _tooltipHex;
        private Image? _tooltipJadeRefraction;
        private RectTransform? _tooltipJadeRefractionRect;
        private Image? _tooltipEmblem;
        private TextMeshProUGUI? _tooltipTitle;
        private TextMeshProUGUI? _tooltipCount;
        private TextMeshProUGUI? _tooltipSummary;
        private GameObject? _tooltipSummaryObj;
        private RectTransform? _tooltipTiersContainer;
        private RectTransform? _tooltipPlantsContainer;
        private GameObject? _tooltipPlantsDivider;

        private bool _isCollapsed;
        private int _currentPage;
        private int _hoveredRowIndex = -1;
        private SynergyType _tooltipShownType = SynergyType.None;
        private int _tooltipShownCount = -1;
        private int _tooltipShownUnlocked = -1;
        private string _tooltipShownName = "";
        private string _lastVanillaText = "";
        private float _periodicRefreshTimer;
        private TravelSynergyMenu? _openSynergyMenu;

        internal bool IsAlive => _vanillaDisplay != null && _overlayCanvasObj != null && _hudRoot != null;

        internal void TrackOpenSynergyMenu(TravelSynergyMenu? menu)
        {
            _openSynergyMenu = menu;
            if (menu != null) HideTooltip();
        }

        private bool IsTravelSynergyMenuOpen =>
            _openSynergyMenu != null && _openSynergyMenu.gameObject != null && _openSynergyMenu.gameObject.activeInHierarchy;

        private int PageSize => Math.Max(1, AffinityHudMod.MaxVisibleRows);

        private int TotalPages => _allEntries.Count == 0 ? 1 : (_allEntries.Count + PageSize - 1) / PageSize;

        internal void Attach(SynergyDisplay display)
        {
            if (display == null) return;

            if (_vanillaDisplay != null && _vanillaDisplay.GetInstanceID() == display.GetInstanceID() && IsAlive)
            {
                HideVanillaVisuals(display);
                Refresh(display.text != null ? display.text.text : _lastVanillaText);
                return;
            }

            Dispose();

            _vanillaDisplay = display;
            _fontAsset = display.text != null ? display.text.font : null;
            _isCollapsed = AffinityHudMod.StartCollapsed;
            _currentPage = 0;
            _openSynergyMenu = null;

            ProceduralSprites.EnsureInitialized();
            HideVanillaVisuals(display);
            BuildOverlayCanvas();
            BuildHudHierarchy();
            BuildTooltipHierarchy();

            Refresh(display.text != null ? display.text.text : "");
        }

        internal void OnVanillaTextUpdated(SynergyDisplay display)
        {
            if (display == null) return;
            if (!IsAlive || _vanillaDisplay == null || _vanillaDisplay.GetInstanceID() != display.GetInstanceID())
            {
                Attach(display);
                return;
            }

            HideVanillaVisuals(display);
            string raw = display.text != null ? (display.text.text ?? "") : "";
            _lastVanillaText = raw;
            Refresh(raw);
        }

        internal void Dispose()
        {
            if (_overlayCanvasObj != null)
            {
                try { UnityEngine.Object.Destroy(_overlayCanvasObj); } catch { }
                _overlayCanvasObj = null;
            }

            _overlayCanvas = null;
            _overlayCanvasRect = null;
            _hudRoot = null;
            _tooltipRoot = null;
            _pagerRoot = null;
            _rows.Clear();
            _allEntries.Clear();
            _visibleEntries.Clear();
            _vanillaDisplay = null;
            _hoveredRowIndex = -1;
            _currentPage = 0;
            _tooltipShownType = SynergyType.None;
            _tooltipShownCount = -1;
            _tooltipShownUnlocked = -1;
            _tooltipShownName = "";
            _openSynergyMenu = null;
        }

        internal void Refresh(string? vanillaText = null)
        {
            if (!IsAlive) return;
            if (vanillaText != null) _lastVanillaText = vanillaText;

            _allEntries.Clear();
            _allEntries.AddRange(AffinityDataCollector.Collect(_lastVanillaText));

            bool hasAny = _allEntries.Count > 0;
            if (_hudRoot != null)
                _hudRoot.SetActive(hasAny);

            if (!hasAny)
            {
                _visibleEntries.Clear();
                HideTooltip();
                return;
            }

            int totalPages = TotalPages;
            if (_currentPage >= totalPages) _currentPage = totalPages - 1;
            if (_currentPage < 0) _currentPage = 0;

            SliceCurrentPage();
            EnsureRowPool(_visibleEntries.Count);
            UpdateRowsLayout();

            if (_hoveredRowIndex >= 0 && _hoveredRowIndex < _visibleEntries.Count && !IsTravelSynergyMenuOpen)
                ShowTooltipForRow(_hoveredRowIndex, forceRebuild: false);
            else
                HideTooltip();
        }

        private void SliceCurrentPage()
        {
            _visibleEntries.Clear();
            int start = _currentPage * PageSize;
            int end = Math.Min(_allEntries.Count, start + PageSize);
            for (int i = start; i < end; i++)
                _visibleEntries.Add(_allEntries[i]);
        }

        private void SwitchPage(int delta)
        {
            int total = TotalPages;
            if (total <= 1) return;

            int next = _currentPage + delta;
            if (next < 0) next = total - 1;
            else if (next >= total) next = 0;

            if (next == _currentPage) return;
            _currentPage = next;
            _hoveredRowIndex = -1;
            SliceCurrentPage();
            EnsureRowPool(_visibleEntries.Count);
            UpdateRowsLayout();
            HideTooltip();
        }

        internal void Tick()
        {
            if (_vanillaDisplay == null)
            {
                if (_overlayCanvasObj != null) Dispose();
                return;
            }

            if (!IsAlive) return;

            bool vanillaActive = _vanillaDisplay.gameObject.activeInHierarchy;
            bool menuOpen = IsTravelSynergyMenuOpen;
            if (_overlayCanvasObj != null)
            {
                bool shouldShowOverlay = vanillaActive && !menuOpen;
                if (_overlayCanvasObj.activeSelf != shouldShowOverlay)
                    _overlayCanvasObj.SetActive(shouldShowOverlay);
            }

            if (!vanillaActive || menuOpen)
            {
                HideTooltip();
                return;
            }

            HideVanillaVisuals(_vanillaDisplay);

            _periodicRefreshTimer += Time.unscaledDeltaTime;
            if (_periodicRefreshTimer >= 1.0f)
            {
                _periodicRefreshTimer = 0f;
                Refresh();
            }

            if (_hudRoot == null || !_hudRoot.activeInHierarchy || _visibleEntries.Count == 0)
            {
                HideTooltip();
                return;
            }

            UpdatePrismaticAnimations();
            HandlePointerInteraction();
        }

        // =========================================================================
        // Vanilla Cleanup
        // =========================================================================
        private static void HideVanillaVisuals(SynergyDisplay display)
        {
            try
            {
                if (display.text != null)
                {
                    display.text.enabled = false;
                    display.text.raycastTarget = false;
                }
                if (display.leftButton != null && display.leftButton.activeSelf)
                    display.leftButton.SetActive(false);
                if (display.rightButton != null && display.rightButton.activeSelf)
                    display.rightButton.SetActive(false);

                var img = display.GetComponent<Image>();
                if (img != null) img.enabled = false;

                if (display.content != null)
                {
                    var contentImgs = display.content.GetComponentsInChildren<Image>(true);
                    if (contentImgs != null)
                    {
                        for (int i = 0; i < contentImgs.Length; i++)
                        {
                            if (contentImgs[i] != null)
                                contentImgs[i].enabled = false;
                        }
                    }
                    var contentTexts = display.content.GetComponentsInChildren<TMP_Text>(true);
                    if (contentTexts != null)
                    {
                        for (int i = 0; i < contentTexts.Length; i++)
                        {
                            if (contentTexts[i] != null)
                                contentTexts[i].enabled = false;
                        }
                    }
                }
            }
            catch { }
        }

        // =========================================================================
        // Dedicated ScreenSpaceOverlay Canvas (ALWAYS renders above all plants/flames)
        // =========================================================================
        private void BuildOverlayCanvas()
        {
            _overlayCanvasObj = new GameObject("AffinityHudTFT_OverlayCanvas");

            _overlayCanvas = _overlayCanvasObj.AddComponent<Canvas>();
            _overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _overlayCanvas.sortingOrder = 25000;

            var scaler = _overlayCanvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _overlayCanvasObj.AddComponent<GraphicRaycaster>();
            _overlayCanvasRect = _overlayCanvasObj.GetComponent<RectTransform>();
        }

        // =========================================================================
        // Build Main TFT HUD Hierarchy + Bottom Pagination Arrows
        // =========================================================================
        private void BuildHudHierarchy()
        {
            if (_overlayCanvasObj == null) return;

            _hudRoot = new GameObject("AffinityHudTFT_Root");
            _hudRoot.transform.SetParent(_overlayCanvasObj.transform, false);

            _hudRect = _hudRoot.AddComponent<RectTransform>();
            _hudRect.anchorMin = new Vector2(0f, 1f);
            _hudRect.anchorMax = new Vector2(0f, 1f);
            _hudRect.pivot = new Vector2(0f, 1f);
            _hudRect.anchoredPosition = new Vector2(AffinityHudMod.OffsetX, AffinityHudMod.OffsetY);
            _hudRect.sizeDelta = new Vector2(ExpandedRowWidth + 10f, 760f);
            float s = Mathf.Clamp(AffinityHudMod.HudScale, 0.5f, 2.0f);
            _hudRect.localScale = new Vector3(s, s, 1f);

            // Collapse toggle button (« / »)
            var toggleObj = new GameObject("CollapseToggle");
            toggleObj.transform.SetParent(_hudRoot.transform, false);
            _toggleBtnRect = toggleObj.AddComponent<RectTransform>();
            _toggleBtnRect.anchorMin = new Vector2(0f, 1f);
            _toggleBtnRect.anchorMax = new Vector2(0f, 1f);
            _toggleBtnRect.pivot = new Vector2(0f, 1f);
            _toggleBtnRect.anchoredPosition = new Vector2(7f, 0f);
            _toggleBtnRect.sizeDelta = new Vector2(34f, 26f);

            var toggleBg = toggleObj.AddComponent<Image>();
            toggleBg.sprite = ProceduralSprites.RoundedPillSprite;
            toggleBg.type = Image.Type.Sliced;
            toggleBg.color = new Color(0.055f, 0.082f, 0.110f, 0.88f);
            toggleBg.raycastTarget = true;

            var toggleBorderObj = new GameObject("Border");
            toggleBorderObj.transform.SetParent(toggleObj.transform, false);
            StretchFull(toggleBorderObj.AddComponent<RectTransform>());
            var toggleBorderImg = toggleBorderObj.AddComponent<Image>();
            toggleBorderImg.sprite = ProceduralSprites.RoundedBorderSprite;
            toggleBorderImg.type = Image.Type.Sliced;
            toggleBorderImg.color = new Color(1f, 1f, 1f, 0.24f);
            toggleBorderImg.raycastTarget = false;

            _toggleBtnText = CreateText(toggleObj.transform, "Arrow", "«", 16f, FontStyles.Bold,
                new Color(1f, 1f, 1f, 0.92f), TextAlignmentOptions.Center);
            StretchFull(_toggleBtnText.rectTransform);

            // Rows container below toggle button
            var rowsObj = new GameObject("RowsContainer");
            rowsObj.transform.SetParent(_hudRoot.transform, false);
            _rowsContainerRect = rowsObj.AddComponent<RectTransform>();
            _rowsContainerRect.anchorMin = new Vector2(0f, 1f);
            _rowsContainerRect.anchorMax = new Vector2(0f, 1f);
            _rowsContainerRect.pivot = new Vector2(0f, 1f);
            _rowsContainerRect.anchoredPosition = new Vector2(0f, -ToggleRowOffset);
            _rowsContainerRect.sizeDelta = new Vector2(ExpandedRowWidth + 10f, 660f);

            // TFT-style bottom pagination arrows (‹ and ›, no "1/2" text)
            _pagerRoot = new GameObject("PagerBar");
            _pagerRoot.transform.SetParent(_hudRoot.transform, false);
            _pagerRect = _pagerRoot.AddComponent<RectTransform>();
            _pagerRect.anchorMin = new Vector2(0f, 1f);
            _pagerRect.anchorMax = new Vector2(0f, 1f);
            _pagerRect.pivot = new Vector2(0f, 1f);
            _pagerRect.sizeDelta = new Vector2(ExpandedRowWidth, 30f);

            (_prevPageRect, _prevPageBg, _prevPageText) = CreatePagerArrowButton(_pagerRoot.transform, "PrevPage", "‹");
            (_nextPageRect, _nextPageBg, _nextPageText) = CreatePagerArrowButton(_pagerRoot.transform, "NextPage", "›");

            _pagerRoot.SetActive(false);
        }

        private (RectTransform Rect, Image Bg, TextMeshProUGUI Label) CreatePagerArrowButton(Transform parent, string name, string arrow)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(46f, 28f);

            var bg = obj.AddComponent<Image>();
            bg.sprite = ProceduralSprites.RoundedPillSprite;
            bg.type = Image.Type.Sliced;
            bg.color = new Color(0.055f, 0.082f, 0.110f, 0.90f);
            bg.raycastTarget = true;

            var borderObj = new GameObject("Border");
            borderObj.transform.SetParent(obj.transform, false);
            StretchFull(borderObj.AddComponent<RectTransform>());
            var borderImg = borderObj.AddComponent<Image>();
            borderImg.sprite = ProceduralSprites.RoundedBorderSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = new Color(1f, 1f, 1f, 0.24f);
            borderImg.raycastTarget = false;

            var txt = CreateText(obj.transform, "Arrow", arrow, 20f, FontStyles.Bold,
                Color.white, TextAlignmentOptions.Center);
            StretchFull(txt.rectTransform);

            return (rect, bg, txt);
        }

        private void EnsureRowPool(int count)
        {
            if (_rowsContainerRect == null) return;
            while (_rows.Count < count)
                _rows.Add(CreateRowWidget(_rows.Count));
        }

        private RowWidgets CreateRowWidget(int index)
        {
            var row = new RowWidgets();

            row.Root = new GameObject($"AffinityRow_{index}");
            row.Root.transform.SetParent(_rowsContainerRect!, false);

            row.Rect = row.Root.AddComponent<RectTransform>();
            row.Rect.anchorMin = new Vector2(0f, 1f);
            row.Rect.anchorMax = new Vector2(0f, 1f);
            row.Rect.pivot = new Vector2(0f, 1f);
            row.Rect.sizeDelta = new Vector2(ExpandedRowWidth, ExpandedRowHeight);

            // 1. Obsidian Glass Banner Body (hidden in collapsed pure-hex mode)
            row.BannerObj = new GameObject("BannerBg");
            row.BannerObj.transform.SetParent(row.Root.transform, false);
            var bannerRect = row.BannerObj.AddComponent<RectTransform>();
            bannerRect.anchorMin = new Vector2(0f, 0.5f);
            bannerRect.anchorMax = new Vector2(1f, 0.5f);
            bannerRect.pivot = new Vector2(0f, 0.5f);
            bannerRect.offsetMin = new Vector2(21f, -25.5f);
            bannerRect.offsetMax = new Vector2(0f, 25.5f);

            row.BannerBg = row.BannerObj.AddComponent<Image>();
            row.BannerBg.sprite = ProceduralSprites.ObsidianBannerSprite;
            row.BannerBg.type = Image.Type.Sliced;
            row.BannerBg.color = Color.white;
            row.BannerBg.raycastTarget = true;

            row.BannerObj.AddComponent<RectMask2D>();

            var rimObj = new GameObject("TierRim");
            rimObj.transform.SetParent(row.BannerObj.transform, false);
            StretchFull(rimObj.AddComponent<RectTransform>());
            row.TierRim = rimObj.AddComponent<Image>();
            row.TierRim.sprite = ProceduralSprites.RoundedBorderSprite;
            row.TierRim.type = Image.Type.Sliced;
            row.TierRim.color = Color.clear;
            row.TierRim.raycastTarget = false;

            var shimmerObj = new GameObject("Shimmer");
            shimmerObj.transform.SetParent(row.BannerObj.transform, false);
            row.ShimmerRect = shimmerObj.AddComponent<RectTransform>();
            row.ShimmerRect.anchorMin = new Vector2(0f, 0f);
            row.ShimmerRect.anchorMax = new Vector2(0f, 1f);
            row.ShimmerRect.pivot = new Vector2(0.5f, 0.5f);
            row.ShimmerRect.sizeDelta = new Vector2(94f, 0f);
            row.ShimmerOverlay = shimmerObj.AddComponent<Image>();
            row.ShimmerOverlay.sprite = ProceduralSprites.ShimmerSprite;
            row.ShimmerOverlay.color = new Color(1f, 1f, 1f, 0.85f);
            row.ShimmerOverlay.raycastTarget = false;
            shimmerObj.SetActive(false);

            // 1b. Imperial Jade drifting crystal motes (inside BannerObj's RectMask2D)
            for (int m = 0; m < row.JadeBannerMotes.Length; m++)
            {
                var moteObj = new GameObject($"JadeMote_{m}");
                moteObj.transform.SetParent(row.BannerObj.transform, false);
                var mr = moteObj.AddComponent<RectTransform>();
                mr.anchorMin = new Vector2(0f, 0.5f);
                mr.anchorMax = new Vector2(0f, 0.5f);
                mr.pivot = new Vector2(0.5f, 0.5f);
                float sz = (m % 2 == 0) ? 11f : 9f;
                mr.sizeDelta = new Vector2(sz, sz);
                var mi = moteObj.AddComponent<Image>();
                mi.sprite = ProceduralSprites.CrystalStarSprite;
                mi.color = (m % 2 == 0)
                    ? new Color(0.655f, 0.953f, 0.816f, 0.85f)
                    : new Color(0.996f, 0.941f, 0.541f, 0.80f);
                mi.raycastTarget = false;
                moteObj.SetActive(false);
                row.JadeBannerMotes[m] = mi;
                row.JadeBannerMoteRects[m] = mr;
            }

            // 2. Count Pill (Expanded mode)
            row.CountPillObj = new GameObject("CountPill");
            row.CountPillObj.transform.SetParent(row.Root.transform, false);
            var pillRect = row.CountPillObj.AddComponent<RectTransform>();
            pillRect.anchorMin = new Vector2(0f, 0.5f);
            pillRect.anchorMax = new Vector2(0f, 0.5f);
            pillRect.pivot = new Vector2(0f, 0.5f);
            pillRect.anchoredPosition = new Vector2(54f, 0f);
            pillRect.sizeDelta = new Vector2(36f, 36f);

            row.CountPillBg = row.CountPillObj.AddComponent<Image>();
            row.CountPillBg.sprite = ProceduralSprites.RoundedPillSprite;
            row.CountPillBg.type = Image.Type.Sliced;
            row.CountPillBg.raycastTarget = false;

            row.CountText = CreateText(row.CountPillObj.transform, "CountText", "0", 18f, FontStyles.Bold,
                Color.white, TextAlignmentOptions.Center);
            StretchFull(row.CountText.rectTransform);

            // 3. Name + Thresholds column (Expanded mode)
            row.TextColumnObj = new GameObject("TextColumn");
            row.TextColumnObj.transform.SetParent(row.Root.transform, false);
            var textColRect = row.TextColumnObj.AddComponent<RectTransform>();
            textColRect.anchorMin = new Vector2(0f, 0.5f);
            textColRect.anchorMax = new Vector2(1f, 0.5f);
            textColRect.pivot = new Vector2(0f, 0.5f);
            textColRect.offsetMin = new Vector2(99f, -23f);
            textColRect.offsetMax = new Vector2(-12f, 23f);

            row.NameText = CreateText(row.TextColumnObj.transform, "Name", "", 16f, FontStyles.Bold,
                Color.white, TextAlignmentOptions.MidlineLeft);
            row.NameText.enableWordWrapping = false;
            row.NameText.overflowMode = TextOverflowModes.Ellipsis;
            var nameRect = row.NameText.rectTransform;
            nameRect.anchorMin = new Vector2(0f, 0.48f);
            nameRect.anchorMax = new Vector2(1f, 1f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;

            row.ThresholdsText = CreateText(row.TextColumnObj.transform, "Thresholds", "", 13.5f, FontStyles.Normal,
                new Color(1f, 1f, 1f, 0.72f), TextAlignmentOptions.MidlineLeft);
            row.ThresholdsText.enableWordWrapping = false;
            row.ThresholdsText.overflowMode = TextOverflowModes.Ellipsis;
            row.ThresholdsText.richText = true;
            var threshRect = row.ThresholdsText.rectTransform;
            threshRect.anchorMin = new Vector2(0f, 0f);
            threshRect.anchorMax = new Vector2(1f, 0.50f);
            threshRect.offsetMin = Vector2.zero;
            threshRect.offsetMax = Vector2.zero;

            // 4. Overlapping TFT Hexagon Badge
            var hexObj = new GameObject("HexBadge");
            hexObj.transform.SetParent(row.Root.transform, false);
            var hexRect = hexObj.AddComponent<RectTransform>();
            hexRect.anchorMin = new Vector2(0f, 0.5f);
            hexRect.anchorMax = new Vector2(0f, 0.5f);
            hexRect.pivot = new Vector2(0.5f, 0.5f);
            hexRect.anchoredPosition = new Vector2(26f, 0f);
            hexRect.sizeDelta = new Vector2(54f, 54f);

            row.HexImage = hexObj.AddComponent<Image>();
            row.HexImage.preserveAspect = true;
            row.HexImage.raycastTarget = true;

            // Rotating glassy crystal refraction layer (renders OVER HexImage, UNDER dark engraved EmblemImage)
            var refrObj = new GameObject("JadeRefraction");
            refrObj.transform.SetParent(hexObj.transform, false);
            row.JadeRefractionRect = refrObj.AddComponent<RectTransform>();
            row.JadeRefractionRect.anchorMin = new Vector2(0.5f, 0.5f);
            row.JadeRefractionRect.anchorMax = new Vector2(0.5f, 0.5f);
            row.JadeRefractionRect.pivot = new Vector2(0.5f, 0.5f);
            row.JadeRefractionRect.sizeDelta = new Vector2(54f, 54f);
            row.JadeRefraction = refrObj.AddComponent<Image>();
            row.JadeRefraction.sprite = ProceduralSprites.JadeRefractionSprite;
            row.JadeRefraction.preserveAspect = true;
            row.JadeRefraction.raycastTarget = false;
            refrObj.SetActive(false);

            var emblemObj = new GameObject("Emblem");
            emblemObj.transform.SetParent(hexObj.transform, false);
            var embRect = emblemObj.AddComponent<RectTransform>();
            embRect.anchorMin = new Vector2(0.5f, 0.5f);
            embRect.anchorMax = new Vector2(0.5f, 0.5f);
            embRect.pivot = new Vector2(0.5f, 0.5f);
            embRect.sizeDelta = new Vector2(34f, 34f);

            row.EmblemImage = emblemObj.AddComponent<Image>();
            row.EmblemImage.preserveAspect = true;
            row.EmblemImage.raycastTarget = false;

            // 3 alternating corner crystal sparkles on Imperial Jade hex
            for (int k = 0; k < row.JadeCornerStars.Length; k++)
            {
                var starObj = new GameObject($"JadeStar_{k}");
                starObj.transform.SetParent(hexObj.transform, false);
                var sr = starObj.AddComponent<RectTransform>();
                sr.anchorMin = new Vector2(0.5f, 0.5f);
                sr.anchorMax = new Vector2(0.5f, 0.5f);
                sr.pivot = new Vector2(0.5f, 0.5f);
                sr.sizeDelta = new Vector2(13f, 13f);
                var si = starObj.AddComponent<Image>();
                si.sprite = ProceduralSprites.CrystalStarSprite;
                si.color = (k % 2 == 0)
                    ? new Color(0.925f, 0.992f, 0.961f, 0.95f)
                    : new Color(0.996f, 0.941f, 0.541f, 0.92f);
                si.raycastTarget = false;
                starObj.SetActive(false);
                row.JadeCornerStars[k] = si;
                row.JadeCornerStarRects[k] = sr;
            }

            return row;
        }

        private void UpdateRowsLayout()
        {
            if (_toggleBtnText != null)
                _toggleBtnText.text = _isCollapsed ? "»" : "«";

            float rowHeight = _isCollapsed ? CollapsedRowHeight : ExpandedRowHeight;
            float rowWidth = _isCollapsed ? CollapsedRowWidth : ExpandedRowWidth;
            float spacing = _isCollapsed ? CollapsedRowSpacing : ExpandedRowSpacing;

            for (int i = 0; i < _rows.Count; i++)
            {
                var row = _rows[i];
                if (i >= _visibleEntries.Count)
                {
                    row.Root.SetActive(false);
                    row.BoundEntry = null;
                    continue;
                }

                var entry = _visibleEntries[i];
                row.BoundEntry = entry;
                row.Root.SetActive(true);

                row.Rect.anchoredPosition = new Vector2(0f, -i * (rowHeight + spacing));
                row.Rect.sizeDelta = new Vector2(rowWidth, rowHeight);

                bool isInactive = entry.VisualTier == AffinityVisualTier.Inactive;
                bool isDiamond = entry.VisualTier == AffinityVisualTier.Diamond;
                bool isImperialJade = entry.VisualTier == AffinityVisualTier.ImperialJade;
                bool isHovered = i == _hoveredRowIndex;
                bool animOn = AffinityHudMod.PrismaticAnimation;

                var hexRect = row.HexImage.rectTransform;
                float hexDim = _isCollapsed ? 46f : 54f;
                hexRect.sizeDelta = new Vector2(hexDim, hexDim);
                hexRect.anchoredPosition = _isCollapsed ? new Vector2(24f, 0f) : new Vector2(26f, 0f);
                row.JadeRefractionRect.sizeDelta = new Vector2(hexDim, hexDim);
                row.EmblemImage.rectTransform.sizeDelta = _isCollapsed ? new Vector2(29f, 29f) : new Vector2(34f, 34f);

                // Position 3 alternating corner sparkles at exact pointy-top hex vertices (top, bottom-right, bottom-left)
                float starOrbitR = hexDim * 0.42f;
                row.JadeCornerStarRects[0].anchoredPosition = new Vector2(0f, starOrbitR);
                row.JadeCornerStarRects[1].anchoredPosition = new Vector2(starOrbitR * 0.866f, -starOrbitR * 0.5f);
                row.JadeCornerStarRects[2].anchoredPosition = new Vector2(-starOrbitR * 0.866f, -starOrbitR * 0.5f);

                // Pure hexagon only in collapsed mode — hide banner, count pill & text completely
                row.BannerObj.SetActive(!_isCollapsed);
                row.CountPillObj.SetActive(!_isCollapsed);
                row.TextColumnObj.SetActive(!_isCollapsed);

                row.HexImage.sprite = ProceduralSprites.GetHexSprite(entry.VisualTier);
                row.HexImage.color = isInactive ? new Color(1f, 1f, 1f, 0.80f) : Color.white;
                row.HexImage.rectTransform.localScale = (_isCollapsed && isHovered)
                    ? new Vector3(1.08f, 1.08f, 1f)
                    : Vector3.one;

                row.JadeRefraction.gameObject.SetActive(isImperialJade && animOn);
                for (int k = 0; k < row.JadeCornerStars.Length; k++)
                    row.JadeCornerStars[k].gameObject.SetActive(isImperialJade && animOn);

                row.EmblemImage.sprite = ProceduralSprites.GetEmblemSprite((int)entry.Type);
                row.EmblemImage.color = ProceduralSprites.GetEmblemTint(entry.VisualTier);

                if (!_isCollapsed)
                {
                    if (isImperialJade)
                    {
                        row.BannerBg.sprite = isHovered
                            ? ProceduralSprites.JadeBannerHoverSprite
                            : ProceduralSprites.JadeBannerSprite;
                    }
                    else
                    {
                        row.BannerBg.sprite = isHovered
                            ? ProceduralSprites.ObsidianBannerHoverSprite
                            : ProceduralSprites.ObsidianBannerSprite;
                    }
                    row.BannerBg.color = isInactive ? new Color(1f, 1f, 1f, 0.72f) : Color.white;

                    row.TierRim.color = isInactive
                        ? Color.clear
                        : ProceduralSprites.GetTierBorderColor(entry.VisualTier);

                    row.ShimmerOverlay.gameObject.SetActive(isDiamond && animOn);
                    for (int m = 0; m < row.JadeBannerMotes.Length; m++)
                        row.JadeBannerMotes[m].gameObject.SetActive(isImperialJade && animOn);

                    row.CountPillBg.color = ProceduralSprites.GetTierCountBgColor(entry.VisualTier);
                    row.CountText.text = entry.ActiveCount.ToString();
                    row.CountText.color = ProceduralSprites.GetTierCountTextColor(entry.VisualTier);

                    row.NameText.text = entry.DisplayName;
                    row.NameText.color = isInactive
                        ? new Color(0.75f, 0.80f, 0.86f, 0.85f)
                        : (isImperialJade ? new Color(0.925f, 0.992f, 0.961f, 1f) : Color.white);

                    row.ThresholdsText.text = FormatThresholdsRichText(entry);
                }
            }

            UpdatePagerLayout(rowHeight, spacing);
        }

        private void UpdatePagerLayout(float rowHeight, float spacing)
        {
            if (_pagerRoot == null || _pagerRect == null) return;

            int totalPages = TotalPages;
            bool showPager = totalPages > 1;
            _pagerRoot.SetActive(showPager);
            if (!showPager) return;

            float yBelowRows = -ToggleRowOffset - (_visibleEntries.Count * (rowHeight + spacing)) - 4f;
            _pagerRect.anchoredPosition = new Vector2(0f, yBelowRows);

            bool hasPrev = _currentPage > 0;
            bool hasNext = _currentPage < totalPages - 1;

            if (_isCollapsed)
            {
                // Compact side-by-side ‹ › right under the 48px hex column
                _pagerRect.sizeDelta = new Vector2(54f, 26f);
                if (_prevPageRect != null)
                {
                    _prevPageRect.anchoredPosition = new Vector2(0f, 0f);
                    _prevPageRect.sizeDelta = new Vector2(24f, 26f);
                }
                if (_nextPageRect != null)
                {
                    _nextPageRect.anchoredPosition = new Vector2(27f, 0f);
                    _nextPageRect.sizeDelta = new Vector2(24f, 26f);
                }
                if (_prevPageText != null) _prevPageText.fontSize = 17f;
                if (_nextPageText != null) _nextPageText.fontSize = 17f;
            }
            else
            {
                // Sleek centered TFT arrow pair under expanded rows
                _pagerRect.sizeDelta = new Vector2(ExpandedRowWidth, 28f);
                float btnW = 54f;
                float gap = 8f;
                float startX = 21f + (ExpandedRowWidth - 21f - (btnW * 2f + gap)) * 0.5f;
                if (_prevPageRect != null)
                {
                    _prevPageRect.anchoredPosition = new Vector2(startX, 0f);
                    _prevPageRect.sizeDelta = new Vector2(btnW, 28f);
                }
                if (_nextPageRect != null)
                {
                    _nextPageRect.anchoredPosition = new Vector2(startX + btnW + gap, 0f);
                    _nextPageRect.sizeDelta = new Vector2(btnW, 28f);
                }
                if (_prevPageText != null) _prevPageText.fontSize = 20f;
                if (_nextPageText != null) _nextPageText.fontSize = 20f;
            }

            if (_prevPageText != null)
                _prevPageText.color = hasPrev ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            if (_nextPageText != null)
                _nextPageText.color = hasNext ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            if (_prevPageBg != null)
                _prevPageBg.color = hasPrev ? new Color(0.075f, 0.110f, 0.148f, 0.92f) : new Color(0.045f, 0.065f, 0.088f, 0.72f);
            if (_nextPageBg != null)
                _nextPageBg.color = hasNext ? new Color(0.075f, 0.110f, 0.148f, 0.92f) : new Color(0.045f, 0.065f, 0.088f, 0.72f);
        }

        private static string FormatThresholdsRichText(AffinityEntry entry)
        {
            if (entry.Levels.Count == 0) return "";
            var sb = new StringBuilder(64);
            for (int i = 0; i < entry.Levels.Count; i++)
            {
                int val = entry.Levels[i].Threshold;
                bool isJadeStep = AffinityDataCollector.IsImperialJadeThreshold(entry.Type, val);
                if (i == entry.ActiveLevelIndex)
                    sb.Append(isJadeStep ? "<b><color=#6EE7B7>" : "<b><color=#FFFFFF>").Append(val).Append("</color></b>");
                else if (i < entry.ActiveLevelIndex)
                    sb.Append("<color=#9FB0BF>").Append(val).Append("</color>");
                else
                    sb.Append(isJadeStep ? "<color=#3D8C72>" : "<color=#627280>").Append(val).Append("</color>");

                if (i < entry.Levels.Count - 1)
                    sb.Append("<color=#4E5D6B> › </color>");
            }
            return sb.ToString();
        }

        // =========================================================================
        // Build Floating Hover Tooltip Hierarchy (Larger, crisp, easy-to-read text)
        // =========================================================================
        private void BuildTooltipHierarchy()
        {
            if (_hudRoot == null) return;

            _tooltipRoot = new GameObject("AffinityHudTFT_Tooltip");
            _tooltipRoot.transform.SetParent(_hudRoot.transform, false);

            var tipCanvas = _tooltipRoot.AddComponent<Canvas>();
            tipCanvas.overrideSorting = true;
            tipCanvas.sortingOrder = 26000;

            var cg = _tooltipRoot.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;

            _tooltipRect = _tooltipRoot.GetComponent<RectTransform>();
            _tooltipRect.anchorMin = new Vector2(0f, 1f);
            _tooltipRect.anchorMax = new Vector2(0f, 1f);
            _tooltipRect.pivot = new Vector2(0f, 1f);
            _tooltipRect.sizeDelta = new Vector2(TooltipWidth, 260f);

            var bg = _tooltipRoot.AddComponent<Image>();
            bg.sprite = ProceduralSprites.TooltipBgSprite;
            bg.type = Image.Type.Sliced;
            bg.color = Color.white;
            bg.raycastTarget = false;

            var vlg = _tooltipRoot.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(18, 18, 16, 16);
            vlg.spacing = 11f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = _tooltipRoot.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // 1. Header Row: [Hex 54x54] [Title + "2/8"]
            var headerObj = new GameObject("Header");
            headerObj.transform.SetParent(_tooltipRoot.transform, false);
            var headerHlg = headerObj.AddComponent<HorizontalLayoutGroup>();
            headerHlg.spacing = 13f;
            headerHlg.childAlignment = TextAnchor.MiddleLeft;
            headerHlg.childControlWidth = true;
            headerHlg.childControlHeight = true;
            headerHlg.childForceExpandWidth = false;
            headerHlg.childForceExpandHeight = false;

            var hexHolder = new GameObject("HeaderHex");
            hexHolder.transform.SetParent(headerObj.transform, false);
            var hexLe = hexHolder.AddComponent<LayoutElement>();
            hexLe.minWidth = 54f;
            hexLe.preferredWidth = 54f;
            hexLe.minHeight = 54f;
            hexLe.preferredHeight = 54f;

            _tooltipHex = hexHolder.AddComponent<Image>();
            _tooltipHex.preserveAspect = true;
            _tooltipHex.raycastTarget = false;

            var tipRefrObj = new GameObject("HeaderJadeRefraction");
            tipRefrObj.transform.SetParent(hexHolder.transform, false);
            _tooltipJadeRefractionRect = tipRefrObj.AddComponent<RectTransform>();
            _tooltipJadeRefractionRect.anchorMin = new Vector2(0.5f, 0.5f);
            _tooltipJadeRefractionRect.anchorMax = new Vector2(0.5f, 0.5f);
            _tooltipJadeRefractionRect.sizeDelta = new Vector2(54f, 54f);
            _tooltipJadeRefraction = tipRefrObj.AddComponent<Image>();
            _tooltipJadeRefraction.sprite = ProceduralSprites.JadeRefractionSprite;
            _tooltipJadeRefraction.preserveAspect = true;
            _tooltipJadeRefraction.raycastTarget = false;
            tipRefrObj.SetActive(false);

            var embObj = new GameObject("HeaderEmblem");
            embObj.transform.SetParent(hexHolder.transform, false);
            var embRect = embObj.AddComponent<RectTransform>();
            embRect.anchorMin = new Vector2(0.5f, 0.5f);
            embRect.anchorMax = new Vector2(0.5f, 0.5f);
            embRect.sizeDelta = new Vector2(34f, 34f);
            _tooltipEmblem = embObj.AddComponent<Image>();
            _tooltipEmblem.preserveAspect = true;
            _tooltipEmblem.raycastTarget = false;

            var titleCol = new GameObject("TitleCol");
            titleCol.transform.SetParent(headerObj.transform, false);
            var titleColLe = titleCol.AddComponent<LayoutElement>();
            titleColLe.flexibleWidth = 1f;
            var titleVlg = titleCol.AddComponent<VerticalLayoutGroup>();
            titleVlg.spacing = 2f;
            titleVlg.childControlWidth = true;
            titleVlg.childControlHeight = true;
            titleVlg.childForceExpandWidth = true;
            titleVlg.childForceExpandHeight = false;

            _tooltipTitle = CreateText(titleCol.transform, "Title", "", 23f, FontStyles.Bold,
                Color.white, TextAlignmentOptions.MidlineLeft);
            _tooltipTitle.enableWordWrapping = false;
            _tooltipTitle.overflowMode = TextOverflowModes.Ellipsis;

            _tooltipCount = CreateText(titleCol.transform, "Count", "", 16.5f, FontStyles.Bold,
                new Color(0.84f, 0.90f, 0.95f, 0.92f), TextAlignmentOptions.MidlineLeft);
            _tooltipCount.enableWordWrapping = false;

            // Divider 1
            CreateDivider(_tooltipRoot.transform);

            // 2. Affinity Summary (larger, bright & effortless to read)
            _tooltipSummaryObj = new GameObject("Summary");
            _tooltipSummaryObj.transform.SetParent(_tooltipRoot.transform, false);
            _tooltipSummary = _tooltipSummaryObj.AddComponent<TextMeshProUGUI>();
            if (_fontAsset != null) _tooltipSummary.font = _fontAsset;
            _tooltipSummary.fontSize = 18f;
            _tooltipSummary.lineSpacing = 4f;
            _tooltipSummary.fontStyle = FontStyles.Normal;
            _tooltipSummary.color = new Color(0.94f, 0.97f, 1.00f, 0.98f);
            _tooltipSummary.alignment = TextAlignmentOptions.TopLeft;
            _tooltipSummary.enableWordWrapping = true;
            _tooltipSummary.richText = true;
            _tooltipSummary.raycastTarget = false;
            _tooltipSummaryObj.SetActive(false);

            // 3. Thresholds List Container
            var tiersObj = new GameObject("TiersContainer");
            tiersObj.transform.SetParent(_tooltipRoot.transform, false);
            _tooltipTiersContainer = tiersObj.AddComponent<RectTransform>();
            var tiersVlg = tiersObj.AddComponent<VerticalLayoutGroup>();
            tiersVlg.spacing = 6f;
            tiersVlg.childControlWidth = true;
            tiersVlg.childControlHeight = true;
            tiersVlg.childForceExpandWidth = true;
            tiersVlg.childForceExpandHeight = false;

            // Divider 2
            _tooltipPlantsDivider = CreateDivider(_tooltipRoot.transform);

            // 4. Mini Plant Icons Wrap Grid (7 columns x 52px)
            var plantsObj = new GameObject("PlantsGrid");
            plantsObj.transform.SetParent(_tooltipRoot.transform, false);
            _tooltipPlantsContainer = plantsObj.AddComponent<RectTransform>();
            var grid = plantsObj.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(52f, 52f);
            grid.spacing = new Vector2(8f, 8f);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 7;

            _tooltipRoot.SetActive(false);
        }

        private void ShowTooltipForRow(int rowIndex, bool forceRebuild = false)
        {
            if (_tooltipRoot == null || _tooltipRect == null || rowIndex < 0 || rowIndex >= _visibleEntries.Count)
            {
                HideTooltip();
                return;
            }

            var entry = _visibleEntries[rowIndex];
            bool needsRebuild = forceRebuild
                || _tooltipShownType != entry.Type
                || _tooltipShownCount != entry.ActiveCount
                || _tooltipShownUnlocked != entry.UnlockedPlants.Count
                || _tooltipShownName != entry.DisplayName
                || !_tooltipRoot.activeSelf;

            if (needsRebuild)
            {
                _tooltipShownType = entry.Type;
                _tooltipShownCount = entry.ActiveCount;
                _tooltipShownUnlocked = entry.UnlockedPlants.Count;
                _tooltipShownName = entry.DisplayName;
                PopulateTooltip(entry);
                _tooltipRoot.SetActive(true);
                Canvas.ForceUpdateCanvases();
                if (_tooltipTiersContainer != null)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_tooltipTiersContainer);
                if (_tooltipPlantsContainer != null)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_tooltipPlantsContainer);
                LayoutRebuilder.ForceRebuildLayoutImmediate(_tooltipRect);
            }

            PositionTooltipBesideRow(rowIndex);
        }

        private void PopulateTooltip(AffinityEntry entry)
        {
            bool isJade = entry.VisualTier == AffinityVisualTier.ImperialJade;
            if (_tooltipHex != null)
            {
                _tooltipHex.sprite = ProceduralSprites.GetHexSprite(entry.VisualTier);
                _tooltipHex.color = Color.white;
            }
            if (_tooltipJadeRefraction != null)
                _tooltipJadeRefraction.gameObject.SetActive(isJade && AffinityHudMod.PrismaticAnimation);
            if (_tooltipEmblem != null)
            {
                _tooltipEmblem.sprite = ProceduralSprites.GetEmblemSprite((int)entry.Type);
                _tooltipEmblem.color = ProceduralSprites.GetEmblemTint(entry.VisualTier);
            }
            if (_tooltipTitle != null)
                _tooltipTitle.text = entry.DisplayName;
            if (_tooltipCount != null)
                _tooltipCount.text = $"{entry.ActiveCount}/{entry.MaxCount}";

            bool hasSummary = !string.IsNullOrWhiteSpace(entry.SummaryDescription);
            if (_tooltipSummaryObj != null && _tooltipSummary != null)
            {
                _tooltipSummaryObj.SetActive(hasSummary);
                if (hasSummary)
                    _tooltipSummary.text = entry.SummaryDescription;
            }

            if (_tooltipTiersContainer != null)
            {
                ClearChildren(_tooltipTiersContainer);

                for (int i = 0; i < entry.Levels.Count; i++)
                {
                    var lv = entry.Levels[i];
                    bool isCurrent = i == entry.ActiveLevelIndex;
                    var lvTier = AffinityDataCollector.MapLevelToVisualTier(entry.Type, i, entry.Levels);

                    var itemObj = new GameObject($"Tier_{lv.Threshold}");
                    itemObj.transform.SetParent(_tooltipTiersContainer, false);

                    var itemBg = itemObj.AddComponent<Image>();
                    itemBg.sprite = ProceduralSprites.RoundedPillSprite;
                    itemBg.type = Image.Type.Sliced;
                    itemBg.color = isCurrent
                        ? new Color(1f, 1f, 1f, 0.15f)
                        : new Color(1f, 1f, 1f, 0.0f);
                    itemBg.raycastTarget = false;

                    var hlg = itemObj.AddComponent<HorizontalLayoutGroup>();
                    hlg.padding = new RectOffset(8, 8, 6, 6);
                    hlg.spacing = 10f;
                    hlg.childAlignment = TextAnchor.MiddleLeft;
                    hlg.childControlWidth = true;
                    hlg.childControlHeight = true;
                    hlg.childForceExpandWidth = false;
                    hlg.childForceExpandHeight = false;

                    var badgeObj = new GameObject("Badge");
                    badgeObj.transform.SetParent(itemObj.transform, false);
                    var badgeLe = badgeObj.AddComponent<LayoutElement>();
                    badgeLe.minWidth = 48f;
                    badgeLe.preferredWidth = 48f;
                    badgeLe.minHeight = 28f;
                    badgeLe.preferredHeight = 28f;

                    var badgeImg = badgeObj.AddComponent<Image>();
                    badgeImg.sprite = ProceduralSprites.RoundedPillSprite;
                    badgeImg.type = Image.Type.Sliced;
                    badgeImg.color = ProceduralSprites.GetTierCountBgColor(lvTier);
                    badgeImg.raycastTarget = false;

                    var badgeText = CreateText(badgeObj.transform, "Num", $"({lv.Threshold})", 15.5f, FontStyles.Bold,
                        ProceduralSprites.GetTierCountTextColor(lvTier), TextAlignmentOptions.Center);
                    StretchFull(badgeText.rectTransform);

                    string tierDesc = string.IsNullOrEmpty(lv.DisplayDescription) ? "-" : lv.DisplayDescription;
                    var descText = CreateText(itemObj.transform, "Desc",
                        tierDesc,
                        18f,
                        isCurrent ? FontStyles.Bold : FontStyles.Normal,
                        isCurrent ? Color.white : new Color(0.84f, 0.90f, 0.95f, 0.90f),
                        TextAlignmentOptions.MidlineLeft);
                    descText.lineSpacing = 4f;
                    descText.enableWordWrapping = true;
                    descText.richText = true;
                    var descLe = descText.gameObject.AddComponent<LayoutElement>();
                    descLe.flexibleWidth = 1f;
                }
            }

            if (_tooltipPlantsContainer != null)
            {
                ClearChildren(_tooltipPlantsContainer);

                int totalIcons = entry.UnlockedPlants.Count + entry.LockedPlants.Count;
                bool showPlants = AffinityHudMod.ShowPlantIconsInTooltip && totalIcons > 0;

                if (_tooltipPlantsDivider != null)
                    _tooltipPlantsDivider.SetActive(showPlants);
                _tooltipPlantsContainer.gameObject.SetActive(showPlants);

                if (showPlants)
                {
                    foreach (var pt in entry.UnlockedPlants)
                        CreatePlantIconTile(_tooltipPlantsContainer, pt, unlocked: true);

                    foreach (var pt in entry.LockedPlants)
                        CreatePlantIconTile(_tooltipPlantsContainer, pt, unlocked: false);
                }
            }
        }

        private void CreatePlantIconTile(Transform parent, PlantType plantType, bool unlocked)
        {
            var tileObj = new GameObject($"Plant_{(int)plantType}");
            tileObj.transform.SetParent(parent, false);

            var bg = tileObj.AddComponent<Image>();
            bg.sprite = ProceduralSprites.RoundedPillSprite;
            bg.type = Image.Type.Sliced;
            bg.color = unlocked
                ? new Color(0.102f, 0.169f, 0.141f, 0.96f)
                : new Color(0.075f, 0.102f, 0.129f, 0.86f);
            bg.raycastTarget = false;

            var borderObj = new GameObject("Border");
            borderObj.transform.SetParent(tileObj.transform, false);
            StretchFull(borderObj.AddComponent<RectTransform>());
            var borderImg = borderObj.AddComponent<Image>();
            borderImg.sprite = ProceduralSprites.RoundedBorderSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = unlocked
                ? new Color(0.204f, 0.827f, 0.600f, 0.84f)
                : new Color(1f, 1f, 1f, 0.13f);
            borderImg.raycastTarget = false;

            var sprite = PlantSpriteResolver.GetPlantSprite(plantType);
            if (sprite != null)
            {
                var iconObj = new GameObject("Icon");
                iconObj.transform.SetParent(tileObj.transform, false);
                var iconRect = iconObj.AddComponent<RectTransform>();
                iconRect.anchorMin = Vector2.zero;
                iconRect.anchorMax = Vector2.one;
                iconRect.offsetMin = new Vector2(4f, 4f);
                iconRect.offsetMax = new Vector2(-4f, -4f);

                var iconImg = iconObj.AddComponent<Image>();
                iconImg.sprite = sprite;
                iconImg.preserveAspect = true;
                iconImg.color = unlocked
                    ? Color.white
                    : new Color(0.32f, 0.34f, 0.38f, 0.56f);
                iconImg.raycastTarget = false;
            }
            else
            {
                string fallback = "?";
                try
                {
                    string n = Lawnf.GetName(plantType);
                    if (!string.IsNullOrWhiteSpace(n)) fallback = n.Substring(0, 1);
                }
                catch { }
                var lbl = CreateText(tileObj.transform, "Fallback", fallback, 15f, FontStyles.Bold,
                    unlocked ? Color.white : new Color(0.5f, 0.55f, 0.6f, 0.6f), TextAlignmentOptions.Center);
                StretchFull(lbl.rectTransform);
            }

            if (unlocked && ProceduralSprites.CircleDotSprite != null)
            {
                var dotObj = new GameObject("Dot");
                dotObj.transform.SetParent(tileObj.transform, false);
                var dotRect = dotObj.AddComponent<RectTransform>();
                dotRect.anchorMin = new Vector2(1f, 0f);
                dotRect.anchorMax = new Vector2(1f, 0f);
                dotRect.pivot = new Vector2(0.5f, 0.5f);
                dotRect.anchoredPosition = new Vector2(-4f, 4f);
                dotRect.sizeDelta = new Vector2(10f, 10f);

                var dotImg = dotObj.AddComponent<Image>();
                dotImg.sprite = ProceduralSprites.CircleDotSprite;
                dotImg.color = new Color(0.204f, 0.827f, 0.600f, 1f);
                dotImg.raycastTarget = false;
            }
        }

        private void PositionTooltipBesideRow(int rowIndex)
        {
            if (_tooltipRect == null || _hudRect == null || rowIndex < 0 || rowIndex >= _rows.Count) return;

            var row = _rows[rowIndex];
            float rowX = (_isCollapsed ? CollapsedRowWidth : ExpandedRowWidth) + 12f;
            float rowY = -ToggleRowOffset + row.Rect.anchoredPosition.y;

            float tipHeight = _tooltipRect.rect.height;
            if (tipHeight > 10f && _overlayCanvasRect != null)
            {
                float scale = Mathf.Max(0.1f, _hudRect.localScale.y);
                float canvasHeight = _overlayCanvasRect.rect.height;
                float hudTopOffset = -_hudRect.anchoredPosition.y;
                float maxBottomY = -(canvasHeight / scale - hudTopOffset - 18f);
                float proposedBottomY = rowY - tipHeight;
                if (proposedBottomY < maxBottomY)
                {
                    rowY += (maxBottomY - proposedBottomY);
                    if (rowY > 24f) rowY = 24f;
                }
            }

            _tooltipRect.anchoredPosition = new Vector2(rowX, rowY);
        }

        private void HideTooltip()
        {
            if (_tooltipRoot != null && _tooltipRoot.activeSelf)
                _tooltipRoot.SetActive(false);
            _tooltipShownType = SynergyType.None;
            _tooltipShownCount = -1;
            _tooltipShownUnlocked = -1;
            _tooltipShownName = "";
        }

        // =========================================================================
        // Pointer Hover, Click, Pagination & Prismatic Shimmer
        // =========================================================================
        private void HandlePointerInteraction()
        {
            Vector2 mousePos = Input.mousePosition;

            // 1. Collapse toggle button
            bool overToggle = _toggleBtnRect != null &&
                RectTransformUtility.RectangleContainsScreenPoint(_toggleBtnRect, mousePos, null);

            if (overToggle && Input.GetMouseButtonDown(0))
            {
                _isCollapsed = !_isCollapsed;
                _hoveredRowIndex = -1;
                UpdateRowsLayout();
                HideTooltip();
                return;
            }

            // 2. Bottom pagination arrows (‹ / ›)
            bool overPager = false;
            if (_pagerRoot != null && _pagerRoot.activeInHierarchy)
            {
                bool overPrev = _prevPageRect != null &&
                    RectTransformUtility.RectangleContainsScreenPoint(_prevPageRect, mousePos, null);
                bool overNext = _nextPageRect != null &&
                    RectTransformUtility.RectangleContainsScreenPoint(_nextPageRect, mousePos, null);

                overPager = overPrev || overNext;
                if (overPrev && Input.GetMouseButtonDown(0))
                {
                    SwitchPage(-1);
                    return;
                }
                if (overNext && Input.GetMouseButtonDown(0))
                {
                    SwitchPage(1);
                    return;
                }
            }

            // 3. Affinity rows hover / click
            int newHover = -1;
            if (!overToggle && !overPager)
            {
                for (int i = 0; i < _visibleEntries.Count && i < _rows.Count; i++)
                {
                    if (_rows[i].Root.activeInHierarchy &&
                        RectTransformUtility.RectangleContainsScreenPoint(_rows[i].Rect, mousePos, null))
                    {
                        newHover = i;
                        break;
                    }
                }
            }

            if (newHover != _hoveredRowIndex)
            {
                int prev = _hoveredRowIndex;
                _hoveredRowIndex = newHover;

                if (prev >= 0 && prev < _rows.Count && _rows[prev].BoundEntry != null)
                {
                    bool prevJade = _rows[prev].BoundEntry!.VisualTier == AffinityVisualTier.ImperialJade;
                    _rows[prev].BannerBg.sprite = prevJade
                        ? ProceduralSprites.JadeBannerSprite
                        : ProceduralSprites.ObsidianBannerSprite;
                    _rows[prev].HexImage.rectTransform.localScale = Vector3.one;
                }

                if (newHover >= 0 && newHover < _rows.Count && _rows[newHover].BoundEntry != null)
                {
                    if (!_isCollapsed)
                    {
                        bool hovJade = _rows[newHover].BoundEntry!.VisualTier == AffinityVisualTier.ImperialJade;
                        _rows[newHover].BannerBg.sprite = hovJade
                            ? ProceduralSprites.JadeBannerHoverSprite
                            : ProceduralSprites.ObsidianBannerHoverSprite;
                    }
                    else
                        _rows[newHover].HexImage.rectTransform.localScale = new Vector3(1.08f, 1.08f, 1f);

                    ShowTooltipForRow(newHover);
                }
                else
                {
                    HideTooltip();
                }
            }
            else if (newHover >= 0)
            {
                PositionTooltipBesideRow(newHover);

                if (Input.GetMouseButtonDown(0) && _vanillaDisplay != null)
                {
                    try
                    {
                        var ev = new PointerEventData(EventSystem.current);
                        _vanillaDisplay.OnPointerClick(ev);
                    }
                    catch { }
                }
            }
        }

        // Deterministic drift parameters for Imperial Jade Animation #2 (Crystal Refraction & Twinkling Motes)
        private static readonly (float BaseU, float YOffset, float Speed, float Phase)[] JadeMoteSpecs =
        {
            (0.05f,  11f, 0.14f, 0.2f),
            (0.28f, -12f, 0.11f, 1.7f),
            (0.51f,   7f, 0.16f, 3.1f),
            (0.74f,  -9f, 0.12f, 4.5f),
            (0.90f,   2f, 0.15f, 5.3f),
        };

        private void UpdatePrismaticAnimations()
        {
            if (!AffinityHudMod.PrismaticAnimation) return;

            float t = Time.unscaledTime;
            float hue = (t * 0.14f) % 1f;
            Color prismTint = Color.Lerp(Color.white, Color.HSVToRGB(hue, 0.22f, 1f), 0.75f);

            float sweepCycle = (t * 0.45f) % 1.8f;
            float sweepX = Mathf.Lerp(-70f, ExpandedRowWidth + 50f, Mathf.Clamp01(sweepCycle));

            // Imperial Jade Animation #2: Smooth internal crystal refraction rotation + gentle glassy tint
            float jadeAngle = -t * 44f;
            float jadeBreath = 0.5f + 0.5f * Mathf.Sin(t * 2.2f);
            Color jadeHexTint = Color.Lerp(Color.white, new Color(0.86f, 1f, 0.94f, 1f), 0.45f * jadeBreath);
            Color jadeRefrCol = new Color(1f, 1f, 1f, 0.72f + 0.26f * jadeBreath);

            for (int i = 0; i < _visibleEntries.Count && i < _rows.Count; i++)
            {
                var tier = _visibleEntries[i].VisualTier;
                var row = _rows[i];

                if (tier == AffinityVisualTier.Diamond)
                {
                    row.HexImage.color = prismTint;
                    if (!_isCollapsed && row.ShimmerOverlay.gameObject.activeSelf)
                        row.ShimmerRect.anchoredPosition = new Vector2(sweepX, 0f);
                }
                else if (tier == AffinityVisualTier.ImperialJade)
                {
                    row.HexImage.color = jadeHexTint;

                    if (row.JadeRefraction.gameObject.activeSelf)
                    {
                        row.JadeRefractionRect.localEulerAngles = new Vector3(0f, 0f, jadeAngle + i * 25f);
                        row.JadeRefraction.color = jadeRefrCol;
                    }

                    // 3 twinkling crystal stars at alternating hex corners
                    for (int k = 0; k < row.JadeCornerStars.Length; k++)
                    {
                        var star = row.JadeCornerStars[k];
                        if (!star.gameObject.activeSelf) continue;
                        float wave = 0.5f + 0.5f * Mathf.Sin(t * 2.8f + k * 2.1f + i * 0.7f);
                        float tw = wave * wave;
                        Color c = (k % 2 == 0)
                            ? new Color(0.925f, 0.992f, 0.961f, 0.14f + 0.84f * tw)
                            : new Color(0.996f, 0.941f, 0.541f, 0.14f + 0.82f * tw);
                        star.color = c;
                        float sc = 0.55f + 0.58f * tw;
                        row.JadeCornerStarRects[k].localScale = new Vector3(sc, sc, 1f);
                    }

                    // 5 drifting crystal motes gliding smoothly across the HUD banner
                    if (!_isCollapsed)
                    {
                        for (int m = 0; m < row.JadeBannerMotes.Length; m++)
                        {
                            var mote = row.JadeBannerMotes[m];
                            if (!mote.gameObject.activeSelf) continue;
                            var spec = JadeMoteSpecs[m];
                            float u = (spec.BaseU + t * spec.Speed + i * 0.13f) % 1f;
                            float mx = Mathf.Lerp(34f, ExpandedRowWidth - 28f, u);
                            float my = spec.YOffset + Mathf.Sin(t * 2.0f + spec.Phase) * 3.8f;
                            row.JadeBannerMoteRects[m].anchoredPosition = new Vector2(mx, my);

                            float tw = 0.5f + 0.5f * Mathf.Sin(t * 3.2f + spec.Phase);
                            float alpha = (0.20f + 0.72f * (tw * tw)) * Mathf.Sin(u * Mathf.PI);
                            Color mc = (spec.Phase > 3f)
                                ? new Color(0.996f, 0.941f, 0.541f, alpha)
                                : new Color(0.655f, 0.953f, 0.816f, alpha);
                            mote.color = mc;
                            float msc = 0.65f + 0.45f * tw;
                            row.JadeBannerMoteRects[m].localScale = new Vector3(msc, msc, 1f);
                        }
                    }
                }
            }

            if (_tooltipRoot != null && _tooltipRoot.activeSelf && _tooltipHex != null &&
                _hoveredRowIndex >= 0 && _hoveredRowIndex < _visibleEntries.Count)
            {
                var hovTier = _visibleEntries[_hoveredRowIndex].VisualTier;
                if (hovTier == AffinityVisualTier.Diamond)
                {
                    _tooltipHex.color = prismTint;
                }
                else if (hovTier == AffinityVisualTier.ImperialJade)
                {
                    _tooltipHex.color = jadeHexTint;
                    if (_tooltipJadeRefraction != null && _tooltipJadeRefraction.gameObject.activeSelf && _tooltipJadeRefractionRect != null)
                    {
                        _tooltipJadeRefractionRect.localEulerAngles = new Vector3(0f, 0f, jadeAngle);
                        _tooltipJadeRefraction.color = jadeRefrCol;
                    }
                }
            }
        }

        // =========================================================================
        // UI Utility Helpers
        // =========================================================================
        private TextMeshProUGUI CreateText(Transform parent, string name, string content, float fontSize,
            FontStyles style, Color color, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (_fontAsset != null) tmp.font = _fontAsset;
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static GameObject CreateDivider(Transform parent)
        {
            var obj = new GameObject("Divider");
            obj.transform.SetParent(parent, false);
            var le = obj.AddComponent<LayoutElement>();
            le.minHeight = 1f;
            le.preferredHeight = 1f;
            var img = obj.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.14f);
            img.raycastTarget = false;
            return obj;
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void ClearChildren(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var child = t.GetChild(i);
                if (child != null)
                {
                    // Detach & deactivate immediately before Destroy() so LayoutRebuilder on the
                    // same frame never measures old pending-destroy children alongside new ones.
                    child.gameObject.SetActive(false);
                    child.SetParent(null, false);
                    UnityEngine.Object.Destroy(child.gameObject);
                }
            }
        }
    }
}
