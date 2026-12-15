using BistroSort.Core;
using BistroSort.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace BistroSort.UI
{
    public sealed class BistroTrayView : MonoBehaviour
    {
        private RectTransform _rt;
        private RectTransform _visualRt;
        private Image _highlightHalo;
        private Image _shadowImg;
        private Image _bodyImg;
        private Image _uWallImg;
        private Image _bottomLipImg;
        private readonly Image[] _slotGuides = new Image[4];
        private readonly Image[] _dishIcons = new Image[4];
        private readonly float[] _slotBounceTimers = new float[4];

        // Header tag
        private RectTransform _tagRt;
        private Image _tagBg;
        private Image _tagBorder;
        private Image _tagIcon;
        private Text _tagText;

        // VIP Lock overlay
        private RectTransform _lockRoot;
        private Image _lockDarkFill;
        private Image _lockRibbon;
        private Image _lockRibbonRim;
        private Image _lockBadge;
        private Image _lockBadgeRim;
        private Image _lockIcon;
        private Text _lockText;

        private BistroVectorSprites _sprites;
        private TrayState _tray;
        private float _itemRadius;
        private float _spawnPopTimer;
        private readonly Vector2[] _slotLocalPositions = new Vector2[4];
        private readonly bool[] _itemSelected = new bool[4];

        public int TrayId => _tray != null ? _tray.Id : -1;

        public void Initialize(BistroVectorSprites sprites)
        {
            _sprites = sprites;
            _rt = GetComponent<RectTransform>();
            _visualRt = BistroUiFactory.CreateRect("Visual", _rt);
            BistroUiFactory.Stretch(_visualRt);

            _highlightHalo = BistroUiFactory.CreateImage("Halo", _visualRt, sprites.TrayDashedHighlightSprite, Color.clear, Image.Type.Sliced, false);
            _shadowImg = BistroUiFactory.CreateImage("Shadow", _visualRt, sprites.TrayBodySprite, new Color(61f / 255f, 41f / 255f, 26f / 255f, 0.12f), Image.Type.Sliced, false);
            _bodyImg = BistroUiFactory.CreateImage("Body", _visualRt, sprites.TrayBodySprite, Color.white, Image.Type.Sliced, false);
            _uWallImg = BistroUiFactory.CreateImage("Wall", _visualRt, sprites.TrayUWallSprite, Color.gray, Image.Type.Sliced, false);
            _bottomLipImg = BistroUiFactory.CreateImage("BottomLip", _visualRt, sprites.TrayDashedLipSprite, Color.gray, Image.Type.Simple, false);

            for (int i = 0; i < 4; i++)
            {
                _slotGuides[i] = BistroUiFactory.CreateImage($"Guide_{i}", _visualRt, sprites.CircleWhite, new Color(1f, 1f, 1f, 0.68f), Image.Type.Simple, false);
            }

            for (int i = 0; i < 4; i++)
            {
                _dishIcons[i] = BistroUiFactory.CreateImage($"Dish_{i}", _visualRt, null, Color.white, Image.Type.Simple, false);
                _dishIcons[i].gameObject.SetActive(false);
            }

            // Header Tag
            _tagBg = BistroUiFactory.CreateImage("HeaderTag", _visualRt, sprites.PillWhite, Color.red, Image.Type.Sliced, false);
            _tagRt = _tagBg.rectTransform;
            _tagBorder = BistroUiFactory.CreateImage("HeaderBorder", _tagRt, sprites.PillBorder, Color.white, Image.Type.Sliced, false);
            BistroUiFactory.Stretch(_tagBorder.rectTransform);
            _tagIcon = BistroUiFactory.CreateImage("HeaderIcon", _tagRt, null, Color.white, Image.Type.Simple, false);

            _tagText = BistroUiFactory.CreateText("HeaderLabel", _tagRt, "PREP", 9, Color.white, FontStyle.Bold, TextAnchor.MiddleLeft);
            _tagText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _tagText.verticalOverflow = VerticalWrapMode.Truncate;
            _tagText.resizeTextForBestFit = true;
            _tagText.resizeTextMinSize = 6;
            _tagText.resizeTextMaxSize = 10;

            // VIP Lock Overlay
            _lockRoot = BistroUiFactory.CreateRect("LockOverlay", _visualRt);
            _lockDarkFill = BistroUiFactory.CreateImage("DarkTint", _lockRoot, sprites.TrayBodySprite, new Color(30f / 255f, 41f / 255f, 59f / 255f, 0.42f), Image.Type.Sliced, false);
            BistroUiFactory.Stretch(_lockDarkFill.rectTransform);

            _lockRibbonRim = BistroUiFactory.CreateImage("RibbonRim", _lockRoot, null, BistroUiFactory.Hex("#FFE4E6"), Image.Type.Simple, false);
            _lockRibbon = BistroUiFactory.CreateImage("Ribbon", _lockRoot, null, BistroUiFactory.Hex("#E11D48"), Image.Type.Simple, false);

            _lockBadgeRim = BistroUiFactory.CreateImage("BadgeRim", _lockRoot, sprites.CircleWhite, BistroUiFactory.Hex("#713F12"), Image.Type.Simple, false);
            _lockBadge = BistroUiFactory.CreateImage("Badge", _lockBadgeRim.rectTransform, sprites.CircleWhite, BistroUiFactory.Hex("#FACC15"), Image.Type.Simple, false);
            BistroUiFactory.Stretch(_lockBadge.rectTransform, 2f, 2f);

            _lockIcon = BistroUiFactory.CreateImage("LockIcon", _lockBadge.rectTransform, sprites.LockIcon, Color.white, Image.Type.Simple, false);
            _lockText = BistroUiFactory.CreateText("LockCount", _lockBadge.rectTransform, "1", 12, BistroUiFactory.Hex("#3D291A"), FontStyle.Bold, TextAnchor.MiddleCenter);
        }

        public void TriggerDropBounce(int startSlotIdx, int count)
        {
            for (int i = startSlotIdx; i < startSlotIdx + count && i < 4; i++)
            {
                if (i >= 0) _slotBounceTimers[i] = 0.24f;
            }
        }

        public void TriggerSpawnPop()
        {
            _spawnPopTimer = 0.28f;
        }

        public void Bind(
            TrayState tray,
            float cx,
            float topY,
            float bottomY,
            float trayW,
            float itemRadius,
            Vector2[] slotWorldTopDownPositions,
            bool isValidDrop,
            bool isHintSrc,
            bool isHintDst,
            float glowAlpha,
            int draggedFromTrayId,
            int draggedStartIndex,
            int selectedTrayId)
        {
            _tray = tray;
            _itemRadius = itemRadius;

            float h = bottomY - topY;
            BistroUiFactory.SetTopCenter(_rt, cx, (topY + bottomY) * 0.5f, trayW, h);

            var theme = tray.TargetDish.HasValue ? BistroCatalog.Dishes[tray.TargetDish.Value] : BistroCatalog.PrepTrayTheme;

            // Halo
            float haloW = trayW * 1.12f + 10f;
            float haloH = h + 28f;
            _highlightHalo.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            _highlightHalo.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            _highlightHalo.rectTransform.sizeDelta = new Vector2(haloW, haloH);
            _highlightHalo.rectTransform.anchoredPosition = new Vector2(0f, 4f);

            if (glowAlpha > 0f)
            {
                _highlightHalo.gameObject.SetActive(true);
                _highlightHalo.color = new Color(22f / 255f, 163f / 255f, 74f / 255f, glowAlpha);
            }
            else if (isValidDrop)
            {
                _highlightHalo.gameObject.SetActive(true);
                _highlightHalo.color = BistroUiFactory.Hex("#16A34A");
            }
            else if (isHintDst)
            {
                _highlightHalo.gameObject.SetActive(true);
                _highlightHalo.color = BistroUiFactory.Hex("#EAB308");
            }
            else if (isHintSrc)
            {
                _highlightHalo.gameObject.SetActive(true);
                _highlightHalo.color = new Color(244f / 255f, 63f / 255f, 94f / 255f, 0.65f);
            }
            else
            {
                _highlightHalo.gameObject.SetActive(false);
            }

            // Shadow & Tray Body
            _shadowImg.rectTransform.sizeDelta = new Vector2(trayW, h);
            _shadowImg.rectTransform.anchoredPosition = new Vector2(2f, -4f);
            BistroUiFactory.Stretch(_bodyImg.rectTransform);
            _bodyImg.color = theme.TrayFill;
            BistroUiFactory.Stretch(_uWallImg.rectTransform);
            _uWallImg.color = theme.TrayBorder;

            _bottomLipImg.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            _bottomLipImg.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            _bottomLipImg.rectTransform.sizeDelta = new Vector2(Mathf.Max(12f, trayW - 12f), 4f);
            _bottomLipImg.rectTransform.anchoredPosition = Vector2.zero;
            _bottomLipImg.color = theme.Accent;

            // Slot Guides
            float centerY = (topY + bottomY) * 0.5f;
            float guideSize = itemRadius * 1.1f;
            for (int s = 0; s < 4; s++)
            {
                float localY = centerY - slotWorldTopDownPositions[s].y;
                _slotLocalPositions[s] = new Vector2(0f, localY);
                var gRt = _slotGuides[s].rectTransform;
                gRt.anchorMin = new Vector2(0.5f, 0.5f);
                gRt.anchorMax = new Vector2(0.5f, 0.5f);
                gRt.sizeDelta = new Vector2(guideSize, guideSize);
                gRt.anchoredPosition = _slotLocalPositions[s];
            }

            // Header Tag (sized cleanly so dish names never overflow the pill)
            float tagW = Mathf.Clamp(trayW * 1.04f, 56f, 74f);
            float tagH = 21f;
            _tagRt.anchorMin = new Vector2(0.5f, 1f);
            _tagRt.anchorMax = new Vector2(0.5f, 1f);
            _tagRt.sizeDelta = new Vector2(tagW, tagH);
            _tagRt.anchoredPosition = new Vector2(0f, 3f);
            _tagBg.color = theme.TrayHeader;

            if (tray.TargetDish.HasValue)
            {
                _tagIcon.gameObject.SetActive(true);
                _tagIcon.sprite = _sprites.GetDishSprite(tray.TargetDish.Value, false);
                _tagIcon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                _tagIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                _tagIcon.rectTransform.sizeDelta = new Vector2(15f, 15f);
                _tagIcon.rectTransform.anchoredPosition = new Vector2(11.5f, 0f);

                _tagText.alignment = TextAnchor.MiddleCenter;
                _tagText.text = theme.DisplayName.ToUpperInvariant();
                _tagText.rectTransform.anchorMin = new Vector2(0f, 0f);
                _tagText.rectTransform.anchorMax = new Vector2(1f, 1f);
                _tagText.rectTransform.offsetMin = new Vector2(19f, 1f);
                _tagText.rectTransform.offsetMax = new Vector2(-5f, -1f);
            }
            else
            {
                _tagIcon.gameObject.SetActive(false);
                _tagText.alignment = TextAnchor.MiddleCenter;
                _tagText.text = tray.IsExtra ? "EXTRA" : "PREP";
                _tagText.rectTransform.anchorMin = Vector2.zero;
                _tagText.rectTransform.anchorMax = Vector2.one;
                _tagText.rectTransform.offsetMin = new Vector2(4f, 1f);
                _tagText.rectTransform.offsetMax = new Vector2(-4f, -1f);
            }

            // Dish Items
            var movable = BistroRules.GetMovableStack(tray);
            float iconSize = itemRadius * 2.85f;

            for (int i = 0; i < 4; i++)
            {
                _itemSelected[i] = false;
                if (i >= tray.Items.Count || (draggedFromTrayId == tray.Id && i >= draggedStartIndex))
                {
                    _dishIcons[i].gameObject.SetActive(false);
                    continue;
                }

                var item = tray.Items[i];
                var dImg = _dishIcons[i];
                dImg.gameObject.SetActive(true);
                dImg.sprite = _sprites.GetDishSprite(item.Dish, item.Mystery);
                dImg.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                dImg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                dImg.rectTransform.sizeDelta = new Vector2(iconSize, iconSize);
                dImg.rectTransform.anchoredPosition = _slotLocalPositions[i];

                if (selectedTrayId == tray.Id && movable.HasValue && i >= movable.Value.StartIndex)
                {
                    _itemSelected[i] = true;
                }
            }

            // VIP Lock Overlay
            if (tray.LockCount > 0)
            {
                _lockRoot.gameObject.SetActive(true);
                BistroUiFactory.Stretch(_lockRoot);

                _lockRibbonRim.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                _lockRibbonRim.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                _lockRibbonRim.rectTransform.sizeDelta = new Vector2(0f, 26f);
                _lockRibbonRim.rectTransform.anchoredPosition = Vector2.zero;

                _lockRibbon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                _lockRibbon.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                _lockRibbon.rectTransform.sizeDelta = new Vector2(0f, 22f);
                _lockRibbon.rectTransform.anchoredPosition = Vector2.zero;

                _lockBadgeRim.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                _lockBadgeRim.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                _lockBadgeRim.rectTransform.sizeDelta = new Vector2(36f, 36f);
                _lockBadgeRim.rectTransform.anchoredPosition = Vector2.zero;

                _lockIcon.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                _lockIcon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                _lockIcon.rectTransform.sizeDelta = new Vector2(15f, 15f);
                _lockIcon.rectTransform.anchoredPosition = new Vector2(-6.5f, 0f);

                _lockText.text = tray.LockCount.ToString();
                _lockText.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                _lockText.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                _lockText.rectTransform.sizeDelta = new Vector2(18f, 20f);
                _lockText.rectTransform.anchoredPosition = new Vector2(7f, -0.5f);
            }
            else
            {
                _lockRoot.gameObject.SetActive(false);
            }
        }

        public void TickAnimation(float dt, float time, float shakeTimer)
        {
            float shakeX = shakeTimer > 0f ? Mathf.Sin(shakeTimer * 58f) * 5.5f : 0f;
            _visualRt.anchoredPosition = new Vector2(shakeX, 0f);

            if (_spawnPopTimer > 0f)
            {
                _spawnPopTimer = Mathf.Max(0f, _spawnPopTimer - dt);
                float t = 1f - (_spawnPopTimer / 0.28f);
                float s = t < 0.7f
                    ? Mathf.Lerp(0.45f, 1.09f, t / 0.7f)
                    : Mathf.Lerp(1.09f, 1f, (t - 0.7f) / 0.3f);
                _visualRt.localScale = new Vector3(s, s, 1f);
            }
            else
            {
                _visualRt.localScale = Vector3.one;
            }

            for (int i = 0; i < 4; i++)
            {
                if (_dishIcons[i].gameObject.activeSelf)
                {
                    float liftDown = _itemSelected[i] ? (6f + Mathf.Sin(time * 8f) * 2.5f) : 0f;
                    _dishIcons[i].rectTransform.anchoredPosition = _slotLocalPositions[i] + new Vector2(0f, -liftDown);

                    if (_slotBounceTimers[i] > 0f)
                    {
                        _slotBounceTimers[i] = Mathf.Max(0f, _slotBounceTimers[i] - dt);
                        float t = 1f - (_slotBounceTimers[i] / 0.24f);
                        float sc = t < 0.5f
                            ? Mathf.Lerp(1.22f, 0.93f, t * 2f)
                            : Mathf.Lerp(0.93f, 1f, (t - 0.5f) * 2f);
                        _dishIcons[i].rectTransform.localScale = new Vector3(sc, sc, 1f);
                    }
                    else
                    {
                        _dishIcons[i].rectTransform.localScale = Vector3.one;
                    }
                }
            }
        }
    }
}
