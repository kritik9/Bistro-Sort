using System.Collections;
using System.Collections.Generic;
using BistroSort.Audio;
using BistroSort.Core;
using BistroSort.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BistroSort.UI
{
    public sealed class BistroGameController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private const float BaseWidth = 450f;
        private const float BaseHeight = 800f;
        private const float TopBarContentH = 60f;
        private const float CounterH = 150f;
        private const float BottomBarContentH = 80f;

        private struct TrayLayout
        {
            public TrayState Tray;
            public float Cx;
            public float TopY;
            public float BottomY;
            public float TrayW;
            public float ItemRadius;
            public Vector2[] Slots;
            public Rect HitBox;
        }

        private struct CustomerSlotLayout
        {
            public CustomerOrderState Order;
            public float X;
            public float LocalY;
            public float WorldY;
            public float SeatW;
            public int Pips;
        }

        private struct LayoutFrame
        {
            public float W;
            public float H;
            public float SafeTop;
            public float SafeBottom;
            public float SafeLeft;
            public float SafeRight;
            public float TopBarTotalH;
            public float CounterH;
            public float BottomBarTotalH;
            public float ItemRadius;
            public List<TrayLayout> Trays;
            public List<CustomerSlotLayout> Customers;
            public int WaitingWaveCount;
        }

        private struct DragSession
        {
            public int FromTrayId;
            public int StartIndex;
            public List<DishItemState> Items;
            public float X;
            public float Y;
            public float OffsetX;
            public float OffsetY;
        }

        private sealed class FlyingOrderAnim
        {
            public DishType Dish;
            public int TargetCustomerId;
            public List<(DishType dish, Vector2 startPos, Image img)> Items;
            public Vector2 TargetPos;
            public float Progress;
            public float TrailAccum;
        }

        private sealed class ParticleAnim
        {
            public Vector2 Pos;
            public Vector2 Vel;
            public float Gravity;
            public float SpinSpeed;
            public float Life;
            public float MaxLife;
            public Image Img;
        }

        private sealed class ShockwaveAnim
        {
            public float MaxSize;
            public float Elapsed;
            public float Duration;
            public Color BaseColor;
            public Image Img;
        }

        private sealed class FloatingLabelAnim
        {
            public Vector2 Pos;
            public float Timer;
            public Text Label;
        }

        private sealed class SnapBackAnim
        {
            public int FromTrayId;
            public int StartIndex;
            public List<(DishType dish, Vector2 startPos, Vector2 endPos, Image img)> Items;
            public float Elapsed;
            public float Duration;
        }

        private Canvas _rootCanvas;
        private CanvasScaler _canvasScaler;
        private BistroAudio _audio;
        private BistroVectorSprites _sprites;
        private BistroSaveData _saveData;
        private HashSet<int> _completedSet;

        // Dynamic viewport / safe-area metrics
        private float _frameW = BaseWidth;
        private float _frameH = BaseHeight;
        private float _safeTop;
        private float _safeBottom;
        private float _safeLeft;
        private float _safeRight;
        private int _lastScreenW = -1;
        private int _lastScreenH = -1;
        private Rect _lastSafeArea;

        // Simulation state
        private int _levelNum = 1;
        private List<TrayState> _trays = new List<TrayState>();
        private List<CustomerOrderState> _customerQueue = new List<CustomerOrderState>();
        private int _counterSeats = 4;
        private int _moves;
        private readonly List<GameSnapshot> _history = new List<GameSnapshot>();
        private bool _extraPrepAdded;

        private DragSession? _dragging;
        private int? _selectedTrayId;
        private MoveHint? _hint;
        private float _hintTimer;

        private readonly Dictionary<int, float> _shakeTimers = new Dictionary<int, float>();
        private readonly Dictionary<int, float> _glowTimers = new Dictionary<int, float>();
        private readonly List<FlyingOrderAnim> _flyingOrders = new List<FlyingOrderAnim>();
        private readonly List<ParticleAnim> _particles = new List<ParticleAnim>();
        private readonly List<ShockwaveAnim> _shockwaves = new List<ShockwaveAnim>();
        private readonly List<FloatingLabelAnim> _floatingLabels = new List<FloatingLabelAnim>();
        private SnapBackAnim _snapBack;

        private Vector2? _downPos;
        private int? _downTrayId;
        private float _time;
        private float _toastTimer;
        private bool _levelFailed;
        private int _lastTickSec = -1;
        private LayoutFrame _layout;

        // UI Containers
        private RectTransform _portraitFrame;
        private RectTransform _tilesRt;

        private RectTransform _topBarRt;
        private RectTransform _topBarDividerRt;
        private RectTransform _shiftBtnRt;
        private Text _shiftButtonText;
        private Text _movesText;
        private RectTransform _helpBtnRt;
        private RectTransform _muteBtnRt;
        private Image _muteIconImg;

        private RectTransform _counterLayer;
        private RectTransform _oakShelfRt;
        private RectTransform _waveBadge;
        private Text _waveBadgeText;

        private RectTransform _kitchenLayer;
        private RectTransform _hintStarRt;
        private RectTransform _flyingLayer;
        private RectTransform _dragLayer;
        private RectTransform _effectsLayer;

        private RectTransform _bottomBarRt;
        private readonly List<RectTransform> _bottomBtnRts = new List<RectTransform>(4);

        private RectTransform _toastRt;
        private CanvasGroup _toastGroup;
        private Text _toastText;

        private Button _undoBtn;
        private Image _undoBtnBg;
        private Image _undoBtnBorder;
        private CanvasGroup _undoGroup;
        private GameObject _undoBadgeObj;
        private Text _undoBadgeText;

        private Button _addPrepBtn;
        private Image _addPrepBtnBg;
        private Image _addPrepBtnBorder;
        private CanvasGroup _addPrepGroup;
        private Image _addPrepBadgeBg;
        private Text _addPrepBadgeText;

        private BistroModalController _modals;

        private readonly List<BistroTrayView> _trayPool = new List<BistroTrayView>();
        private readonly List<BistroCustomerView> _customerPool = new List<BistroCustomerView>();
        private readonly List<Image> _dragIconPool = new List<Image>();

        private void Awake()
        {
            _rootCanvas = GetComponent<Canvas>();
            _canvasScaler = GetComponent<CanvasScaler>();
            _audio = gameObject.GetComponent<BistroAudio>();
            if (_audio == null) _audio = gameObject.AddComponent<BistroAudio>();

            _sprites = new BistroVectorSprites();
            _saveData = BistroSaveSystem.Load();
            _completedSet = new HashSet<int>(_saveData.CompletedLevels ?? new List<int>());
            _levelNum = Mathf.Clamp(_saveData.CurrentLevel, 1, BistroCatalog.TotalLevels);

            BuildCanvasHierarchy();
            SyncFrameMetrics(force: true);
            StartLevel(_levelNum);
        }

        // =====================================================================
        // 1. RESPONSIVE FULL-SCREEN + SAFE AREA METRICS
        // =====================================================================
        private bool SyncFrameMetrics(bool force = false)
        {
            int sw = Mathf.Max(1, Screen.width);
            int sh = Mathf.Max(1, Screen.height);
            Rect safe = Screen.safeArea;

            if (!force && sw == _lastScreenW && sh == _lastScreenH && safe == _lastSafeArea)
            {
                return false;
            }

            _lastScreenW = sw;
            _lastScreenH = sh;
            _lastSafeArea = safe;

            float aspect = sw / (float)sh;
            bool isPortrait = sh >= sw;

            if (_canvasScaler != null)
            {
                _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                _canvasScaler.referenceResolution = new Vector2(BaseWidth, BaseHeight);
                _canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                // Tall portrait screens match width (450) so height expands cleanly to fill full screen;
                // Wide/tablet/landscape screens match height (800).
                _canvasScaler.matchWidthOrHeight = (isPortrait && (sh / (float)sw) >= (16f / 9f - 0.01f)) ? 0f : 1f;
            }

            if (isPortrait)
            {
                if ((sh / (float)sw) >= (16f / 9f - 0.01f))
                {
                    _frameW = BaseWidth;
                    _frameH = BaseWidth * sh / sw;
                }
                else
                {
                    _frameH = BaseHeight;
                    _frameW = BaseHeight * sw / sh;
                }

                // Stretch full screen (zero top/bottom dark bars on any mobile portrait screen)
                _portraitFrame.anchorMin = Vector2.zero;
                _portraitFrame.anchorMax = Vector2.one;
                _portraitFrame.pivot = new Vector2(0.5f, 0.5f);
                _portraitFrame.offsetMin = Vector2.zero;
                _portraitFrame.offsetMax = Vector2.zero;

                _safeTop = Mathf.Max(0f, (sh - safe.yMax) * (_frameH / sh));
                _safeBottom = Mathf.Max(0f, safe.yMin * (_frameH / sh));
                _safeLeft = Mathf.Max(0f, safe.xMin * (_frameW / sw));
                _safeRight = Mathf.Max(0f, (sw - safe.xMax) * (_frameW / sw));
            }
            else
            {
                // Desktop / landscape: centered 9:16 portrait frame over dark espresso backdrop
                _frameW = BaseWidth;
                _frameH = BaseHeight;

                _portraitFrame.anchorMin = new Vector2(0.5f, 0.5f);
                _portraitFrame.anchorMax = new Vector2(0.5f, 0.5f);
                _portraitFrame.pivot = new Vector2(0.5f, 0.5f);
                _portraitFrame.sizeDelta = new Vector2(_frameW, _frameH);
                _portraitFrame.anchoredPosition = Vector2.zero;

                _safeTop = 0f;
                _safeBottom = 0f;
                _safeLeft = 0f;
                _safeRight = 0f;
            }

            ApplyChromeLayout();
            return true;
        }

        private void ApplyChromeLayout()
        {
            float topTotalH = _safeTop + TopBarContentH;
            float bottomTotalH = _safeBottom + BottomBarContentH;

            // TopBar spans y = 0..topTotalH (extends behind status bar / notch)
            BistroUiFactory.SetTopLeft(_topBarRt, 0f, 0f, _frameW, topTotalH);
            BistroUiFactory.SetTopLeft(_topBarDividerRt, 0f, topTotalH - 1.5f, _frameW, 1.5f);

            float usableLeft = 12f + _safeLeft;
            float usableRight = _frameW - 12f - _safeRight;
            float topMidY = _safeTop + TopBarContentH * 0.5f;

            BistroUiFactory.SetTopLeft(_shiftBtnRt, usableLeft, _safeTop + (TopBarContentH - 36f) * 0.5f, 144f, 36f);
            BistroUiFactory.SetTopCenter(_movesText.rectTransform, _frameW * 0.5f + 16f, topMidY, 110f, 28f);

            const float iconSize = 36f;
            float muteX = usableRight - iconSize;
            float helpX = muteX - 8f - iconSize;
            float iconY = _safeTop + (TopBarContentH - iconSize) * 0.5f;
            BistroUiFactory.SetTopLeft(_helpBtnRt, helpX, iconY, iconSize, iconSize);
            BistroUiFactory.SetTopLeft(_muteBtnRt, muteX, iconY, iconSize, iconSize);

            // CounterLayer directly below TopBar
            BistroUiFactory.SetTopLeft(_counterLayer, 0f, topTotalH, _frameW, CounterH);
            BistroUiFactory.SetTopLeft(_oakShelfRt, 0f, CounterH - 22f, _frameW, 22f);
            BistroUiFactory.SetTopLeft(_waveBadge, _frameW - 102f - _safeRight, CounterH - 20f, 92f, 18f);

            // Checkered kitchen tiles fill everything between Counter and BottomBar
            float tilesTop = topTotalH + CounterH;
            float tilesH = Mathf.Max(120f, _frameH - bottomTotalH - tilesTop);
            BistroUiFactory.SetTopLeft(_tilesRt, 0f, tilesTop, _frameW, tilesH);

            // BottomBar spans frameH - bottomTotalH .. frameH
            BistroUiFactory.SetTopLeft(_bottomBarRt, 0f, _frameH - bottomTotalH, _frameW, bottomTotalH);
            const float gap = 8f;
            float usableBottomW = _frameW - 20f - _safeLeft - _safeRight;
            float btnW = (usableBottomW - gap * 3f) / 4f;
            float btnH = Mathf.Min(54f, BottomBarContentH - 14f);
            float btnY = (BottomBarContentH - btnH) * 0.5f;
            for (int i = 0; i < _bottomBtnRts.Count; i++)
            {
                float bx = 10f + _safeLeft + i * (btnW + gap);
                BistroUiFactory.SetTopLeft(_bottomBtnRts[i], bx, btnY, btnW, btnH);
            }

            // Toast notification pill
            BistroUiFactory.SetTopCenter(_toastRt, _frameW * 0.5f, tilesTop + 26f, Mathf.Min(_frameW - 24f, 410f), 36f);
        }

        // =====================================================================
        // 2. CANVAS & 4-ZONE PORTRAIT UI CONSTRUCTION
        // =====================================================================
        private void BuildCanvasHierarchy()
        {
            var canvasRt = GetComponent<RectTransform>();
            if (canvasRt == null)
            {
                Debug.LogError("BistroGameController must sit on the Root Canvas.");
                return;
            }

            // Outer espresso backdrop visible on wide/landscape desktop viewports
            var outerBg = BistroUiFactory.CreateImage("OuterEspressoBg", canvasRt, null, BistroUiFactory.Hex("#1E110B"));
            BistroUiFactory.Stretch(outerBg.rectTransform);
            outerBg.transform.SetAsFirstSibling();

            _portraitFrame = BistroUiFactory.CreateRect("PortraitFrame", canvasRt);
            _portraitFrame.gameObject.AddComponent<RectMask2D>();

            // Warm Bistro Wall Gradient
            BuildBackdrop(_portraitFrame);

            // Checkered Kitchen Backsplash
            var tileImg = BistroUiFactory.CreateImage("KitchenTiles", _portraitFrame, _sprites.CheckeredTileSprite, Color.white, Image.Type.Tiled);
            _tilesRt = tileImg.rectTransform;

            // Zone 2: Service Counter + Customers + Oak Shelf
            _counterLayer = BistroUiFactory.CreateRect("CounterLayer", _portraitFrame);
            BuildCounterShelf(_counterLayer);

            // Zone 3: Kitchen Prep Trays + Pointer Catcher
            _kitchenLayer = BistroUiFactory.CreateRect("KitchenLayer", _portraitFrame);
            BistroUiFactory.Stretch(_kitchenLayer);
            var catcher = _kitchenLayer.gameObject.AddComponent<Image>();
            catcher.color = new Color(0f, 0f, 0f, 0f);
            catcher.raycastTarget = true;

            // Hint Star Badge
            _hintStarRt = BistroUiFactory.CreateImage("HintStarBg", _portraitFrame, _sprites.CircleWhite, BistroUiFactory.Hex("#713F12")).rectTransform;
            _hintStarRt.sizeDelta = new Vector2(26f, 26f);
            var hintInner = BistroUiFactory.CreateImage("HintInner", _hintStarRt, _sprites.CircleWhite, BistroUiFactory.Hex("#FACC15"));
            BistroUiFactory.Stretch(hintInner.rectTransform, 2f, 2f);
            var hintStar = BistroUiFactory.CreateImage("HintStar", hintInner.rectTransform, _sprites.StarSprite, BistroUiFactory.Hex("#3D291A"));
            hintStar.rectTransform.sizeDelta = new Vector2(14f, 14f);
            _hintStarRt.gameObject.SetActive(false);

            _flyingLayer = BistroUiFactory.CreateRect("FlyingLayer", _portraitFrame);
            BistroUiFactory.Stretch(_flyingLayer);

            _dragLayer = BistroUiFactory.CreateRect("DragLayer", _portraitFrame);
            BistroUiFactory.Stretch(_dragLayer);

            _effectsLayer = BistroUiFactory.CreateRect("EffectsLayer", _portraitFrame);
            BistroUiFactory.Stretch(_effectsLayer);

            // Zone 1 & 4: Top and Bottom Chrome Bars
            BuildTopBar(_portraitFrame);
            BuildBottomBar(_portraitFrame);

            // Toast Notification Pill
            var toastImg = BistroUiFactory.CreateImage("ToastPill", _portraitFrame, _sprites.PillWhite, new Color(61f / 255f, 41f / 255f, 26f / 255f, 0.92f), Image.Type.Sliced);
            _toastRt = toastImg.rectTransform;
            _toastGroup = toastImg.gameObject.AddComponent<CanvasGroup>();
            _toastText = BistroUiFactory.CreateText("ToastText", _toastRt, string.Empty, 12, BistroUiFactory.Hex("#FFFDF9"), FontStyle.Bold);
            BistroUiFactory.Stretch(_toastText.rectTransform, 12f, 4f);
            _toastRt.gameObject.SetActive(false);

            // Modals Layer
            var modalObj = BistroUiFactory.CreateRect("ModalsLayer", _portraitFrame);
            BistroUiFactory.Stretch(modalObj);
            _modals = modalObj.gameObject.AddComponent<BistroModalController>();
            _modals.Initialize(modalObj, _sprites, OnButtonAction);
        }

        private static void BuildBackdrop(RectTransform parent)
        {
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            Color top = BistroUiFactory.Hex("#FFF7ED");
            Color mid = BistroUiFactory.Hex("#FDEBD2");
            Color bot = BistroUiFactory.Hex("#F3DEC3");
            for (int y = 0; y < 64; y++)
            {
                float tDown = 1f - (y / 63f);
                Color c = tDown < 0.28f ? Color.Lerp(top, mid, tDown / 0.28f) : Color.Lerp(mid, bot, (tDown - 0.28f) / 0.72f);
                tex.SetPixel(0, y, c);
            }
            tex.Apply(false, true);
            var sp = Sprite.Create(tex, new Rect(0, 0, 1, 64), new Vector2(0.5f, 0.5f));
            var bg = BistroUiFactory.CreateImage("WallGradient", parent, sp, Color.white);
            BistroUiFactory.Stretch(bg.rectTransform);
        }

        private void BuildCounterShelf(RectTransform counterLayer)
        {
            var tex = new Texture2D(1, 16, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            Color woodTop = BistroUiFactory.Hex("#B97A45");
            Color woodBot = BistroUiFactory.Hex("#7D4B22");
            for (int y = 0; y < 16; y++)
            {
                tex.SetPixel(0, y, Color.Lerp(woodBot, woodTop, y / 15f));
            }
            tex.Apply(false, true);
            var woodSp = Sprite.Create(tex, new Rect(0, 0, 1, 16), new Vector2(0.5f, 0.5f));

            var shelf = BistroUiFactory.CreateImage("OakShelf", counterLayer, woodSp, Color.white);
            _oakShelfRt = shelf.rectTransform;

            var borderTop = BistroUiFactory.CreateImage("ShelfTopBorder", _oakShelfRt, null, BistroUiFactory.Hex("#5C3414"));
            borderTop.rectTransform.anchorMin = new Vector2(0f, 1f);
            borderTop.rectTransform.anchorMax = new Vector2(1f, 1f);
            borderTop.rectTransform.pivot = new Vector2(0.5f, 1f);
            borderTop.rectTransform.sizeDelta = new Vector2(0f, 2f);
            borderTop.rectTransform.anchoredPosition = Vector2.zero;

            var borderBot = BistroUiFactory.CreateImage("ShelfBotBorder", _oakShelfRt, null, BistroUiFactory.Hex("#5C3414"));
            borderBot.rectTransform.anchorMin = new Vector2(0f, 0f);
            borderBot.rectTransform.anchorMax = new Vector2(1f, 0f);
            borderBot.rectTransform.pivot = new Vector2(0.5f, 0f);
            borderBot.rectTransform.sizeDelta = new Vector2(0f, 2f);
            borderBot.rectTransform.anchoredPosition = Vector2.zero;

            // Waiting wave queue badge (+N IN LINE)
            var waveImg = BistroUiFactory.CreateImage("WaveBadge", counterLayer, _sprites.PillWhite, BistroUiFactory.Hex("#3D291A"), Image.Type.Sliced);
            _waveBadge = waveImg.rectTransform;
            _waveBadgeText = BistroUiFactory.CreateText("WaveText", _waveBadge, "+1 IN LINE", 10, BistroUiFactory.Hex("#FACC15"));
            BistroUiFactory.Stretch(_waveBadgeText.rectTransform);
            _waveBadge.gameObject.SetActive(false);
        }

        private void BuildTopBar(RectTransform parent)
        {
            var bar = BistroUiFactory.CreateImage("TopBar", parent, null, BistroUiFactory.Hex("#FFFDF9"), Image.Type.Simple, true);
            _topBarRt = bar.rectTransform;

            var line = BistroUiFactory.CreateImage("Divider", _topBarRt, null, new Color(180f / 255f, 130f / 255f, 80f / 255f, 0.25f));
            _topBarDividerRt = line.rectTransform;

            var shiftBtn = BistroUiFactory.CreateRoundedButton(
                "ShiftBtn", _topBarRt, _sprites.PillWhite, _sprites.PillBorder,
                BistroUiFactory.Hex("#E03131"), BistroUiFactory.Hex("#9B1C1C"), out _, out _);
            _shiftBtnRt = shiftBtn.GetComponent<RectTransform>();
            shiftBtn.onClick.AddListener(() => OnButtonAction("levels"));

            _shiftButtonText = BistroUiFactory.CreateText("Label", shiftBtn.transform, "SHIFT 1/30 ▾", 13, Color.white);
            BistroUiFactory.Stretch(_shiftButtonText.rectTransform);

            _movesText = BistroUiFactory.CreateText("MovesText", _topBarRt, "Moves: 0", 14, BistroUiFactory.Hex("#7C5332"));

            var helpBtn = BistroUiFactory.CreateRoundedButton(
                "HowToBtn", _topBarRt, _sprites.RoundedRectWhite, _sprites.RoundedCardBorder,
                BistroUiFactory.Hex("#F7E7D4"), BistroUiFactory.Hex("#C89E72"), out _, out _);
            _helpBtnRt = helpBtn.GetComponent<RectTransform>();
            helpBtn.onClick.AddListener(() => OnButtonAction("howto"));
            var helpTxt = BistroUiFactory.CreateText("Q", helpBtn.transform, "?", 16, BistroUiFactory.Hex("#4A301B"));
            BistroUiFactory.Stretch(helpTxt.rectTransform);

            var muteBtn = BistroUiFactory.CreateRoundedButton(
                "MuteBtn", _topBarRt, _sprites.RoundedRectWhite, _sprites.RoundedCardBorder,
                BistroUiFactory.Hex("#F7E7D4"), BistroUiFactory.Hex("#C89E72"), out _, out _);
            _muteBtnRt = muteBtn.GetComponent<RectTransform>();
            muteBtn.onClick.AddListener(() => OnButtonAction("mute"));
            _muteIconImg = BistroUiFactory.CreateImage("MuteIcon", muteBtn.transform, _sprites.SoundOnIcon, Color.white);
            _muteIconImg.rectTransform.sizeDelta = new Vector2(22f, 22f);
        }

        private void BuildBottomBar(RectTransform parent)
        {
            var bar = BistroUiFactory.CreateImage("BottomBar", parent, null, BistroUiFactory.Hex("#FFFDF9"), Image.Type.Simple, true);
            _bottomBarRt = bar.rectTransform;

            var line = BistroUiFactory.CreateImage("Divider", _bottomBarRt, null, new Color(180f / 255f, 130f / 255f, 80f / 255f, 0.25f));
            line.rectTransform.anchorMin = new Vector2(0f, 1f);
            line.rectTransform.anchorMax = new Vector2(1f, 1f);
            line.rectTransform.pivot = new Vector2(0.5f, 1f);
            line.rectTransform.sizeDelta = new Vector2(0f, 1.5f);
            line.rectTransform.anchoredPosition = Vector2.zero;

            var defs = new (string id, string label, Sprite icon)[]
            {
                ("undo", "Undo", _sprites.UndoIcon),
                ("hint", "Chef's Hint", _sprites.HintIcon),
                ("addPrep", "+ Prep Tray", _sprites.PrepTrayIcon),
                ("restart", "Restart", _sprites.RestartIcon)
            };

            _bottomBtnRts.Clear();
            for (int i = 0; i < defs.Length; i++)
            {
                string actionId = defs[i].id;
                var btn = BistroUiFactory.CreateRoundedButton(
                    $"Btn_{actionId}", _bottomBarRt, _sprites.RoundedRectWhite, _sprites.RoundedCardBorder,
                    BistroUiFactory.Hex("#FFF3E2"), BistroUiFactory.Hex("#D99B52"), out Image bg, out Image border);
                var btnRt = btn.GetComponent<RectTransform>();
                _bottomBtnRts.Add(btnRt);
                btn.onClick.AddListener(() => OnButtonAction(actionId));

                var group = btn.gameObject.AddComponent<CanvasGroup>();

                var iconImg = BistroUiFactory.CreateImage("Icon", btn.transform, defs[i].icon, Color.white);
                iconImg.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                iconImg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                iconImg.rectTransform.sizeDelta = new Vector2(22f, 22f);
                iconImg.rectTransform.anchoredPosition = new Vector2(0f, 8f);

                var lbl = BistroUiFactory.CreateText("Label", btn.transform, defs[i].label, 11, BistroUiFactory.Hex("#4A301B"));
                lbl.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                lbl.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                lbl.rectTransform.sizeDelta = new Vector2(96f, 16f);
                lbl.rectTransform.anchoredPosition = new Vector2(0f, -14f);

                if (actionId == "undo")
                {
                    _undoBtn = btn;
                    _undoBtnBg = bg;
                    _undoBtnBorder = border;
                    _undoGroup = group;

                    var badge = BistroUiFactory.CreateImage("Badge", btn.transform, _sprites.CircleWhite, BistroUiFactory.Hex("#E03131"));
                    badge.rectTransform.anchorMin = new Vector2(1f, 1f);
                    badge.rectTransform.anchorMax = new Vector2(1f, 1f);
                    badge.rectTransform.sizeDelta = new Vector2(18f, 18f);
                    badge.rectTransform.anchoredPosition = new Vector2(-7f, -7f);
                    _undoBadgeObj = badge.gameObject;
                    _undoBadgeText = BistroUiFactory.CreateText("Count", badge.transform, "0", 10, Color.white);
                    BistroUiFactory.Stretch(_undoBadgeText.rectTransform);
                }
                else if (actionId == "addPrep")
                {
                    _addPrepBtn = btn;
                    _addPrepBtnBg = bg;
                    _addPrepBtnBorder = border;
                    _addPrepGroup = group;

                    _addPrepBadgeBg = BistroUiFactory.CreateImage("Badge", btn.transform, _sprites.CircleWhite, BistroUiFactory.Hex("#E03131"));
                    _addPrepBadgeBg.rectTransform.anchorMin = new Vector2(1f, 1f);
                    _addPrepBadgeBg.rectTransform.anchorMax = new Vector2(1f, 1f);
                    _addPrepBadgeBg.rectTransform.sizeDelta = new Vector2(18f, 18f);
                    _addPrepBadgeBg.rectTransform.anchoredPosition = new Vector2(-7f, -7f);
                    _addPrepBadgeText = BistroUiFactory.CreateText("Text", _addPrepBadgeBg.transform, "+1", 10, Color.white);
                    BistroUiFactory.Stretch(_addPrepBadgeText.rectTransform);
                }
            }
        }

        // =====================================================================
        // 3. LEVEL FLOW, SAVE & LAYOUT CALCULATION
        // =====================================================================
        private void StartLevel(int num)
        {
            StopAllCoroutines();
            int lvlNum = Mathf.Clamp(num, 1, BistroCatalog.TotalLevels);
            var data = BistroLevelGenerator.BuildLevel(lvlNum);

            _levelNum = lvlNum;
            _trays = data.Trays;
            _customerQueue = data.CustomerQueue;
            _counterSeats = data.CounterSeats;
            _moves = 0;
            _history.Clear();
            _extraPrepAdded = false;
            _dragging = null;
            _selectedTrayId = null;
            _hint = null;
            _levelFailed = false;
            _lastTickSec = -1;
            _shakeTimers.Clear();
            _glowTimers.Clear();

            ClearRuntimeAnimations();
            _modals.Hide();

            _saveData.CurrentLevel = lvlNum;
            _saveData.MaxUnlocked = BistroCatalog.TotalLevels;
            BistroSaveSystem.Save(_saveData);

            if (lvlNum == 1) ShowToast("Sort 4 matching dishes onto their matching colored tray!", 3.6f);
            else if (lvlNum == 6) ShowToast("Silver Cloches (?) pop open once front items move!", 3.4f);
            else if (lvlNum == 13) ShowToast("VIP Reserved Trays unlock as orders are served!", 3.4f);
            else if (lvlNum == 21) ShowToast("Dinner Rush! Multi-wave orders & tight prep space!", 3.4f);

            for (int i = 0; i < _customerPool.Count; i++)
            {
                _customerPool[i].ResetPositionTracking();
            }
            RefreshBoardVisuals(snapCustomerPositions: true);
        }

        private void ClearRuntimeAnimations()
        {
            foreach (var f in _flyingOrders)
                foreach (var it in f.Items) if (it.img != null) Destroy(it.img.gameObject);
            _flyingOrders.Clear();

            foreach (var p in _particles)
                if (p.Img != null) Destroy(p.Img.gameObject);
            _particles.Clear();

            foreach (var sw in _shockwaves)
                if (sw.Img != null) Destroy(sw.Img.gameObject);
            _shockwaves.Clear();

            foreach (var fl in _floatingLabels)
                if (fl.Label != null) Destroy(fl.Label.gameObject);
            _floatingLabels.Clear();

            ClearSnapBack(refresh: false);
        }

        private void ClearSnapBack(bool refresh)
        {
            if (_snapBack == null) return;
            foreach (var it in _snapBack.Items)
            {
                if (it.img != null) Destroy(it.img.gameObject);
            }
            _snapBack = null;
            if (refresh) RefreshBoardVisuals();
        }

        private void SaveSnapshot()
        {
            var queueCopy = new List<CustomerOrderState>(_customerQueue.Count);
            for (int i = 0; i < _customerQueue.Count; i++) queueCopy.Add(_customerQueue[i].Clone());

            _history.Add(new GameSnapshot
            {
                Trays = BistroRules.CloneTrays(_trays),
                CustomerQueue = queueCopy,
                Moves = _moves,
                ExtraPrepAdded = _extraPrepAdded
            });
            if (_history.Count > 60) _history.RemoveAt(0);
        }

        private LayoutFrame ComputeLayout()
        {
            float W = _frameW;
            float H = _frameH;
            float topBarTotalH = _safeTop + TopBarContentH;
            float bottomBarTotalH = _safeBottom + BottomBarContentH;

            float kitchenTop = topBarTotalH + CounterH + 8f;
            float kitchenBottom = H - bottomBarTotalH - 8f;
            float kitchenH = Mathf.Max(240f, kitchenBottom - kitchenTop);
            float kitchenW = W - 18f - _safeLeft - _safeRight;

            int trayCount = Mathf.Max(1, _trays.Count);
            int cols = 4;
            if (trayCount <= 3) cols = 3;
            else if (trayCount <= 4) cols = 4;
            else if (trayCount <= 6) cols = 3;
            else if (trayCount <= 8) cols = 4;
            else cols = 5;

            int rows = Mathf.CeilToInt(trayCount / (float)cols);
            float cellW = kitchenW / cols;
            float cellH = kitchenH / rows;

            float maxSlotStepY = (cellH - 42f) / 4.15f;
            float maxTrayW = cellW - 10f;
            float itemRadius = Mathf.Clamp(Mathf.Min(maxSlotStepY * 0.45f, maxTrayW * 0.37f), 14f, 26f);
            float slotStepY = itemRadius * 2.02f;
            float trayW = itemRadius * 2.48f;

            var trayLayouts = new List<TrayLayout>(trayCount);
            for (int idx = 0; idx < _trays.Count; idx++)
            {
                var tray = _trays[idx];
                int r = idx / cols;
                int c = idx % cols;
                int itemsInRow = (r == rows - 1) ? (trayCount - r * cols) : cols;
                float rowStartOffset = (kitchenW - itemsInRow * cellW) * 0.5f;

                float cx = 9f + _safeLeft + rowStartOffset + c * cellW + cellW * 0.5f;
                float innerH = tray.Capacity * slotStepY + 12f;
                float topY = kitchenTop + r * cellH + (cellH - innerH) * 0.5f + 10f;
                float bottomY = topY + innerH;

                var slots = new Vector2[tray.Capacity];
                for (int s = 0; s < tray.Capacity; s++)
                {
                    slots[s] = new Vector2(cx, topY + 10f + itemRadius + s * slotStepY);
                }

                float hitW = Mathf.Max(trayW * 1.16f, cellW * 0.92f);
                var hitBox = new Rect(cx - hitW * 0.5f, topY - 22f, hitW, innerH + 34f);

                trayLayouts.Add(new TrayLayout
                {
                    Tray = tray,
                    Cx = cx,
                    TopY = topY,
                    BottomY = bottomY,
                    TrayW = trayW,
                    ItemRadius = itemRadius,
                    Slots = slots,
                    HitBox = hitBox
                });
            }

            var counterActive = new List<CustomerOrderState>();
            int totalUnserved = 0;
            for (int i = 0; i < _customerQueue.Count; i++)
            {
                var c = _customerQueue[i];
                if (!c.Served) totalUnserved++;
                if (!c.Served || c.ExitTimer > 0f) counterActive.Add(c);
            }

            int visibleCount = Mathf.Min(_counterSeats, counterActive.Count);
            int unservedVisible = 0;
            for (int i = 0; i < visibleCount; i++)
            {
                if (!counterActive[i].Served) unservedVisible++;
            }
            int waitingWaveCount = Mathf.Max(0, totalUnserved - unservedVisible);
            int seatCount = Mathf.Max(1, visibleCount);
            float usableCounterW = W - 20f - _safeLeft - _safeRight;
            float seatW = usableCounterW / seatCount;

            // Local Y inside CounterLayer so customer torso rests cleanly 2px above OakShelf (at CounterH - 22)
            float localCustomerY = (CounterH - 22f) - 42f;

            var customerSlots = new List<CustomerSlotLayout>(visibleCount);
            for (int idx = 0; idx < visibleCount; idx++)
            {
                var custObj = counterActive[idx];
                float cx = 10f + _safeLeft + seatW * (idx + 0.5f);

                int pips = 0;
                for (int t = 0; t < _trays.Count; t++)
                {
                    var tr = _trays[t];
                    if (tr.TargetDish == custObj.Dish && tr.LockCount == 0)
                    {
                        for (int k = 0; k < tr.Items.Count; k++)
                        {
                            if (!tr.Items[k].Mystery && tr.Items[k].Dish == custObj.Dish) pips++;
                        }
                        break;
                    }
                }

                customerSlots.Add(new CustomerSlotLayout
                {
                    Order = custObj,
                    X = cx,
                    LocalY = localCustomerY,
                    WorldY = topBarTotalH + localCustomerY,
                    SeatW = seatW,
                    Pips = Mathf.Min(4, pips)
                });
            }

            return new LayoutFrame
            {
                W = W,
                H = H,
                SafeTop = _safeTop,
                SafeBottom = _safeBottom,
                SafeLeft = _safeLeft,
                SafeRight = _safeRight,
                TopBarTotalH = topBarTotalH,
                CounterH = CounterH,
                BottomBarTotalH = bottomBarTotalH,
                ItemRadius = itemRadius,
                Trays = trayLayouts,
                Customers = customerSlots,
                WaitingWaveCount = waitingWaveCount
            };
        }

        private void RefreshBoardVisuals(bool snapCustomerPositions = false)
        {
            _layout = ComputeLayout();

            // Header HUD
            _shiftButtonText.text = $"SHIFT {_levelNum}/{BistroCatalog.TotalLevels} ▾";
            _movesText.text = $"Moves: {_moves}";
            _muteIconImg.sprite = _audio.Muted ? _sprites.SoundOffIcon : _sprites.SoundOnIcon;

            // Bottom Action Bar
            bool undoDisabled = _history.Count == 0;
            _undoBtn.interactable = !undoDisabled;
            _undoBtnBg.color = undoDisabled ? BistroUiFactory.Hex("#EFE6DA") : BistroUiFactory.Hex("#FFF3E2");
            _undoBtnBorder.color = undoDisabled ? BistroUiFactory.Hex("#D1C1AE") : BistroUiFactory.Hex("#D99B52");
            _undoGroup.alpha = undoDisabled ? 0.5f : 1f;
            _undoBadgeObj.SetActive(_history.Count > 0);
            _undoBadgeText.text = _history.Count.ToString();

            bool prepDisabled = _extraPrepAdded;
            _addPrepBtn.interactable = !prepDisabled;
            _addPrepBtnBg.color = prepDisabled ? BistroUiFactory.Hex("#EFE6DA") : BistroUiFactory.Hex("#FFF3E2");
            _addPrepBtnBorder.color = prepDisabled ? BistroUiFactory.Hex("#D1C1AE") : BistroUiFactory.Hex("#D99B52");
            _addPrepGroup.alpha = prepDisabled ? 0.5f : 1f;
            _addPrepBadgeBg.color = _extraPrepAdded ? BistroUiFactory.Hex("#16A34A") : BistroUiFactory.Hex("#E03131");
            _addPrepBadgeText.text = _extraPrepAdded ? "✓" : "+1";

            // Wave Queue Indicator
            if (_layout.WaitingWaveCount > 0)
            {
                _waveBadge.gameObject.SetActive(true);
                _waveBadgeText.text = $"+{_layout.WaitingWaveCount} IN LINE";
            }
            else
            {
                _waveBadge.gameObject.SetActive(false);
            }

            // Customers (always rendered BEHIND OakShelf & WaveBadge)
            var prevXById = new Dictionary<int, float>();
            if (!snapCustomerPositions)
            {
                for (int i = 0; i < _customerPool.Count; i++)
                {
                    if (_customerPool[i].gameObject.activeSelf && _customerPool[i].BoundCustomerId >= 0)
                    {
                        prevXById[_customerPool[i].BoundCustomerId] = _customerPool[i].CurrentCx;
                    }
                }
            }

            while (_customerPool.Count < _layout.Customers.Count)
            {
                var rt = BistroUiFactory.CreateRect($"Customer_{_customerPool.Count}", _counterLayer);
                rt.SetAsFirstSibling();
                var cv = rt.gameObject.AddComponent<BistroCustomerView>();
                cv.Initialize(_sprites);
                _customerPool.Add(cv);
            }
            for (int i = 0; i < _customerPool.Count; i++)
            {
                bool active = i < _layout.Customers.Count;
                _customerPool[i].gameObject.SetActive(active);
                if (active)
                {
                    var cs = _layout.Customers[i];
                    float startX;
                    if (snapCustomerPositions)
                    {
                        startX = cs.X;
                    }
                    else if (prevXById.TryGetValue(cs.Order.Id, out float oldX))
                    {
                        startX = oldX;
                    }
                    else
                    {
                        // New wave customer slides smoothly in from the right edge of the counter
                        startX = Mathf.Min(_frameW + 30f, cs.X + 75f);
                    }
                    _customerPool[i].Bind(cs.Order, cs.X, cs.LocalY, cs.SeatW, cs.Pips, startX);
                }
                else
                {
                    _customerPool[i].ResetPositionTracking();
                }
            }
            _oakShelfRt.SetAsLastSibling();
            _waveBadge.SetAsLastSibling();

            // Trays
            while (_trayPool.Count < _layout.Trays.Count)
            {
                var rt = BistroUiFactory.CreateRect($"Tray_{_trayPool.Count}", _kitchenLayer);
                var tv = rt.gameObject.AddComponent<BistroTrayView>();
                tv.Initialize(_sprites);
                _trayPool.Add(tv);
            }

            int dragFromId = _dragging.HasValue ? _dragging.Value.FromTrayId : (_snapBack != null ? _snapBack.FromTrayId : -1);
            int dragStartIdx = _dragging.HasValue ? _dragging.Value.StartIndex : (_snapBack != null ? _snapBack.StartIndex : 99);
            int selectedId = _selectedTrayId ?? -1;

            for (int i = 0; i < _trayPool.Count; i++)
            {
                bool active = i < _layout.Trays.Count;
                _trayPool[i].gameObject.SetActive(active);
                if (active)
                {
                    var tL = _layout.Trays[i];
                    bool isValidDrop = _dragging.HasValue &&
                                       _dragging.Value.FromTrayId != tL.Tray.Id &&
                                       BistroRules.CanDropOnTray(tL.Tray, _dragging.Value.Items[0].Dish, _dragging.Value.Items.Count);
                    bool isHintSrc = _hint.HasValue && _hint.Value.FromTrayId == tL.Tray.Id;
                    bool isHintDst = _hint.HasValue && _hint.Value.ToTrayId == tL.Tray.Id;
                    float glowAlpha = _glowTimers.TryGetValue(tL.Tray.Id, out float gt) ? Mathf.Clamp01(gt / 0.7f) : 0f;

                    _trayPool[i].Bind(
                        tL.Tray, tL.Cx, tL.TopY, tL.BottomY, tL.TrayW, tL.ItemRadius, tL.Slots,
                        isValidDrop, isHintSrc, isHintDst, glowAlpha,
                        dragFromId, dragStartIdx, selectedId);
                }
            }

            RefreshDraggedIcons();
        }

        private void RefreshDraggedIcons()
        {
            if (!_dragging.HasValue)
            {
                for (int i = 0; i < _dragIconPool.Count; i++) _dragIconPool[i].gameObject.SetActive(false);
                return;
            }

            var drag = _dragging.Value;
            while (_dragIconPool.Count < drag.Items.Count)
            {
                var img = BistroUiFactory.CreateImage($"DragItem_{_dragIconPool.Count}", _dragLayer, null, Color.white);
                _dragIconPool.Add(img);
            }

            float iconSize = _layout.ItemRadius * 2.85f * 1.09f;
            float stepY = _layout.ItemRadius * 1.92f;
            for (int i = 0; i < _dragIconPool.Count; i++)
            {
                bool active = i < drag.Items.Count;
                _dragIconPool[i].gameObject.SetActive(active);
                if (active)
                {
                    var img = _dragIconPool[i];
                    img.sprite = _sprites.GetDishSprite(drag.Items[i].Dish, false);
                    BistroUiFactory.SetTopCenter(img.rectTransform, drag.X, drag.Y + i * stepY, iconSize, iconSize);
                }
            }
        }

        // =====================================================================
        // 4. GAMEPLAY MOVES, ORDER SERVING, BOOSTERS & VFX
        // =====================================================================
        private bool PerformMove(int fromTrayId, int toTrayId)
        {
            int srcIdx = _trays.FindIndex(t => t.Id == fromTrayId);
            int dstIdx = _trays.FindIndex(t => t.Id == toTrayId);
            if (srcIdx == -1 || dstIdx == -1 || srcIdx == dstIdx) return false;

            var srcTray = _trays[srcIdx];
            var dstTray = _trays[dstIdx];
            var maybeStack = BistroRules.GetMovableStack(srcTray);
            if (!maybeStack.HasValue) return false;
            var stack = maybeStack.Value;

            if (!BistroRules.CanDropOnTray(dstTray, stack.Dish, stack.Count))
            {
                _shakeTimers[toTrayId] = 0.34f;
                _audio.PlayInvalid();
                if (dstTray.LockCount > 0)
                {
                    ShowToast($"VIP Tray locked! Serve {dstTray.LockCount} more order{(dstTray.LockCount > 1 ? "s" : "")}.", 2.0f);
                }
                return false;
            }

            SaveSnapshot();
            _moves++;
            _hint = null;
            _selectedTrayId = null;

            var beforeLayout = ComputeLayout();
            var dstLayout = beforeLayout.Trays[dstIdx];

            int dropStartSlot = dstTray.Items.Count;
            var movedItems = srcTray.Items.GetRange(stack.StartIndex, stack.Count);
            srcTray.Items.RemoveRange(stack.StartIndex, stack.Count);
            dstTray.Items.AddRange(movedItems);

            _audio.PlayDrop(movedItems.Count);
            if (dstIdx < _trayPool.Count) _trayPool[dstIdx].TriggerDropBounce(dropStartSlot, movedItems.Count);

            for (int i = 0; i < movedItems.Count; i++)
            {
                int slotIdx = dropStartSlot + i;
                if (slotIdx >= 0 && slotIdx < dstLayout.Slots.Length)
                {
                    Vector2 pos = dstLayout.Slots[slotIdx];
                    SpawnParticles(pos.x, pos.y, BistroCatalog.Dishes[movedItems[i].Dish].Accent, 7, useStars: false);
                }
            }

            if (dstTray.Items.Count == 4 && dstTray.Items.TrueForAll(it => !it.Mystery && it.Dish == stack.Dish))
            {
                if (dstTray.TargetDish != stack.Dish)
                {
                    string dishName = BistroCatalog.Dishes[stack.Dish].DisplayName;
                    ShowToast($"Now move the 4 {dishName}s onto the {dishName} colored tray to serve!", 2.6f);
                }
            }

            // Check ORDER UP!
            var orderDish = BistroRules.CheckTrayOrderReady(dstTray);
            if (orderDish.HasValue)
            {
                var dishTheme = BistroCatalog.Dishes[orderDish.Value];
                var currentLayout = ComputeLayout();
                int custSlotIdx = currentLayout.Customers.FindIndex(cs => !cs.Order.Served && cs.Order.Dish == orderDish.Value);
                bool hasCustSlot = custSlotIdx >= 0;
                int targetCustomerId = hasCustSlot ? currentLayout.Customers[custSlotIdx].Order.Id : -1;
                float liveCustomerX = hasCustSlot ? currentLayout.Customers[custSlotIdx].X : _frameW * 0.5f;
                if (hasCustSlot)
                {
                    for (int pIdx = 0; pIdx < _customerPool.Count; pIdx++)
                    {
                        if (_customerPool[pIdx].gameObject.activeSelf && _customerPool[pIdx].BoundCustomerId == targetCustomerId)
                        {
                            liveCustomerX = _customerPool[pIdx].CurrentCx;
                            break;
                        }
                    }
                }
                Vector2 targetPos = hasCustSlot
                    ? new Vector2(liveCustomerX, currentLayout.Customers[custSlotIdx].WorldY - 12f)
                    : new Vector2(_frameW * 0.5f, _safeTop + 95f);

                var flyingItems = new List<(DishType, Vector2, Image)>(dstTray.Items.Count);
                for (int idx = 0; idx < dstTray.Items.Count; idx++)
                {
                    Vector2 p = idx < dstLayout.Slots.Length ? dstLayout.Slots[idx] : new Vector2(dstLayout.Cx, dstLayout.BottomY);
                    var img = BistroUiFactory.CreateImage($"Fly_{idx}", _flyingLayer, _sprites.GetDishSprite(dstTray.Items[idx].Dish, false), Color.white);
                    float sz = _layout.ItemRadius * 2.85f;
                    BistroUiFactory.SetTopCenter(img.rectTransform, p.x, p.y, sz, sz);
                    flyingItems.Add((dstTray.Items[idx].Dish, p, img));
                }

                _flyingOrders.Add(new FlyingOrderAnim
                {
                    Dish = orderDish.Value,
                    TargetCustomerId = targetCustomerId,
                    Items = flyingItems,
                    TargetPos = targetPos,
                    Progress = 0f
                });

                _glowTimers[dstTray.Id] = 0.7f;
                dstTray.Items.Clear();

                if (hasCustSlot)
                {
                    var cs = currentLayout.Customers[custSlotIdx];
                    cs.Order.Served = true;
                    cs.Order.ExitDuration = 0.75f;
                    cs.Order.ExitTimer = 0.75f;
                    SpawnCustomerHearts(liveCustomerX, cs.WorldY);
                }
                else
                {
                    var nextCust = _customerQueue.Find(c => !c.Served && c.Dish == orderDish.Value);
                    if (nextCust != null) nextCust.Served = true;
                }

                _audio.PlayOrderUp();
                SpawnShockwaveRing(dstLayout.Cx, (dstLayout.TopY + dstLayout.BottomY) * 0.5f, dishTheme.TrayBorder, 120f, 0.45f);
                SpawnParticles(dstLayout.Cx, (dstLayout.TopY + dstLayout.BottomY) * 0.5f, BistroUiFactory.Hex("#FACC15"), 14, useStars: true);
                SpawnFloatingLabel("ORDER UP!", dstLayout.Cx, dstLayout.TopY - 12f, BistroUiFactory.Hex("#16A34A"), 1.25f);

                // Unlock VIP Reserved Trays
                bool unlockedAny = false;
                for (int tIdx = 0; tIdx < _trays.Count; tIdx++)
                {
                    var tr = _trays[tIdx];
                    if (tr.LockCount > 0)
                    {
                        tr.LockCount--;
                        if (tr.LockCount == 0)
                        {
                            unlockedAny = true;
                            if (tIdx < currentLayout.Trays.Count)
                            {
                                var tPos = currentLayout.Trays[tIdx];
                                float midY = (tPos.TopY + tPos.BottomY) * 0.5f;
                                SpawnShockwaveRing(tPos.Cx, midY, BistroUiFactory.Hex("#FACC15"), 110f, 0.45f);
                                SpawnParticles(tPos.Cx, midY, BistroUiFactory.Hex("#FACC15"), 16, useStars: true);
                                SpawnFloatingLabel("UNLOCKED!", tPos.Cx, tPos.TopY - 12f, BistroUiFactory.Hex("#CA8A04"), 1.15f);
                            }
                        }
                    }
                }
                if (unlockedAny) StartCoroutine(PlayDelayedUnlock(0.18f));
            }

            // Reveal exposed Silver Dome Cloches ('?')
            var revealed = BistroRules.RevealExposedCloches(_trays);
            if (revealed.Count > 0)
            {
                var afterLayout = ComputeLayout();
                _audio.PlayReveal();
                for (int i = 0; i < revealed.Count; i++)
                {
                    var rev = revealed[i];
                    if (rev.TrayIndex < afterLayout.Trays.Count && rev.SlotIndex < afterLayout.Trays[rev.TrayIndex].Slots.Length)
                    {
                        Vector2 pos = afterLayout.Trays[rev.TrayIndex].Slots[rev.SlotIndex];
                        var theme = BistroCatalog.Dishes[rev.Dish];
                        SpawnShockwaveRing(pos.x, pos.y, BistroUiFactory.Hex("#CBD5E1"), 78f, 0.36f);
                        SpawnParticles(pos.x, pos.y, theme.Accent, 12, useStars: true);
                        SpawnFloatingLabel($"{theme.DisplayName}!", pos.x, pos.y + 16f, theme.TrayHeader, 1.0f);
                    }
                }
            }

            RefreshBoardVisuals();

            int remaining = CountRemainingOrders();
            if (remaining == 0)
            {
                StartCoroutine(TriggerVictoryDelayed());
            }
            else if (!BistroSolver.FindAnyLegalMove(_trays).HasValue)
            {
                StartCoroutine(TriggerDeadlockDelayed());
            }

            return true;
        }

        private int CountRemainingOrders()
        {
            int count = 0;
            for (int i = 0; i < _customerQueue.Count; i++)
            {
                if (!_customerQueue[i].Served) count++;
            }
            return count;
        }

        private IEnumerator PlayDelayedUnlock(float delay)
        {
            yield return new WaitForSeconds(delay);
            _audio.PlayUnlock();
        }

        private IEnumerator TriggerVictoryDelayed()
        {
            yield return new WaitForSeconds(0.78f);
            if (!_levelFailed && CountRemainingOrders() == 0 && _modals.CurrentModal == BistroModalController.ModalType.None)
            {
                _audio.PlayVictory();
                SpawnConfetti();
                _modals.ShowVictory(_levelNum, _moves);

                if (_completedSet.Add(_levelNum))
                {
                    _saveData.CompletedLevels = new List<int>(_completedSet);
                    BistroSaveSystem.Save(_saveData);
                }
            }
        }

        private IEnumerator TriggerDeadlockDelayed()
        {
            yield return new WaitForSeconds(0.42f);
            if (!_levelFailed &&
                !BistroSolver.FindAnyLegalMove(_trays).HasValue &&
                CountRemainingOrders() > 0 &&
                _modals.CurrentModal == BistroModalController.ModalType.None)
            {
                _audio.PlayDeadlock();
                _modals.ShowDeadlock(_extraPrepAdded);
            }
        }

        private void TriggerLevelFailed(CustomerOrderState timedOutOrder, CustomerSlotLayout slot)
        {
            if (_levelFailed) return;
            _levelFailed = true;
            StopAllCoroutines();

            _dragging = null;
            _selectedTrayId = null;
            _hint = null;
            _downTrayId = null;
            ClearSnapBack(refresh: false);
            RefreshBoardVisuals();

            _audio.PlayLevelFailed();
            SpawnShockwaveRing(slot.X, slot.WorldY - 12f, BistroUiFactory.Hex("#E03131"), 110f, 0.45f);
            SpawnFloatingLabel("TIME'S UP!", slot.X, slot.WorldY - 56f, BistroUiFactory.Hex("#DC2626"), 1.3f);
            _modals.ShowFailed(_levelNum, timedOutOrder.Dish);
        }

        private void HandleUndo()
        {
            ClearSnapBack(refresh: false);
            if (_history.Count == 0)
            {
                ShowToast("Nothing to undo!", 1.2f);
                _audio.PlayInvalid();
                return;
            }
            var snap = _history[_history.Count - 1];
            _history.RemoveAt(_history.Count - 1);

            _trays = snap.Trays;
            _customerQueue = snap.CustomerQueue;
            _moves = snap.Moves;
            _extraPrepAdded = snap.ExtraPrepAdded;
            _dragging = null;
            _selectedTrayId = null;
            _hint = null;
            _modals.Hide();
            _audio.PlayUndo();
            for (int i = 0; i < _customerPool.Count; i++) _customerPool[i].ResetPositionTracking();
            RefreshBoardVisuals(snapCustomerPositions: true);
        }

        private void HandleHint()
        {
            int remaining = CountRemainingOrders();
            if (remaining == 0) return;

            var res = BistroSolver.SolveBistro(_trays, remaining, 12000);
            if (res.Solvable && res.HintMove.HasValue)
            {
                _hint = res.HintMove.Value;
                _hintTimer = 3.6f;
                _audio.PlayHint();
                ShowToast("Chef's Hint: Follow the golden star!", 2.2f);
                RefreshBoardVisuals();
            }
            else
            {
                var anyMove = BistroSolver.FindAnyLegalMove(_trays);
                if (anyMove.HasValue)
                {
                    _hint = anyMove.Value;
                    _hintTimer = 3.6f;
                    _audio.PlayHint();
                    ShowToast("Try this move or use Undo / + Prep Tray!", 2.3f);
                    RefreshBoardVisuals();
                }
                else
                {
                    _audio.PlayDeadlock();
                    _modals.ShowDeadlock(_extraPrepAdded);
                }
            }
        }

        private void HandleAddPrepTray()
        {
            if (_extraPrepAdded)
            {
                ShowToast("Extra Steel Prep Tray already added!", 1.6f);
                _audio.PlayInvalid();
                return;
            }
            SaveSnapshot();
            int maxId = 0;
            for (int i = 0; i < _trays.Count; i++) maxId = Mathf.Max(maxId, _trays[i].Id);

            _trays.Add(new TrayState
            {
                Id = maxId + 1,
                TargetDish = null,
                Capacity = 4,
                LockCount = 0,
                IsExtra = true,
                Items = new List<DishItemState>(4)
            });
            _extraPrepAdded = true;
            _modals.Hide();
            _audio.PlayPrepSpawn();
            ShowToast("Added an extra Steel Prep Tray!", 2.0f);
            RefreshBoardVisuals();

            int newIdx = _layout.Trays.Count - 1;
            if (newIdx >= 0 && newIdx < _trayPool.Count)
            {
                var tL = _layout.Trays[newIdx];
                _trayPool[newIdx].TriggerSpawnPop();
                SpawnShockwaveRing(tL.Cx, (tL.TopY + tL.BottomY) * 0.5f, BistroUiFactory.Hex("#94A3B8"), 100f, 0.40f);
                SpawnParticles(tL.Cx, (tL.TopY + tL.BottomY) * 0.5f, BistroUiFactory.Hex("#CBD5E1"), 12, useStars: true);
            }
        }

        private void OnButtonAction(string id)
        {
            if (id == "undo") HandleUndo();
            else if (id == "hint") HandleHint();
            else if (id == "addPrep") HandleAddPrepTray();
            else if (id == "restart")
            {
                _audio.PlayClick();
                StartLevel(_levelNum);
            }
            else if (id == "levels")
            {
                _audio.PlayClick();
                _modals.ShowLevels(_levelNum, _completedSet);
            }
            else if (id == "howto")
            {
                _audio.PlayClick();
                _modals.ShowHowTo();
            }
            else if (id == "mute")
            {
                _audio.ToggleMute();
                _audio.PlayClick();
                RefreshBoardVisuals();
            }
            else if (id == "closeModal")
            {
                _audio.PlayClick();
                _modals.Hide();
            }
            else if (id == "nextLevel")
            {
                _audio.PlayClick();
                int next = _levelNum < BistroCatalog.TotalLevels ? _levelNum + 1 : 1;
                StartLevel(next);
            }
            else if (id.StartsWith("pickLevel_") && int.TryParse(id.Substring("pickLevel_".Length), out int lvl))
            {
                _audio.PlayClick();
                StartLevel(lvl);
            }
        }

        // =====================================================================
        // 5. UNIFIED POINTER & KEYBOARD INPUT (New Input System Compatible)
        // =====================================================================
        private Vector2 ScreenToFrameTopDown(Vector2 screenPos)
        {
            Camera cam = (_rootCanvas != null && _rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay) ? _rootCanvas.worldCamera : null;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_portraitFrame, screenPos, cam, out Vector2 localCenter);
            return new Vector2(localCenter.x + _frameW * 0.5f, _frameH * 0.5f - localCenter.y);
        }

        private int HitTrayIndex(Vector2 pt)
        {
            for (int i = 0; i < _layout.Trays.Count; i++)
            {
                if (_layout.Trays[i].HitBox.Contains(pt)) return i;
            }
            return -1;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_modals.CurrentModal != BistroModalController.ModalType.None) return;

            ClearSnapBack(refresh: true);

            Vector2 pt = ScreenToFrameTopDown(eventData.position);
            if (pt.y < _layout.TopBarTotalH || pt.y > _frameH - _layout.BottomBarTotalH) return;
            _downPos = pt;

            int hitIdx = HitTrayIndex(pt);
            if (hitIdx < 0)
            {
                _selectedTrayId = null;
                RefreshBoardVisuals();
                return;
            }

            var tLayout = _layout.Trays[hitIdx];
            _downTrayId = tLayout.Tray.Id;

            if (_selectedTrayId.HasValue && _selectedTrayId.Value != tLayout.Tray.Id)
            {
                if (PerformMove(_selectedTrayId.Value, tLayout.Tray.Id))
                {
                    _downTrayId = null;
                    return;
                }
            }

            var maybeStack = BistroRules.GetMovableStack(tLayout.Tray);
            if (maybeStack.HasValue)
            {
                var stack = maybeStack.Value;
                var draggedItems = tLayout.Tray.Items.GetRange(stack.StartIndex, stack.Count);
                Vector2 anchorSlot = stack.StartIndex < tLayout.Slots.Length ? tLayout.Slots[stack.StartIndex] : pt;

                _dragging = new DragSession
                {
                    FromTrayId = tLayout.Tray.Id,
                    StartIndex = stack.StartIndex,
                    Items = draggedItems,
                    X = anchorSlot.x,
                    Y = anchorSlot.y,
                    OffsetX = anchorSlot.x - pt.x,
                    OffsetY = anchorSlot.y - pt.y
                };
                _audio.PlayPickup(draggedItems.Count);
                RefreshBoardVisuals();
            }
            else if (tLayout.Tray.LockCount > 0)
            {
                _shakeTimers[tLayout.Tray.Id] = 0.3f;
                _audio.PlayInvalid();
                ShowToast($"VIP Tray locked! Serve {tLayout.Tray.LockCount} more order{(tLayout.Tray.LockCount > 1 ? "s" : "")}.", 1.8f);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_dragging.HasValue) return;
            Vector2 pt = ScreenToFrameTopDown(eventData.position);
            var drag = _dragging.Value;
            drag.X = pt.x + drag.OffsetX;
            drag.Y = pt.y + drag.OffsetY;
            _dragging = drag;
            RefreshDraggedIcons();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_dragging.HasValue && !_downTrayId.HasValue) return;
            Vector2 pt = ScreenToFrameTopDown(eventData.position);

            if (_dragging.HasValue)
            {
                var drag = _dragging.Value;
                _dragging = null;

                float movedDist = _downPos.HasValue ? Vector2.Distance(pt, _downPos.Value) : 999f;
                if (movedDist < 12f)
                {
                    bool selecting = !_selectedTrayId.HasValue || _selectedTrayId.Value != drag.FromTrayId;
                    _selectedTrayId = selecting ? drag.FromTrayId : (int?)null;
                    if (selecting) _audio.PlaySelect();
                    _downTrayId = null;
                    RefreshBoardVisuals();
                    return;
                }

                int targetIdx = HitTrayIndex(new Vector2(drag.X, drag.Y));
                if (targetIdx < 0) targetIdx = HitTrayIndex(pt);

                if (targetIdx >= 0 && _layout.Trays[targetIdx].Tray.Id != drag.FromTrayId)
                {
                    if (!PerformMove(drag.FromTrayId, _layout.Trays[targetIdx].Tray.Id))
                    {
                        _selectedTrayId = null;
                        StartSnapBack(drag);
                    }
                }
                else
                {
                    StartSnapBack(drag);
                }
            }
            _downTrayId = null;
        }

        private void StartSnapBack(DragSession drag)
        {
            ClearSnapBack(refresh: false);

            int srcIdx = _layout.Trays.FindIndex(t => t.Tray.Id == drag.FromTrayId);
            if (srcIdx < 0)
            {
                RefreshBoardVisuals();
                return;
            }

            var srcLayout = _layout.Trays[srcIdx];
            float iconSize = _layout.ItemRadius * 2.85f;
            float stepY = _layout.ItemRadius * 1.92f;
            var animItems = new List<(DishType, Vector2, Vector2, Image)>(drag.Items.Count);

            for (int i = 0; i < drag.Items.Count; i++)
            {
                Vector2 startPos = new Vector2(drag.X, drag.Y + i * stepY);
                int slotIdx = drag.StartIndex + i;
                Vector2 endPos = slotIdx < srcLayout.Slots.Length ? srcLayout.Slots[slotIdx] : new Vector2(srcLayout.Cx, srcLayout.BottomY);

                var img = BistroUiFactory.CreateImage($"SnapBack_{i}", _dragLayer, _sprites.GetDishSprite(drag.Items[i].Dish, false), Color.white);
                BistroUiFactory.SetTopCenter(img.rectTransform, startPos.x, startPos.y, iconSize * 1.09f, iconSize * 1.09f);
                animItems.Add((drag.Items[i].Dish, startPos, endPos, img));
            }

            _snapBack = new SnapBackAnim
            {
                FromTrayId = drag.FromTrayId,
                StartIndex = drag.StartIndex,
                Items = animItems,
                Elapsed = 0f,
                Duration = 0.16f
            };

            RefreshBoardVisuals();
        }

        // =====================================================================
        // 6. PARTICLES, SHOCKWAVES, HEARTS, LABELS, TOAST & UPDATE
        // =====================================================================
        private void ShowToast(string text, float duration)
        {
            _toastText.text = text;
            _toastTimer = duration;
            _toastRt.gameObject.SetActive(true);
        }

        private void SpawnCustomerHearts(float x, float worldY)
        {
            // Heart burst above happy customer
            Color[] heartColors = { BistroUiFactory.Hex("#F43F5E"), BistroUiFactory.Hex("#EC4899"), BistroUiFactory.Hex("#FB7185") };
            for (int i = 0; i < 6; i++)
            {
                var img = BistroUiFactory.CreateImage("Heart", _effectsLayer, _sprites.HeartSprite, heartColors[i % heartColors.Length]);
                float sz = Random.Range(10f, 15f);
                BistroUiFactory.SetTopCenter(img.rectTransform, x + Random.Range(-18f, 18f), worldY - 8f, sz, sz);
                _particles.Add(new ParticleAnim
                {
                    Pos = new Vector2(x + Random.Range(-18f, 18f), worldY - 8f),
                    Vel = new Vector2(Random.Range(-35f, 35f), Random.Range(-110f, -65f)),
                    Gravity = 30f,
                    SpinSpeed = Random.Range(-120f, 120f),
                    Life = Random.Range(0.55f, 0.85f),
                    MaxLife = 0.85f,
                    Img = img
                });
            }
        }

        private void SpawnShockwaveRing(float x, float y, Color color, float maxSize, float duration)
        {
            var img = BistroUiFactory.CreateImage("Ring", _effectsLayer, _sprites.RingSprite, color);
            BistroUiFactory.SetTopCenter(img.rectTransform, x, y, maxSize, maxSize);
            img.rectTransform.localScale = new Vector3(0.2f, 0.2f, 1f);
            _shockwaves.Add(new ShockwaveAnim
            {
                MaxSize = maxSize,
                Elapsed = 0f,
                Duration = duration,
                BaseColor = color,
                Img = img
            });
        }

        private void SpawnParticles(float x, float y, Color color, int count, bool useStars)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (Mathf.PI * 2f * i) / count + Random.Range(-0.25f, 0.25f);
                float speed = Random.Range(45f, 150f);
                float radius = useStars ? Random.Range(5f, 8.5f) : Random.Range(3f, 6.5f);

                Sprite sp = (useStars && i % 2 == 0) ? _sprites.StarSprite : _sprites.CircleWhite;
                var img = BistroUiFactory.CreateImage("Spark", _effectsLayer, sp, color);
                BistroUiFactory.SetTopCenter(img.rectTransform, x, y, radius * 2f, radius * 2f);

                float life = Random.Range(0.45f, 0.72f);
                _particles.Add(new ParticleAnim
                {
                    Pos = new Vector2(x, y),
                    Vel = new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed - 25f),
                    Gravity = 0f,
                    SpinSpeed = useStars ? Random.Range(-260f, 260f) : 0f,
                    Life = life,
                    MaxLife = 0.72f,
                    Img = img
                });
            }
        }

        private void SpawnConfetti()
        {
            Color[] colors =
            {
                BistroUiFactory.Hex("#E03131"), BistroUiFactory.Hex("#D97706"),
                BistroUiFactory.Hex("#16A34A"), BistroUiFactory.Hex("#F43F5E"),
                BistroUiFactory.Hex("#7E22CE"), BistroUiFactory.Hex("#FACC15"),
                BistroUiFactory.Hex("#0284C7")
            };

            for (int i = 0; i < 75; i++)
            {
                float x = _frameW * Random.Range(0.12f, 0.88f);
                float y = _frameH * 0.34f;
                float r = Random.Range(4.5f, 9f);
                Sprite sp = (i % 3 == 0) ? _sprites.StarSprite : _sprites.CircleWhite;

                var img = BistroUiFactory.CreateImage("Confetti", _effectsLayer, sp, colors[i % colors.Length]);
                BistroUiFactory.SetTopCenter(img.rectTransform, x, y, r * 2f, r * 2f);

                _particles.Add(new ParticleAnim
                {
                    Pos = new Vector2(x, y),
                    Vel = new Vector2(Random.Range(-185f, 185f), Random.Range(-450f, -190f)),
                    Gravity = 420f,
                    SpinSpeed = Random.Range(-360f, 360f),
                    Life = Random.Range(1.7f, 2.5f),
                    MaxLife = 2.5f,
                    Img = img
                });
            }
        }

        private void SpawnFloatingLabel(string text, float x, float y, Color color, float duration)
        {
            var lbl = BistroUiFactory.CreateText("FloatLabel", _effectsLayer, text, 17, color, FontStyle.Bold);
            BistroUiFactory.SetTopCenter(lbl.rectTransform, x, y, 180f, 30f);
            var outline = lbl.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(1.8f, -1.8f);

            _floatingLabels.Add(new FloatingLabelAnim
            {
                Pos = new Vector2(x, y),
                Timer = duration,
                Label = lbl
            });
        }

        private void Update()
        {
            if (SyncFrameMetrics())
            {
                RefreshBoardVisuals();
            }

            float dt = Mathf.Min(0.05f, Time.deltaTime);
            _time += dt;

            // Keyboard Shortcuts (New Input System)
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.rKey.wasPressedThisFrame)
                {
                    StartLevel(_levelNum);
                }
                else if (_modals.CurrentModal == BistroModalController.ModalType.None)
                {
                    if (kb.zKey.wasPressedThisFrame) HandleUndo();
                    else if (kb.hKey.wasPressedThisFrame) HandleHint();
                }
            }

            // Toast
            if (_toastTimer > 0f)
            {
                _toastTimer -= dt;
                if (_toastTimer <= 0f) _toastRt.gameObject.SetActive(false);
                else _toastGroup.alpha = Mathf.Clamp01(_toastTimer * 2.2f);
            }

            // Hint Star Animation
            if (_hint.HasValue)
            {
                _hintTimer -= dt;
                if (_hintTimer <= 0f)
                {
                    _hint = null;
                    _hintStarRt.gameObject.SetActive(false);
                    RefreshBoardVisuals();
                }
                else
                {
                    int srcIdx = _layout.Trays.FindIndex(l => l.Tray.Id == _hint.Value.FromTrayId);
                    int dstIdx = _layout.Trays.FindIndex(l => l.Tray.Id == _hint.Value.ToTrayId);
                    if (srcIdx >= 0 && dstIdx >= 0)
                    {
                        var srcL = _layout.Trays[srcIdx];
                        var dstL = _layout.Trays[dstIdx];
                        float p = (Mathf.Sin(_time * 5.2f) + 1f) * 0.5f;
                        float sx = srcL.Cx, sy = srcL.BottomY - 12f;
                        float ex = dstL.Cx, ey = dstL.BottomY - 12f;
                        float cx = sx + (ex - sx) * p;
                        float cy = sy + (ey - sy) * p + Mathf.Sin(p * Mathf.PI) * 24f;
                        _hintStarRt.gameObject.SetActive(true);
                        BistroUiFactory.SetTopCenter(_hintStarRt, cx, cy, 26f, 26f);
                    }
                }
            }
            else if (_hintStarRt.gameObject.activeSelf)
            {
                _hintStarRt.gameObject.SetActive(false);
            }

            // Shakes & Glows
            if (_shakeTimers.Count > 0)
            {
                var keys = new List<int>(_shakeTimers.Keys);
                foreach (int k in keys)
                {
                    _shakeTimers[k] -= dt;
                    if (_shakeTimers[k] <= 0f) _shakeTimers.Remove(k);
                }
            }

            if (_glowTimers.Count > 0)
            {
                var keys = new List<int>(_glowTimers.Keys);
                foreach (int k in keys)
                {
                    _glowTimers[k] -= dt;
                    if (_glowTimers[k] <= 0f) _glowTimers.Remove(k);
                }
                RefreshBoardVisuals();
            }

            // Customers & Trays frame animations + Customer Patience Timers + In-Seat Exit Timers
            bool timersActive = !_levelFailed && _modals.CurrentModal == BistroModalController.ModalType.None && CountRemainingOrders() > 0;
            float minUrgentRemaining = float.MaxValue;
            CustomerOrderState timedOutOrder = null;
            CustomerSlotLayout timedOutSlot = default;
            bool anyCustomerFinishedExit = false;

            for (int i = 0; i < _layout.Customers.Count && i < _customerPool.Count; i++)
            {
                var slot = _layout.Customers[i];
                var order = slot.Order;

                if (order.Served && order.ExitTimer > 0f)
                {
                    order.ExitTimer = Mathf.Max(0f, order.ExitTimer - dt);
                    if (order.ExitTimer <= 0f)
                    {
                        anyCustomerFinishedExit = true;
                    }
                }
                else if (timersActive && !order.Served && order.MaxTime > 0f)
                {
                    order.TimeRemaining = Mathf.Max(0f, order.TimeRemaining - dt);
                    _customerPool[i].UpdateTimerDisplay(order.TimeRemaining, order.MaxTime);
                    if (order.TimeRemaining < minUrgentRemaining)
                    {
                        minUrgentRemaining = order.TimeRemaining;
                    }
                    if (order.TimeRemaining <= 0f && timedOutOrder == null)
                    {
                        timedOutOrder = order;
                        timedOutSlot = slot;
                    }
                }

                _customerPool[i].TickAnimation(dt, _time, order.ExitTimer);
            }

            if (anyCustomerFinishedExit)
            {
                RefreshBoardVisuals();
            }

            if (timedOutOrder != null)
            {
                TriggerLevelFailed(timedOutOrder, timedOutSlot);
            }
            else if (timersActive && minUrgentRemaining > 0f && minUrgentRemaining <= 5f)
            {
                int sec = Mathf.CeilToInt(minUrgentRemaining);
                if (sec != _lastTickSec)
                {
                    _lastTickSec = sec;
                    _audio.PlayTimerTick();
                }
            }
            else
            {
                _lastTickSec = -1;
            }

            for (int i = 0; i < _layout.Trays.Count && i < _trayPool.Count; i++)
            {
                int tid = _layout.Trays[i].Tray.Id;
                _shakeTimers.TryGetValue(tid, out float st);
                _trayPool[i].TickAnimation(dt, _time, st);
            }

            // Snap-back animation when dropped on invalid tray or empty space
            if (_snapBack != null)
            {
                _snapBack.Elapsed += dt;
                float t = Mathf.Clamp01(_snapBack.Elapsed / _snapBack.Duration);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                float iconSize = _layout.ItemRadius * 2.85f * Mathf.Lerp(1.09f, 1.0f, ease);

                for (int i = 0; i < _snapBack.Items.Count; i++)
                {
                    var item = _snapBack.Items[i];
                    Vector2 pos = Vector2.Lerp(item.startPos, item.endPos, ease);
                    BistroUiFactory.SetTopCenter(item.img.rectTransform, pos.x, pos.y, iconSize, iconSize);
                }

                if (t >= 1f)
                {
                    ClearSnapBack(refresh: true);
                }
            }

            // Flying Orders + Sparkle Trail (track live customer X even during seat reflow slide)
            for (int i = _flyingOrders.Count - 1; i >= 0; i--)
            {
                var fo = _flyingOrders[i];
                if (fo.TargetCustomerId >= 0)
                {
                    for (int pIdx = 0; pIdx < _customerPool.Count; pIdx++)
                    {
                        var cv = _customerPool[pIdx];
                        if (cv.gameObject.activeSelf && cv.BoundCustomerId == fo.TargetCustomerId)
                        {
                            fo.TargetPos = new Vector2(cv.CurrentCx, fo.TargetPos.y);
                            break;
                        }
                    }
                }
                fo.Progress += dt * 2.35f;
                fo.TrailAccum += dt;
                float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(fo.Progress), 3f);

                bool emitTrail = fo.TrailAccum >= 0.045f;
                if (emitTrail) fo.TrailAccum = 0f;

                Color trailColor = BistroCatalog.Dishes[fo.Dish].Accent;
                for (int idx = 0; idx < fo.Items.Count; idx++)
                {
                    var item = fo.Items[idx];
                    float st = Mathf.Clamp01((ease - idx * 0.05f) / 0.85f);
                    float curX = Mathf.Lerp(item.startPos.x, fo.TargetPos.x, st);
                    float curY = Mathf.Lerp(item.startPos.y, fo.TargetPos.y, st) - Mathf.Sin(st * Mathf.PI) * 35f;
                    float sz = _layout.ItemRadius * 2.85f * (1f - st * 0.35f);
                    BistroUiFactory.SetTopCenter(item.img.rectTransform, curX, curY, sz, sz);

                    if (emitTrail && idx == 0 && st > 0.05f && st < 0.95f)
                    {
                        SpawnParticles(curX, curY, trailColor, 2, useStars: true);
                    }
                }

                if (fo.Progress >= 1f)
                {
                    foreach (var item in fo.Items) Destroy(item.img.gameObject);
                    _flyingOrders.RemoveAt(i);
                }
            }

            // Shockwaves
            for (int i = _shockwaves.Count - 1; i >= 0; i--)
            {
                var sw = _shockwaves[i];
                sw.Elapsed += dt;
                float t = Mathf.Clamp01(sw.Elapsed / sw.Duration);
                if (t >= 1f)
                {
                    Destroy(sw.Img.gameObject);
                    _shockwaves.RemoveAt(i);
                }
                else
                {
                    float ease = 1f - Mathf.Pow(1f - t, 2f);
                    float sc = Mathf.Lerp(0.22f, 1.0f, ease);
                    sw.Img.rectTransform.localScale = new Vector3(sc, sc, 1f);
                    Color c = sw.BaseColor;
                    c.a = (1f - t) * 0.85f;
                    sw.Img.color = c;
                }
            }

            // Particles
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.Pos += p.Vel * dt;
                if (p.Gravity > 0f) p.Vel.y += p.Gravity * dt;
                p.Life -= dt;

                if (p.Life <= 0f)
                {
                    Destroy(p.Img.gameObject);
                    _particles.RemoveAt(i);
                }
                else
                {
                    var c = p.Img.color;
                    c.a = Mathf.Clamp01(p.Life / p.MaxLife);
                    p.Img.color = c;
                    p.Img.rectTransform.anchoredPosition = new Vector2(p.Pos.x, -p.Pos.y);
                    if (p.SpinSpeed != 0f)
                    {
                        p.Img.rectTransform.Rotate(0f, 0f, p.SpinSpeed * dt);
                    }
                }
            }

            // Floating Labels
            for (int i = _floatingLabels.Count - 1; i >= 0; i--)
            {
                var fl = _floatingLabels[i];
                fl.Pos.y -= 28f * dt;
                fl.Timer -= dt;

                if (fl.Timer <= 0f)
                {
                    Destroy(fl.Label.gameObject);
                    _floatingLabels.RemoveAt(i);
                }
                else
                {
                    var c = fl.Label.color;
                    c.a = Mathf.Clamp01(fl.Timer * 1.5f);
                    fl.Label.color = c;
                    fl.Label.rectTransform.anchoredPosition = new Vector2(fl.Pos.x, -fl.Pos.y);
                }
            }
        }
    }
}
