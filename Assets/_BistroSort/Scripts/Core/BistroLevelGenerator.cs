using System;
using System.Collections.Generic;

namespace BistroSort.Core
{
    public static class BistroLevelGenerator
    {
        private struct SlotCoord
        {
            public int TrayIdx;
            public int SlotIdx;
        }

        private sealed class LcgRng
        {
            private uint _s;

            public LcgRng(int seed)
            {
                _s = unchecked((uint)seed);
            }

            public double NextDouble()
            {
                _s = unchecked(_s * 1664525u + 1013904223u);
                return _s / 4294967296.0;
            }

            public int NextIndex(int upperExclusive)
            {
                return (int)Math.Floor(NextDouble() * upperExclusive);
            }
        }

        private static void Shuffle<T>(IList<T> list, LcgRng rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.NextIndex(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public static LevelData BuildLevel(int levelNum)
        {
            var specs = BistroCatalog.LevelSpecs;
            var spec = specs[(levelNum - 1) % specs.Length];
            var rng = new LcgRng(unchecked(levelNum * 97531 + 2026));

            float patience = BistroCatalog.GetCustomerPatienceSeconds(levelNum);
            var customerQueue = new List<CustomerOrderState>(spec.Dishes.Length);
            for (int idx = 0; idx < spec.Dishes.Length; idx++)
            {
                customerQueue.Add(new CustomerOrderState
                {
                    Id = idx,
                    Dish = spec.Dishes[idx],
                    CustomerPresetIndex = (levelNum + idx * 3) % BistroCatalog.Customers.Length,
                    Served = false,
                    MaxTime = patience,
                    TimeRemaining = patience
                });
            }

            for (int attempt = 0; attempt < 60; attempt++)
            {
                var itemPool = new List<DishType>(spec.Dishes.Length * 4);
                for (int d = 0; d < spec.Dishes.Length; d++)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        itemPool.Add(spec.Dishes[d]);
                    }
                }
                Shuffle(itemPool, rng);

                var servingOrder = new List<DishType>(spec.Dishes);
                Shuffle(servingOrder, rng);

                var trays = new List<TrayState>(servingOrder.Count + spec.PrepTrays);
                int ptr = 0;
                bool hasAlreadySolvedTray = false;

                for (int t = 0; t < servingOrder.Count; t++)
                {
                    var targetDish = servingOrder[t];
                    var items = new List<DishItemState>(4);
                    bool allTarget = true;

                    for (int s = 0; s < 4; s++)
                    {
                        var dish = itemPool[ptr++];
                        if (dish != targetDish) allTarget = false;
                        items.Add(new DishItemState(dish, false));
                    }

                    if (allTarget) hasAlreadySolvedTray = true;

                    trays.Add(new TrayState
                    {
                        Id = t,
                        TargetDish = targetDish,
                        Capacity = 4,
                        LockCount = 0,
                        IsExtra = false,
                        Items = items
                    });
                }

                if (hasAlreadySolvedTray && attempt < 48) continue;

                for (int p = 0; p < spec.PrepTrays; p++)
                {
                    trays.Add(new TrayState
                    {
                        Id = servingOrder.Count + p,
                        TargetDish = null,
                        Capacity = 4,
                        LockCount = 0,
                        IsExtra = false,
                        Items = new List<DishItemState>(4)
                    });
                }

                if (spec.Locks.Length > 0)
                {
                    var candidates = new List<int>(servingOrder.Count);
                    for (int t = 0; t < servingOrder.Count; t++) candidates.Add(t);
                    Shuffle(candidates, rng);

                    int lockCount = Math.Min(spec.Locks.Length, Math.Max(1, servingOrder.Count - 2));
                    for (int l = 0; l < lockCount; l++)
                    {
                        trays[candidates[l]].LockCount = spec.Locks[l];
                    }
                }

                if (spec.Cloches > 0)
                {
                    var clocheSlots = new List<SlotCoord>();
                    for (int t = 0; t < servingOrder.Count; t++)
                    {
                        if (trays[t].LockCount == 0)
                        {
                            for (int s = 0; s < 3; s++)
                            {
                                clocheSlots.Add(new SlotCoord { TrayIdx = t, SlotIdx = s });
                            }
                        }
                    }
                    Shuffle(clocheSlots, rng);

                    int toPlace = Math.Min(spec.Cloches, clocheSlots.Count);
                    for (int c = 0; c < toPlace; c++)
                    {
                        var slot = clocheSlots[c];
                        trays[slot.TrayIdx].Items[slot.SlotIdx].Mystery = true;
                    }
                }

                var verification = BistroSolver.SolveBistro(trays, spec.Dishes.Length, 8500);
                if (verification.Solvable)
                {
                    return new LevelData
                    {
                        LevelNum = levelNum,
                        CustomerQueue = customerQueue,
                        CounterSeats = spec.CounterSeats,
                        Trays = trays
                    };
                }
            }

            // Guaranteed-solvable constructive cyclic fallback
            var fallbackTrays = new List<TrayState>();
            int n = spec.Dishes.Length;
            for (int idx = 0; idx < n; idx++)
            {
                var targetDish = spec.Dishes[idx];
                var nextDish = spec.Dishes[(idx + 1) % n];
                fallbackTrays.Add(new TrayState
                {
                    Id = idx,
                    TargetDish = targetDish,
                    Capacity = 4,
                    LockCount = (spec.Locks.Length > 0 && idx == n - 1) ? 1 : 0,
                    IsExtra = false,
                    Items = new List<DishItemState>
                    {
                        new DishItemState(targetDish, spec.Cloches > 0 && idx % 2 == 0),
                        new DishItemState(nextDish, false),
                        new DishItemState(targetDish, false),
                        new DishItemState(nextDish, false)
                    }
                });
            }

            int prepCount = Math.Max(2, spec.PrepTrays);
            for (int p = 0; p < prepCount; p++)
            {
                fallbackTrays.Add(new TrayState
                {
                    Id = n + p,
                    TargetDish = null,
                    Capacity = 4,
                    LockCount = 0,
                    IsExtra = false,
                    Items = new List<DishItemState>(4)
                });
            }

            return new LevelData
            {
                LevelNum = levelNum,
                CustomerQueue = customerQueue,
                CounterSeats = spec.CounterSeats,
                Trays = fallbackTrays
            };
        }
    }
}
