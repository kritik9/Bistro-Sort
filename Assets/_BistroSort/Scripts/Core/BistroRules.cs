using System.Collections.Generic;

namespace BistroSort.Core
{
    public static class BistroRules
    {
        public static List<TrayState> CloneTrays(IList<TrayState> trays)
        {
            var copy = new List<TrayState>(trays.Count);
            for (int i = 0; i < trays.Count; i++)
            {
                copy.Add(trays[i].Clone());
            }
            return copy;
        }

        /// <summary>
        /// Pops open any Silver Dome Cloche ('?') that has reached the open bottom of an unlocked tray.
        /// </summary>
        public static List<ClocheRevealInfo> RevealExposedCloches(IList<TrayState> trays)
        {
            var revealed = new List<ClocheRevealInfo>();
            for (int tIdx = 0; tIdx < trays.Count; tIdx++)
            {
                var tray = trays[tIdx];
                if (tray.LockCount == 0 && tray.Items.Count > 0)
                {
                    int bottomIdx = tray.Items.Count - 1;
                    if (tray.Items[bottomIdx].Mystery)
                    {
                        tray.Items[bottomIdx].Mystery = false;
                        revealed.Add(new ClocheRevealInfo
                        {
                            TrayIndex = tIdx,
                            SlotIndex = bottomIdx,
                            Dish = tray.Items[bottomIdx].Dish
                        });
                    }
                }
            }
            return revealed;
        }

        /// <summary>
        /// Returns contiguous movable stack at the open bottom of a tray, or null if empty/locked/mystery.
        /// </summary>
        public static MovableStackInfo? GetMovableStack(TrayState tray)
        {
            if (tray.LockCount > 0) return null;
            int len = tray.Items.Count;
            if (len == 0) return null;
            var bottomItem = tray.Items[len - 1];
            if (bottomItem.Mystery) return null;

            DishType dish = bottomItem.Dish;
            int startIndex = len - 1;
            while (startIndex > 0)
            {
                var prev = tray.Items[startIndex - 1];
                if (prev.Dish == dish && !prev.Mystery)
                {
                    startIndex--;
                }
                else
                {
                    break;
                }
            }

            return new MovableStackInfo
            {
                StartIndex = startIndex,
                Count = len - startIndex,
                Dish = dish
            };
        }

        /// <summary>
        /// Checks if `count` items of `dish` can legally be placed onto `targetTray`.
        /// </summary>
        public static bool CanDropOnTray(TrayState targetTray, DishType dish, int count)
        {
            if (targetTray.LockCount > 0) return false;
            int freeSlots = targetTray.Capacity - targetTray.Items.Count;
            if (freeSlots < count) return false;
            if (targetTray.Items.Count == 0) return true;
            var bottomItem = targetTray.Items[targetTray.Items.Count - 1];
            if (bottomItem.Mystery) return false;
            return bottomItem.Dish == dish;
        }

        /// <summary>
        /// ORDER UP! Condition: 4 matching revealed dishes on their MATCHING COLORED SERVING TRAY.
        /// </summary>
        public static DishType? CheckTrayOrderReady(TrayState tray)
        {
            if (tray.LockCount > 0) return null;
            if (!tray.TargetDish.HasValue) return null;
            if (tray.Items.Count != 4) return null;

            DishType target = tray.TargetDish.Value;
            for (int i = 0; i < 4; i++)
            {
                var it = tray.Items[i];
                if (it.Mystery || it.Dish != target) return null;
            }
            return target;
        }
    }
}
