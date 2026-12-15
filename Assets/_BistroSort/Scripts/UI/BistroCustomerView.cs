using BistroSort.Core;
using BistroSort.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace BistroSort.UI
{
    public sealed class BistroCustomerView : MonoBehaviour
    {
        private const float PortraitBaseLocalY = -20f;
        private const float BubbleBaseLocalY = 34f;

        private RectTransform _rt;
        private Image _portraitImg;
        private RectTransform _portraitRt;
        private Image _bubbleBg;
        private Image _bubbleBorder;
        private Image _bubbleTail;
        private Image _dishIcon;
        private Text _countText;
        private readonly Image[] _pips = new Image[4];

        private BistroVectorSprites _sprites;
        private int _presetIndex;
        private int _customerId;
        private bool _celebrating;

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
        }

        public void TickAnimation(float time)
        {
            float bobDown = _celebrating
                ? -8f + Mathf.Sin(time * 18f) * 4f
                : Mathf.Sin(time * 2.8f + _customerId) * 1.5f;

            _portraitRt.anchoredPosition = new Vector2(0f, PortraitBaseLocalY - bobDown);
        }
    }
}
