using System.Collections.Generic;
using BistroSort.Core;
using NUnit.Framework;

namespace BistroSort.Tests
{
    public sealed class BistroSortTests
    {
        [Test]
        public void All30Levels_AreGeneratedAndSolvable()
        {
            for (int lvl = 1; lvl <= BistroCatalog.TotalLevels; lvl++)
            {
                var data = BistroLevelGenerator.BuildLevel(lvl);
                Assert.IsNotNull(data, $"Level {lvl} returned null.");
                Assert.AreEqual(lvl, data.LevelNum);

                var spec = BistroCatalog.LevelSpecs[lvl - 1];
                Assert.AreEqual(spec.Dishes.Length, data.CustomerQueue.Count, $"Level {lvl} customer queue count mismatch.");

                // Verify 4 of every dish exist across all trays
                var counts = new Dictionary<DishType, int>();
                foreach (var tray in data.Trays)
                {
                    foreach (var item in tray.Items)
                    {
                        counts[item.Dish] = counts.TryGetValue(item.Dish, out int c) ? c + 1 : 1;
                    }
                }
                foreach (var dish in spec.Dishes)
                {
                    Assert.IsTrue(counts.ContainsKey(dish) && counts[dish] == 4, $"Level {lvl} missing 4x {dish}.");
                }

                // Verify solvability via bounded BFS solver
                var solve = BistroSolver.SolveBistro(data.Trays, data.CustomerQueue.Count, 12000);
                Assert.IsTrue(solve.Solvable, $"Level {lvl} failed solvability verification.");
            }
        }

        [Test]
        public void MovableStack_RespectsLocksClochesAndContiguousMatches()
        {
            var lockedTray = new TrayState
            {
                Id = 0,
                LockCount = 1,
                Items = new List<DishItemState> { new DishItemState(DishType.Pizza, false) }
            };
            Assert.IsNull(BistroRules.GetMovableStack(lockedTray));

            var clocheTray = new TrayState
            {
                Id = 1,
                Items = new List<DishItemState>
                {
                    new DishItemState(DishType.Pizza, false),
                    new DishItemState(DishType.Pizza, true)
                }
            };
            Assert.IsNull(BistroRules.GetMovableStack(clocheTray));

            var stackedTray = new TrayState
            {
                Id = 2,
                Items = new List<DishItemState>
                {
                    new DishItemState(DishType.Burger, false),
                    new DishItemState(DishType.Pizza, true),
                    new DishItemState(DishType.Pizza, false),
                    new DishItemState(DishType.Pizza, false)
                }
            };
            var stack = BistroRules.GetMovableStack(stackedTray);
            Assert.IsTrue(stack.HasValue);
            Assert.AreEqual(2, stack.Value.StartIndex);
            Assert.AreEqual(2, stack.Value.Count);
            Assert.AreEqual(DishType.Pizza, stack.Value.Dish);
        }

        [Test]
        public void CanDropOnTray_EnforcesCapacityLockAndBottomMatch()
        {
            var emptyTray = new TrayState { Id = 0, Capacity = 4 };
            Assert.IsTrue(BistroRules.CanDropOnTray(emptyTray, DishType.Taco, 3));
            Assert.IsFalse(BistroRules.CanDropOnTray(emptyTray, DishType.Taco, 5));

            var matchingTray = new TrayState
            {
                Id = 1,
                Capacity = 4,
                Items = new List<DishItemState> { new DishItemState(DishType.Taco, false) }
            };
            Assert.IsTrue(BistroRules.CanDropOnTray(matchingTray, DishType.Taco, 3));
            Assert.IsFalse(BistroRules.CanDropOnTray(matchingTray, DishType.Taco, 4));
            Assert.IsFalse(BistroRules.CanDropOnTray(matchingTray, DishType.Burger, 1));

            matchingTray.Items[0].Mystery = true;
            Assert.IsFalse(BistroRules.CanDropOnTray(matchingTray, DishType.Taco, 1));

            emptyTray.LockCount = 2;
            Assert.IsFalse(BistroRules.CanDropOnTray(emptyTray, DishType.Taco, 1));
        }

        [Test]
        public void CheckTrayOrderReady_RequiresMatchingColoredTrayAnd4RevealedDishes()
        {
            var prepTray = new TrayState
            {
                Id = 0,
                TargetDish = null,
                Items = new List<DishItemState>
                {
                    new DishItemState(DishType.Sushi, false),
                    new DishItemState(DishType.Sushi, false),
                    new DishItemState(DishType.Sushi, false),
                    new DishItemState(DishType.Sushi, false)
                }
            };
            Assert.IsNull(BistroRules.CheckTrayOrderReady(prepTray));

            var wrongColorTray = new TrayState
            {
                Id = 1,
                TargetDish = DishType.Pizza,
                Items = prepTray.Items
            };
            Assert.IsNull(BistroRules.CheckTrayOrderReady(wrongColorTray));

            var matchingClocheTray = new TrayState
            {
                Id = 2,
                TargetDish = DishType.Sushi,
                Items = new List<DishItemState>
                {
                    new DishItemState(DishType.Sushi, true),
                    new DishItemState(DishType.Sushi, false),
                    new DishItemState(DishType.Sushi, false),
                    new DishItemState(DishType.Sushi, false)
                }
            };
            Assert.IsNull(BistroRules.CheckTrayOrderReady(matchingClocheTray));

            matchingClocheTray.Items[0].Mystery = false;
            Assert.AreEqual(DishType.Sushi, BistroRules.CheckTrayOrderReady(matchingClocheTray));
        }

        [Test]
        public void RevealExposedCloches_OnlyOpensBottomOfUnlockedTray()
        {
            var trays = new List<TrayState>
            {
                new TrayState
                {
                    Id = 0,
                    LockCount = 0,
                    Items = new List<DishItemState>
                    {
                        new DishItemState(DishType.Donut, true),
                        new DishItemState(DishType.Ramen, true)
                    }
                },
                new TrayState
                {
                    Id = 1,
                    LockCount = 1,
                    Items = new List<DishItemState>
                    {
                        new DishItemState(DishType.Fries, true)
                    }
                }
            };

            var revealed = BistroRules.RevealExposedCloches(trays);
            Assert.AreEqual(1, revealed.Count);
            Assert.AreEqual(0, revealed[0].TrayIndex);
            Assert.AreEqual(1, revealed[0].SlotIndex);
            Assert.AreEqual(DishType.Ramen, revealed[0].Dish);
            Assert.IsTrue(trays[0].Items[0].Mystery);
            Assert.IsFalse(trays[0].Items[1].Mystery);
            Assert.IsTrue(trays[1].Items[0].Mystery);
        }

        [Test]
        public void CustomerOrders_HavePositivePatienceTimersAndClonePreservesThem()
        {
            for (int lvl = 1; lvl <= BistroCatalog.TotalLevels; lvl++)
            {
                var data = BistroLevelGenerator.BuildLevel(lvl);
                foreach (var cust in data.CustomerQueue)
                {
                    Assert.Greater(cust.MaxTime, 0f, $"Level {lvl} customer missing MaxTime.");
                    Assert.AreEqual(cust.MaxTime, cust.TimeRemaining, $"Level {lvl} customer TimeRemaining mismatch.");
                }
            }

            var original = new CustomerOrderState
            {
                Id = 3,
                Dish = DishType.Ramen,
                CustomerPresetIndex = 2,
                Served = false,
                MaxTime = 60f,
                TimeRemaining = 14.5f
            };
            var clone = original.Clone();
            Assert.AreEqual(60f, clone.MaxTime);
            Assert.AreEqual(14.5f, clone.TimeRemaining);
        }
    }
}
