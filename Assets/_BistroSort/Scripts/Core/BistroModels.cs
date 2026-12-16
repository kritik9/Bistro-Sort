using System;
using System.Collections.Generic;
using UnityEngine;

namespace BistroSort.Core
{
    public enum DishType
    {
        Pizza,
        Burger,
        Taco,
        Sushi,
        Donut,
        Cupcake,
        Fries,
        Ramen
    }

    public enum CustomerHairStyle
    {
        Bob,
        Spiky,
        Bun,
        Curly,
        Cap,
        Ponytail,
        Chef
    }

    [Serializable]
    public struct DishTheme
    {
        public DishType Type;
        public string Id;
        public string DisplayName;
        public char ShortCode;
        public Color TrayFill;
        public Color TrayBorder;
        public Color TrayHeader;
        public Color Accent;
    }

    [Serializable]
    public struct CustomerPreset
    {
        public Color Skin;
        public Color Hair;
        public CustomerHairStyle Style;
        public Color Outfit;
    }

    [Serializable]
    public class DishItemState
    {
        public DishType Dish;
        public bool Mystery;

        public DishItemState() { }

        public DishItemState(DishType dish, bool mystery = false)
        {
            Dish = dish;
            Mystery = mystery;
        }

        public DishItemState Clone() => new DishItemState(Dish, Mystery);
    }

    [Serializable]
    public class TrayState
    {
        public int Id;
        public DishType? TargetDish;
        public int Capacity = 4;
        public int LockCount;
        public bool IsExtra;
        public List<DishItemState> Items = new List<DishItemState>(4);

        public TrayState Clone()
        {
            var copy = new TrayState
            {
                Id = Id,
                TargetDish = TargetDish,
                Capacity = Capacity,
                LockCount = LockCount,
                IsExtra = IsExtra,
                Items = new List<DishItemState>(Items.Count)
            };
            for (int i = 0; i < Items.Count; i++)
            {
                copy.Items.Add(Items[i].Clone());
            }
            return copy;
        }
    }

    [Serializable]
    public class CustomerOrderState
    {
        public int Id;
        public DishType Dish;
        public int CustomerPresetIndex;
        public bool Served;
        public float MaxTime;
        public float TimeRemaining;
        public float ExitTimer;
        public float ExitDuration;

        public CustomerOrderState Clone()
        {
            return new CustomerOrderState
            {
                Id = Id,
                Dish = Dish,
                CustomerPresetIndex = CustomerPresetIndex,
                Served = Served,
                MaxTime = MaxTime,
                TimeRemaining = TimeRemaining,
                ExitTimer = ExitTimer,
                ExitDuration = ExitDuration
            };
        }
    }

    public struct MovableStackInfo
    {
        public int StartIndex;
        public int Count;
        public DishType Dish;
    }

    public struct ClocheRevealInfo
    {
        public int TrayIndex;
        public int SlotIndex;
        public DishType Dish;
    }

    public struct MoveHint
    {
        public int FromTrayId;
        public int ToTrayId;
        public int StartIndex;
        public int Count;
    }

    public struct LevelSpec
    {
        public DishType[] Dishes;
        public int PrepTrays;
        public int Cloches;
        public int[] Locks;
        public int CounterSeats;
    }

    public class LevelData
    {
        public int LevelNum;
        public List<CustomerOrderState> CustomerQueue;
        public int CounterSeats;
        public List<TrayState> Trays;
    }

    public class GameSnapshot
    {
        public List<TrayState> Trays;
        public List<CustomerOrderState> CustomerQueue;
        public int Moves;
        public bool ExtraPrepAdded;
    }
}
