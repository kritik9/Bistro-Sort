using System;
using System.Collections.Generic;
using BistroSort.Core;
using BistroSort.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace BistroSort.UI
{
    public sealed class BistroModalController : MonoBehaviour
    {
        public enum ModalType
        {
            None,
            Victory,
            Failed,
            Deadlock,
            Levels,
            HowTo
        }

        private RectTransform _backdrop;
        private RectTransform _card;
        private BistroVectorSprites _sprites;
        private Action<string> _onAction;

        private readonly List<GameObject> _dynamicChildren = new List<GameObject>();

        public ModalType CurrentModal { get; private set; } = ModalType.None;

        public void Initialize(Transform parent, BistroVectorSprites sprites, Action<string> onAction)
        {
            _sprites = sprites;
            _onAction = onAction;

            var bgImg = BistroUiFactory.CreateImage("ModalBackdrop", parent, null, new Color(30f / 255f, 17f / 255f, 11f / 255f, 0.62f), Image.Type.Simple, true);
            _backdrop = bgImg.rectTransform;
            BistroUiFactory.Stretch(_backdrop);

            var cardImg = BistroUiFactory.CreateImage("Card", _backdrop, sprites.RoundedRectWhite, BistroUiFactory.Hex("#FFFDF9"), Image.Type.Sliced, true);
            _card = cardImg.rectTransform;
            _card.anchorMin = new Vector2(0.5f, 0.5f);
            _card.anchorMax = new Vector2(0.5f, 0.5f);
            _card.pivot = new Vector2(0.5f, 0.5f);

            var cardBorder = BistroUiFactory.CreateImage("CardBorder", _card, sprites.RoundedCardBorder, BistroUiFactory.Hex("#D99B52"), Image.Type.Sliced, false);
            BistroUiFactory.Stretch(cardBorder.rectTransform);

            Hide();
        }

        public void Hide()
        {
            CurrentModal = ModalType.None;
            ClearChildren();
            _backdrop.gameObject.SetActive(false);
        }

        public void ShowVictory(int levelNum, int moves)
        {
            CurrentModal = ModalType.Victory;
            RebuildCard(372f, 275f);

            var badge = BistroUiFactory.CreateImage("VictoryIcon", _card, _sprites.VictoryBadgeIcon, Color.white);
            AddDynamic(badge.gameObject);
            SetCardPos(badge.rectTransform, 0f, 52f, 96f, 64f);

            var title = BistroUiFactory.CreateText("Title", _card, $"Shift {levelNum} Complete!", 24, BistroUiFactory.Hex("#3D291A"));
            AddDynamic(title.gameObject);
            SetCardPos(title.rectTransform, 0f, 102f, 340f, 34f);

            var sub = BistroUiFactory.CreateText("Sub", _card, $"All orders served in {moves} moves!", 14, BistroUiFactory.Hex("#7C5332"), FontStyle.Bold);
            AddDynamic(sub.gameObject);
            SetCardPos(sub.rectTransform, 0f, 136f, 330f, 26f);

            string label = levelNum < BistroCatalog.TotalLevels ? $"Next Shift ({levelNum + 1}) ->" : "Replay from Shift 1";
            var btn = BistroUiFactory.CreateRoundedButton(
                "NextBtn", _card, _sprites.RoundedRectWhite, _sprites.RoundedCardBorder,
                BistroUiFactory.Hex("#16A34A"), BistroUiFactory.Hex("#15803D"), out _, out _);
            AddDynamic(btn.gameObject);
            SetCardPos(btn.GetComponent<RectTransform>(), 0f, 226f, 316f, 50f);
            btn.onClick.AddListener(() => _onAction?.Invoke("nextLevel"));

            var btnTxt = BistroUiFactory.CreateText("Label", btn.transform, label, 16, Color.white);
            BistroUiFactory.Stretch(btnTxt.rectTransform);
        }

        public void ShowFailed(int levelNum, DishType timedOutDish)
        {
            CurrentModal = ModalType.Failed;
            RebuildCard(372f, 275f);

            var badge = BistroUiFactory.CreateImage("FailedIcon", _card, _sprites.FailedTimerIcon, Color.white);
            AddDynamic(badge.gameObject);
            SetCardPos(badge.rectTransform, 0f, 52f, 96f, 64f);

            var title = BistroUiFactory.CreateText("Title", _card, $"Shift {levelNum} Failed!", 24, BistroUiFactory.Hex("#DC2626"));
            AddDynamic(title.gameObject);
            SetCardPos(title.rectTransform, 0f, 102f, 340f, 34f);

            string dishName = BistroCatalog.Dishes[timedOutDish].DisplayName;
            var sub = BistroUiFactory.CreateText("Sub", _card, $"The {dishName} order timed out!", 14, BistroUiFactory.Hex("#7C5332"), FontStyle.Bold);
            AddDynamic(sub.gameObject);
            SetCardPos(sub.rectTransform, 0f, 136f, 330f, 26f);

            const float bW = 160f;
            const float bH = 46f;

            var retryBtn = BistroUiFactory.CreateRoundedButton(
                "RetryBtn", _card, _sprites.RoundedRectWhite, _sprites.RoundedCardBorder,
                BistroUiFactory.Hex("#E03131"), BistroUiFactory.Hex("#9B1C1C"), out _, out _);
            AddDynamic(retryBtn.gameObject);
            SetCardPos(retryBtn.GetComponent<RectTransform>(), -88f, 228f, bW, bH);
            retryBtn.onClick.AddListener(() => _onAction?.Invoke("restart"));

            var retryTxt = BistroUiFactory.CreateText("Label", retryBtn.transform, "Retry Shift", 14, Color.white);
            BistroUiFactory.Stretch(retryTxt.rectTransform);

            var levelsBtn = BistroUiFactory.CreateRoundedButton(
                "LevelsModalBtn", _card, _sprites.RoundedRectWhite, null,
                BistroUiFactory.Hex("#F59E0B"), Color.clear, out _, out _);
            AddDynamic(levelsBtn.gameObject);
            SetCardPos(levelsBtn.GetComponent<RectTransform>(), 88f, 228f, bW, bH);
            levelsBtn.onClick.AddListener(() => _onAction?.Invoke("levels"));

            var lvlTxt = BistroUiFactory.CreateText("Label", levelsBtn.transform, "Select Shift", 14, Color.white);
            BistroUiFactory.Stretch(lvlTxt.rectTransform);
        }

        public void ShowDeadlock(bool extraPrepAdded)
        {
            CurrentModal = ModalType.Deadlock;
            RebuildCard(372f, 275f);

            var badge = BistroUiFactory.CreateImage("DeadlockIcon", _card, _sprites.DeadlockBadgeIcon, Color.white);
            AddDynamic(badge.gameObject);
            SetCardPos(badge.rectTransform, 0f, 52f, 96f, 64f);

            var title = BistroUiFactory.CreateText("Title", _card, "Kitchen Jammed!", 22, BistroUiFactory.Hex("#3D291A"));
            AddDynamic(title.gameObject);
            SetCardPos(title.rectTransform, 0f, 100f, 340f, 32f);

            var sub = BistroUiFactory.CreateText("Sub", _card, "No matching tray moves available.", 14, BistroUiFactory.Hex("#7C5332"));
            AddDynamic(sub.gameObject);
            SetCardPos(sub.rectTransform, 0f, 132f, 330f, 24f);

            float bW = 160f;
            float bH = 46f;

            var undoBtn = BistroUiFactory.CreateRoundedButton(
                "UndoModalBtn", _card, _sprites.RoundedRectWhite, null,
                BistroUiFactory.Hex("#F59E0B"), Color.clear, out _, out _);
            AddDynamic(undoBtn.gameObject);
            SetCardPos(undoBtn.GetComponent<RectTransform>(), -88f, 228f, bW, bH);
            undoBtn.onClick.AddListener(() => _onAction?.Invoke("undo"));

            var undoTxt = BistroUiFactory.CreateText("Label", undoBtn.transform, "Undo Move", 14, Color.white);
            BistroUiFactory.Stretch(undoTxt.rectTransform);

            string act2 = !extraPrepAdded ? "addPrep" : "restart";
            string lbl2 = !extraPrepAdded ? "+ Prep Tray" : "Restart";
            var actBtn = BistroUiFactory.CreateRoundedButton(
                "Action2ModalBtn", _card, _sprites.RoundedRectWhite, null,
                BistroUiFactory.Hex("#16A34A"), Color.clear, out _, out _);
            AddDynamic(actBtn.gameObject);
            SetCardPos(actBtn.GetComponent<RectTransform>(), 88f, 228f, bW, bH);
            actBtn.onClick.AddListener(() => _onAction?.Invoke(act2));

            var actTxt = BistroUiFactory.CreateText("Label", actBtn.transform, lbl2, 14, Color.white);
            BistroUiFactory.Stretch(actTxt.rectTransform);
        }

        public void ShowLevels(int currentLevel, HashSet<int> completed)
        {
            CurrentModal = ModalType.Levels;
            const float cardW = 372f;
            const float cardH = 450f;
            RebuildCard(cardW, cardH);

            var title = BistroUiFactory.CreateText("Title", _card, "Select Shift (All 30 Unlocked)", 20, BistroUiFactory.Hex("#3D291A"));
            AddDynamic(title.gameObject);
            SetCardPos(title.rectTransform, 0f, 34f, 340f, 30f);

            const int cols = 5;
            const float cellSize = 46f;
            const float gap = 9f;
            float gridW = cols * cellSize + (cols - 1) * gap;
            float startX = -gridW * 0.5f + cellSize * 0.5f;
            float startY = 87f;

            for (int i = 1; i <= BistroCatalog.TotalLevels; i++)
            {
                int r = (i - 1) / cols;
                int c = (i - 1) % cols;
                float cx = startX + c * (cellSize + gap);
                float cy = startY + r * (cellSize + gap);

                bool isCurrent = i == currentLevel;
                bool isDone = completed != null && completed.Contains(i);

                Color fill = isCurrent ? BistroUiFactory.Hex("#E03131") : (isDone ? BistroUiFactory.Hex("#DCFCE7") : BistroUiFactory.Hex("#FFF3E2"));
                Color border = isCurrent ? BistroUiFactory.Hex("#9B1C1C") : (isDone ? BistroUiFactory.Hex("#16A34A") : BistroUiFactory.Hex("#D99B52"));

                var lvlBtn = BistroUiFactory.CreateRoundedButton($"Lvl_{i}", _card, _sprites.RoundedRectWhite, _sprites.RoundedCardBorder, fill, border, out _, out _);
                AddDynamic(lvlBtn.gameObject);
                SetCardPos(lvlBtn.GetComponent<RectTransform>(), cx, cy, cellSize, cellSize);

                int captured = i;
                lvlBtn.onClick.AddListener(() => _onAction?.Invoke($"pickLevel_{captured}"));

                var numTxt = BistroUiFactory.CreateText("Num", lvlBtn.transform, i.ToString(), 15, isCurrent ? Color.white : BistroUiFactory.Hex("#3D291A"));
                numTxt.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                numTxt.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                numTxt.rectTransform.sizeDelta = new Vector2(40f, 24f);
                numTxt.rectTransform.anchoredPosition = new Vector2(0f, isDone ? 4f : 0f);

                if (isDone)
                {
                    var starImg = BistroUiFactory.CreateImage("Star", lvlBtn.transform, _sprites.StarSprite, isCurrent ? BistroUiFactory.Hex("#FACC15") : BistroUiFactory.Hex("#D97706"));
                    starImg.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    starImg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    starImg.rectTransform.sizeDelta = new Vector2(11f, 11f);
                    starImg.rectTransform.anchoredPosition = new Vector2(0f, -12f);
                }
            }

            var closeBtn = BistroUiFactory.CreateRoundedButton("CloseBtn", _card, _sprites.RoundedRectWhite, null, BistroUiFactory.Hex("#E8DDD0"), Color.clear, out _, out _);
            AddDynamic(closeBtn.gameObject);
            SetCardPos(closeBtn.GetComponent<RectTransform>(), 0f, cardH - 33f, 120f, 38f);
            closeBtn.onClick.AddListener(() => _onAction?.Invoke("closeModal"));

            var closeTxt = BistroUiFactory.CreateText("Label", closeBtn.transform, "Close", 14, BistroUiFactory.Hex("#3D291A"));
            BistroUiFactory.Stretch(closeTxt.rectTransform);
        }

        public void ShowHowTo()
        {
            CurrentModal = ModalType.HowTo;
            const float cardW = 372f;
            const float cardH = 380f;
            RebuildCard(cardW, cardH);

            var title = BistroUiFactory.CreateText("Title", _card, "How to Play Bistro Sort", 20, BistroUiFactory.Hex("#3D291A"));
            AddDynamic(title.gameObject);
            SetCardPos(title.rectTransform, 0f, 34f, 340f, 30f);

            var rules = new (Sprite icon, string text)[]
            {
                (_sprites.GetDishSprite(DishType.Pizza, false), "Drag or tap a food item (or matching group) from the open bottom of any vertical tray."),
                (_sprites.PrepTrayIcon, "Place items onto an empty tray or onto a matching food item with free space."),
                (_sprites.VictoryBadgeIcon, "Sort 4 matching dishes onto their MATCHING COLORED SERVING TRAY before their timer runs out!"),
                (_sprites.ClocheSprite, "Silver Cloches (?) open when front dishes move. VIP Trays unlock as orders finish.")
            };

            Color ink = BistroUiFactory.Hex("#5C3D24");
            for (int idx = 0; idx < rules.Length; idx++)
            {
                float rowY = 88f + idx * 58f;
                var iconImg = BistroUiFactory.CreateImage($"RuleIcon_{idx}", _card, rules[idx].icon, Color.white);
                AddDynamic(iconImg.gameObject);
                SetCardPos(iconImg.rectTransform, -145f, rowY, 28f, 28f);

                var ruleTxt = BistroUiFactory.CreateText($"RuleTxt_{idx}", _card, rules[idx].text, 13, ink, FontStyle.Bold, TextAnchor.MiddleLeft);
                AddDynamic(ruleTxt.gameObject);
                ruleTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
                ruleTxt.verticalOverflow = VerticalWrapMode.Overflow;
                SetCardPos(ruleTxt.rectTransform, 18f, rowY, 286f, 52f);
            }

            var closeBtn = BistroUiFactory.CreateRoundedButton("StartBtn", _card, _sprites.RoundedRectWhite, null, BistroUiFactory.Hex("#E03131"), Color.clear, out _, out _);
            AddDynamic(closeBtn.gameObject);
            SetCardPos(closeBtn.GetComponent<RectTransform>(), 0f, cardH - 34f, 144f, 40f);
            closeBtn.onClick.AddListener(() => _onAction?.Invoke("closeModal"));

            var closeTxt = BistroUiFactory.CreateText("Label", closeBtn.transform, "Start Cooking!", 15, Color.white);
            BistroUiFactory.Stretch(closeTxt.rectTransform);
        }

        private void RebuildCard(float w, float h)
        {
            ClearChildren();
            _backdrop.gameObject.SetActive(true);
            _card.sizeDelta = new Vector2(w, h);
        }

        private void AddDynamic(GameObject go) => _dynamicChildren.Add(go);

        private void ClearChildren()
        {
            for (int i = 0; i < _dynamicChildren.Count; i++)
            {
                if (_dynamicChildren[i] != null) Destroy(_dynamicChildren[i]);
            }
            _dynamicChildren.Clear();
        }

        private static void SetCardPos(RectTransform rt, float centerOffsetX, float topDownY, float w, float h)
        {
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(centerOffsetX, -topDownY);
            rt.sizeDelta = new Vector2(w, h);
        }
    }
}
