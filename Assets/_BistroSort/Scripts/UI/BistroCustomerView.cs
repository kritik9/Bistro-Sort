using BistroSort.Core;
using BistroSort.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace BistroSort.UI
{
    public sealed class BistroCustomerView : MonoBehaviour
    {
        private const float PortraitBaseLocalY = -20f;
        private const float BubbleBaseLocalY = 29f;
        private const float TimerBaseLocalY = 64f;

        private RectTransform _rt;
        private Image _portraitImg;
        private RectTransform _portraitRt;
        private Image _bubbleBg;
        private Image _bubbleBorder;
        private Image _bubbleTail;
        private Image _dishIcon;
        private Text _countText;
        private readonly Image[] _pips = new Image[4];

        // Patience timer UI
        private GameObject _timerRoot;
        private RectTransform _timerRootRt;
        private Image _timerUrgentGlow;
        private Image _timerPillBg;
        private Image _timerPillBorder;
        private RectTransform _timerTrackRt;
        private RectTransform _timerFillMaskRt;
        private RectTransform _timerFillBarRt;
        private Image _timerFillImg;
        private RectTransform _clockBadgeRt;
        private Image _clockBadgeBg;
        private Text _timerText;

        private BistroVectorSprites _sprites;
        private int _presetIndex;
        private int _customerId;
        private bool _celebrating;
        private float _lastUrgencyRatio = 1f;
        private int _lastSecs = 99;

        public void Initialize(BistroVectorSprites sprites)
        {
            _sprites = sprites;
            _rt = GetComponent<RectTransform>();

            // Customer portrait resting cleanly above the oak counter shelf
            _portraitImg = BistroUiFactory.CreateImage("Portrait", _rt, null, Color.white, Image.Type.Simple, false);
            _portraitRt = _portraitImg.rectTransform;
            _portraitRt.anchorMin = new Vector2(0.5f, 0.5f);
            _portraitRt.anchorMax = new Vector2(0.5f, 0.5f);
            _portraitRt.pivot = new Vector2(0.5f, 0.5f);
            _portraitRt.sizeDelta = new Vector2(64f, 64f);
            _portraitRt.anchoredPosition = new Vector2(0f, PortraitBaseLocalY);

            // Speech bubble box (44px tall, exact 12px rounded corners matching HTML)
            _bubbleBg = BistroUiFactory.CreateImage("BubbleBg", _rt, sprites.SpeechBubbleSprite, Color.white, Image.Type.Sliced, false);
            var bubbleRt = _bubbleBg.rectTransform;
            bubbleRt.anchorMin = new Vector2(0.5f, 0.5f);
            bubbleRt.anchorMax = new Vector2(0.5f, 0.5f);
            bubbleRt.pivot = new Vector2(0.5f, 0.5f);
            bubbleRt.sizeDelta = new Vector2(76f, 44f);
            bubbleRt.anchoredPosition = new Vector2(0f, BubbleBaseLocalY);

            _bubbleBorder = BistroUiFactory.CreateImage("BubbleBorder", bubbleRt, sprites.SpeechBubbleBorderSprite, Color.red, Image.Type.Sliced, false);
            BistroUiFactory.Stretch(_bubbleBorder.rectTransform);

            // Separate crisp pointer triangle overlapping bottom border cleanly
            _bubbleTail = BistroUiFactory.CreateImage("BubbleTail", bubbleRt, sprites.SpeechBubbleTailSprite, Color.white, Image.Type.Simple, false);
            var tailRt = _bubbleTail.rectTransform;
            tailRt.anchorMin = new Vector2(0.5f, 0f);
            tailRt.anchorMax = new Vector2(0.5f, 0f);
            tailRt.pivot = new Vector2(0.5f, 1f);
            tailRt.sizeDelta = new Vector2(12f, 7f);
            tailRt.anchoredPosition = new Vector2(0f, 1.8f);

            _dishIcon = BistroUiFactory.CreateImage("DishIcon", bubbleRt, null, Color.white, Image.Type.Simple, false);
            var iconRt = _dishIcon.rectTransform;
            iconRt.anchorMin = new Vector2(0.5f, 0.5f);
            iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.sizeDelta = new Vector2(24f, 24f);
            iconRt.anchoredPosition = new Vector2(-15f, 4.5f);

            _countText = BistroUiFactory.CreateText("Count", bubbleRt, "×4", 11, Color.black, FontStyle.Bold, TextAnchor.MiddleLeft);
            var countRt = _countText.rectTransform;
            countRt.anchorMin = new Vector2(0.5f, 0.5f);
            countRt.anchorMax = new Vector2(0.5f, 0.5f);
            countRt.sizeDelta = new Vector2(30f, 18f);
            countRt.anchoredPosition = new Vector2(16f, 5.5f);

            const float pipGap = 11f;
            float startX = -((4 - 1) * pipGap) * 0.5f;
            for (int p = 0; p < 4; p++)
            {
                var pipImg = BistroUiFactory.CreateImage($"Pip_{p}", bubbleRt, sprites.CircleWhite, Color.gray, Image.Type.Simple, false);
                var pipRt = pipImg.rectTransform;
                pipRt.anchorMin = new Vector2(0.5f, 0.5f);
                pipRt.anchorMax = new Vector2(0.5f, 0.5f);
                pipRt.sizeDelta = new Vector2(7.0f, 7.0f);
                pipRt.anchoredPosition = new Vector2(startX + p * pipGap, -11.5f);
                _pips[p] = pipImg;
            }

            // Polished Bistro Patience Timer Pill above the Speech Bubble
            _timerRootRt = BistroUiFactory.CreateRect("TimerRoot", _rt);
            _timerRoot = _timerRootRt.gameObject;
            _timerRootRt.anchorMin = new Vector2(0.5f, 0.5f);
            _timerRootRt.anchorMax = new Vector2(0.5f, 0.5f);
            _timerRootRt.sizeDelta = new Vector2(76f, 20f);
            _timerRootRt.anchoredPosition = new Vector2(0f, TimerBaseLocalY);

            // Subtle red urgency glow behind pill (shown only when low)
            _timerUrgentGlow = BistroUiFactory.CreateImage("UrgentGlow", _timerRootRt, sprites.PillWhite, new Color(239f / 255f, 68f / 255f, 68f / 255f, 0f), Image.Type.Sliced, false);
            _timerUrgentGlow.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            _timerUrgentGlow.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            _timerUrgentGlow.rectTransform.sizeDelta = new Vector2(4f, 20f);
            _timerUrgentGlow.rectTransform.anchoredPosition = new Vector2(2f, 0f);

            // Soft drop shadow under pill
            var shadow = BistroUiFactory.CreateImage("TimerShadow", _timerRootRt, sprites.PillWhite, new Color(61f / 255f, 41f / 255f, 26f / 255f, 0.14f), Image.Type.Sliced, false);
            shadow.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            shadow.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            shadow.rectTransform.offsetMin = new Vector2(8f, -9f);
            shadow.rectTransform.offsetMax = new Vector2(-1f, 6f);

            // Cream outer capsule + border
            _timerPillBg = BistroUiFactory.CreateImage("TimerPill", _timerRootRt, sprites.PillWhite, BistroUiFactory.Hex("#FFFDF9"), Image.Type.Sliced, false);
            var pillRt = _timerPillBg.rectTransform;
            pillRt.anchorMin = new Vector2(0f, 0.5f);
            pillRt.anchorMax = new Vector2(1f, 0.5f);
            pillRt.sizeDelta = new Vector2(-9f, 15f);
            pillRt.anchoredPosition = new Vector2(4.5f, 0f);

            _timerPillBorder = BistroUiFactory.CreateImage("TimerPillBorder", pillRt, sprites.PillBorder, BistroUiFactory.Hex("#C89E72"), Image.Type.Sliced, false);
            BistroUiFactory.Stretch(_timerPillBorder.rectTransform);

            // Recessed track inside pill
            var trackImg = BistroUiFactory.CreateImage("Track", pillRt, sprites.PillWhite, BistroUiFactory.Hex("#EADFD1"), Image.Type.Sliced, false);
            _timerTrackRt = trackImg.rectTransform;
            BistroUiFactory.Stretch(_timerTrackRt, 2.5f, 2.5f);

            // RectMask2D clips the full-width fill bar cleanly so pill caps never squish at low percentages
            var maskRt = BistroUiFactory.CreateRect("FillMask", _timerTrackRt);
            _timerFillMaskRt = maskRt;
            maskRt.anchorMin = Vector2.zero;
            maskRt.anchorMax = Vector2.one;
            maskRt.offsetMin = Vector2.zero;
            maskRt.offsetMax = Vector2.zero;
            maskRt.gameObject.AddComponent<RectMask2D>();

            _timerFillImg = BistroUiFactory.CreateImage("Fill", maskRt, sprites.PillWhite, BistroUiFactory.Hex("#22C55E"), Image.Type.Sliced, false);
            _timerFillBarRt = _timerFillImg.rectTransform;
            _timerFillBarRt.anchorMin = new Vector2(0f, 0f);
            _timerFillBarRt.anchorMax = new Vector2(0f, 1f);
            _timerFillBarRt.pivot = new Vector2(0f, 0.5f);
            _timerFillBarRt.anchoredPosition = Vector2.zero;
            _timerFillBarRt.sizeDelta = new Vector2(60f, 0f);

            // Subtle glossy top highlight inside fill bar
            var gloss = BistroUiFactory.CreateImage("Gloss", _timerFillBarRt, null, new Color(1f, 1f, 1f, 0.30f), Image.Type.Simple, false);
            gloss.rectTransform.anchorMin = new Vector2(0.05f, 0.55f);
            gloss.rectTransform.anchorMax = new Vector2(0.95f, 0.90f);
            gloss.rectTransform.offsetMin = Vector2.zero;
            gloss.rectTransform.offsetMax = Vector2.zero;

            // Crisp countdown text overlaid inside the pill
            _timerText = BistroUiFactory.CreateText("TimerText", pillRt, "55s", 10, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            _timerText.rectTransform.anchorMin = Vector2.zero;
            _timerText.rectTransform.anchorMax = Vector2.one;
            _timerText.rectTransform.offsetMin = new Vector2(6f, 0f);
            _timerText.rectTransform.offsetMax = new Vector2(-2f, 0f);
            var textOutline = _timerText.gameObject.AddComponent<Outline>();
            textOutline.effectColor = new Color(45f / 255f, 27f / 255f, 16f / 255f, 0.85f);
            textOutline.effectDistance = new Vector2(1.0f, -1.0f);

            // Left Mini Clock Badge overlapping left edge of the pill
            var badgeBg = BistroUiFactory.CreateImage("ClockBadge", _timerRootRt, sprites.CircleWhite, BistroUiFactory.Hex("#16A34A"), Image.Type.Simple, false);
            _clockBadgeBg = badgeBg;
            _clockBadgeRt = badgeBg.rectTransform;
            _clockBadgeRt.anchorMin = new Vector2(0f, 0.5f);
            _clockBadgeRt.anchorMax = new Vector2(0f, 0.5f);
            _clockBadgeRt.pivot = new Vector2(0.5f, 0.5f);
            _clockBadgeRt.sizeDelta = new Vector2(18f, 18f);
            _clockBadgeRt.anchoredPosition = new Vector2(8f, 0f);

            var clockImg = BistroUiFactory.CreateImage("ClockIcon", _clockBadgeRt, sprites.MiniClockIcon, Color.white, Image.Type.Simple, false);
            BistroUiFactory.Stretch(clockImg.rectTransform, 1.2f, 1.2f);
        }

        public void Bind(CustomerOrderState order, float cx, float cyLocalDown, float seatW, int pips, bool celebrating)
        {
            _presetIndex = order.CustomerPresetIndex;
            _customerId = order.Id;
            _celebrating = celebrating;

            BistroUiFactory.SetTopCenter(_rt, cx, cyLocalDown, Mathf.Max(80f, seatW), 116f);

            float bubbleW = Mathf.Clamp(seatW - 8f, 68f, 76f);
            _bubbleBg.rectTransform.sizeDelta = new Vector2(bubbleW, 44f);
            _dishIcon.rectTransform.anchoredPosition = new Vector2(-bubbleW * 0.21f, 4.5f);

            _timerRootRt.sizeDelta = new Vector2(bubbleW, 20f);
            float trackW = Mathf.Max(42f, (bubbleW - 9f) - 5f);
            _timerFillBarRt.sizeDelta = new Vector2(trackW, 0f);

            var theme = BistroCatalog.Dishes[order.Dish];
            _portraitImg.sprite = _sprites.GetCustomerSprite(_presetIndex, celebrating);
            _bubbleBorder.color = theme.TrayBorder;
            _dishIcon.sprite = _sprites.GetDishSprite(order.Dish, false);
            _countText.color = theme.TrayHeader;

            Color emptyPip = BistroUiFactory.Hex("#E2E8F0");
            for (int p = 0; p < 4; p++)
            {
                _pips[p].color = (p < pips || celebrating) ? theme.TrayHeader : emptyPip;
            }

            _timerRoot.SetActive(!celebrating && order.MaxTime > 0f);
            if (!celebrating && order.MaxTime > 0f)
            {
                UpdateTimerDisplay(order.TimeRemaining, order.MaxTime);
            }
        }

        public void UpdateTimerDisplay(float timeRemaining, float maxTime)
        {
            if (!_timerRoot.activeSelf || maxTime <= 0f) return;

            float ratio = Mathf.Clamp01(timeRemaining / maxTime);
            _lastUrgencyRatio = ratio;

            _timerFillMaskRt.anchorMax = new Vector2(ratio, 1f);

            int secs = Mathf.Max(0, Mathf.CeilToInt(timeRemaining));
            _lastSecs = secs;
            _timerText.text = $"{secs}s";

            Color green = BistroUiFactory.Hex("#22C55E");
            Color amber = BistroUiFactory.Hex("#F59E0B");
            Color red = BistroUiFactory.Hex("#EF4444");

            Color fillColor;
            Color badgeColor;
            Color borderColor;

            if (secs <= 10 || ratio <= 0.25f)
            {
                fillColor = red;
                badgeColor = BistroUiFactory.Hex("#DC2626");
                borderColor = BistroUiFactory.Hex("#DC2626");
            }
            else if (ratio <= 0.55f)
            {
                float t = (0.55f - ratio) / 0.30f;
                fillColor = Color.Lerp(amber, red, Mathf.Clamp01(t * 0.45f));
                badgeColor = BistroUiFactory.Hex("#D97706");
                borderColor = BistroUiFactory.Hex("#D97706");
            }
            else
            {
                float t = (1f - ratio) / 0.45f;
                fillColor = Color.Lerp(green, amber, Mathf.Clamp01(t * 0.35f));
                badgeColor = BistroUiFactory.Hex("#16A34A");
                borderColor = BistroUiFactory.Hex("#C89E72");
            }

            _timerFillImg.color = fillColor;
            _clockBadgeBg.color = badgeColor;
            _timerPillBorder.color = borderColor;
        }

        public void TickAnimation(float time)
        {
            float bobDown = _celebrating
                ? -8f + Mathf.Sin(time * 18f) * 4f
                : Mathf.Sin(time * 2.8f + _customerId) * 1.5f;

            _portraitRt.anchoredPosition = new Vector2(0f, PortraitBaseLocalY - bobDown);

            bool urgent = !_celebrating && _timerRoot.activeSelf && (_lastSecs <= 10 || _lastUrgencyRatio <= 0.25f);
            if (urgent)
            {
                float pulse = 1f + (Mathf.Sin(time * 10f) + 1f) * 0.08f;
                float wiggle = Mathf.Sin(time * 26f) * 10f;
                _clockBadgeRt.localScale = new Vector3(pulse, pulse, 1f);
                _clockBadgeRt.localRotation = Quaternion.Euler(0f, 0f, wiggle);

                float glowAlpha = 0.20f + (Mathf.Sin(time * 10f) + 1f) * 0.14f;
                _timerUrgentGlow.color = new Color(239f / 255f, 68f / 255f, 68f / 255f, glowAlpha);
            }
            else
            {
                _clockBadgeRt.localScale = Vector3.one;
                _clockBadgeRt.localRotation = Quaternion.identity;
                if (_timerUrgentGlow.color.a > 0f)
                {
                    _timerUrgentGlow.color = new Color(239f / 255f, 68f / 255f, 68f / 255f, 0f);
                }
            }
        }
    }
}
