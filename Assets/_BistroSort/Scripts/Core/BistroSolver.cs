using System;
using System.Collections.Generic;
using System.Text;

namespace BistroSort.Core
{
    public struct SolveResult
    {
        public bool Solvable;
        public MoveHint? HintMove;
    }

    public static class BistroSolver
    {
        private struct SearchNode
        {
            public List<TrayState> Trays;
            public int Served;
            public int Depth;
            public int Score;
            public MoveHint? FirstMove;
        }

        private sealed class MaxHeap
        {
            private readonly List<SearchNode> _items = new List<SearchNode>(256);

            public int Count => _items.Count;

            public void Push(SearchNode node)
            {
                _items.Add(node);
                int idx = _items.Count - 1;
                while (idx > 0)
                {
                    int parent = (idx - 1) >> 1;
                    if (_items[parent].Score >= _items[idx].Score) break;
                    (_items[parent], _items[idx]) = (_items[idx], _items[parent]);
                    idx = parent;
                }
            }

            public SearchNode Pop()
            {
                var top = _items[0];
                int lastIdx = _items.Count - 1;
                _items[0] = _items[lastIdx];
                _items.RemoveAt(lastIdx);

                int idx = 0;
                int count = _items.Count;
                while (true)
                {
                    int left = (idx << 1) + 1;
                    if (left >= count) break;
                    int right = left + 1;
                    int best = (right < count && _items[right].Score > _items[left].Score) ? right : left;
                    if (_items[idx].Score >= _items[best].Score) break;
                    (_items[idx], _items[best]) = (_items[best], _items[idx]);
                    idx = best;
                }
                return top;
            }
        }

        private static string EncodeState(IList<TrayState> trays, int served)
        {
            var tokens = new string[trays.Count];
            var sb = new StringBuilder(32);

            for (int i = 0; i < trays.Count; i++)
            {
                var t = trays[i];
                sb.Clear();
                sb.Append(t.TargetDish.HasValue ? BistroCatalog.Dishes[t.TargetDish.Value].Id : "P");
                if (t.LockCount > 0)
                {
                    sb.Append('L');
                    sb.Append(t.LockCount);
                }
                sb.Append(':');

                for (int k = 0; k < t.Items.Count; k++)
                {
                    if (k > 0) sb.Append(',');
                    var it = t.Items[k];
                    sb.Append(BistroCatalog.Dishes[it.Dish].ShortCode);
                    if (it.Mystery) sb.Append('?');
                }
                tokens[i] = sb.ToString();
            }

            Array.Sort(tokens, StringComparer.Ordinal);
            return $"{served}|{string.Join(";", tokens)}";
        }

        private static int EvaluateHeuristic(IList<TrayState> trays, int served, int depth)
        {
            int score = served * 1000 - depth * 5;

            for (int i = 0; i < trays.Count; i++)
            {
                var t = trays[i];
                int count = t.Items.Count;
                if (count == 0)
                {
                    score += 35;
                    continue;
                }

                // Reward aligned prefix on matching colored serving trays
                if (t.TargetDish.HasValue && t.LockCount == 0)
                {
                    DishType target = t.TargetDish.Value;
                    int prefix = 0;
                    while (prefix < count && !t.Items[prefix].Mystery && t.Items[prefix].Dish == target)
                    {
                        prefix++;
                    }
                    if (prefix > 0)
                    {
                        score += prefix * 45 + prefix * prefix * 15;
                    }
                }

                // Reward contiguous revealed stacks and penalize items blocking cloches
                int mysteryCount = 0;
                for (int k = 0; k < count; k++)
                {
                    var it = t.Items[k];
                    if (it.Mystery)
                    {
                        mysteryCount++;
                        score -= (count - 1 - k) * 14;
                    }
                    else if (k > 0 && !t.Items[k - 1].Mystery && t.Items[k - 1].Dish == it.Dish)
                    {
                        score += 14;
                    }
                }
                if (mysteryCount == 0 && count > 1)
                {
                    bool uniform = true;
                    DishType first = t.Items[0].Dish;
                    for (int k = 1; k < count; k++)
                    {
                        if (t.Items[k].Dish != first)
                        {
                            uniform = false;
                            break;
                        }
                    }
                    if (uniform) score += 20;
                }
            }

            return score;
        }

        public static SolveResult SolveBistro(IList<TrayState> initialTrays, int ordersRemaining, int maxStates = 12000)
        {
            var startTrays = BistroRules.CloneTrays(initialTrays);
            BistroRules.RevealExposedCloches(startTrays);

            var visited = new HashSet<string>(StringComparer.Ordinal);
            var heap = new MaxHeap();

            heap.Push(new SearchNode
            {
                Trays = startTrays,
                Served = 0,
                Depth = 0,
                Score = EvaluateHeuristic(startTrays, 0, 0),
                FirstMove = null
            });
            visited.Add(EncodeState(startTrays, 0));

            int expanded = 0;
            while (heap.Count > 0 && expanded < maxStates)
            {
                var curr = heap.Pop();
                expanded++;

                if (curr.Served >= ordersRemaining)
                {
                    return new SolveResult
                    {
                        Solvable = true,
                        HintMove = curr.FirstMove
                    };
                }

                int n = curr.Trays.Count;
                for (int i = 0; i < n; i++)
                {
                    var src = curr.Trays[i];
                    var maybeStack = BistroRules.GetMovableStack(src);
                    if (!maybeStack.HasValue) continue;
                    var stack = maybeStack.Value;

                    bool wholeHomogeneous = stack.StartIndex == 0;

                    for (int j = 0; j < n; j++)
                    {
                        if (i == j) continue;
                        var dst = curr.Trays[j];
                        if (dst.LockCount > 0) continue;

                        if (wholeHomogeneous && dst.Items.Count == 0 && !src.TargetDish.HasValue && !dst.TargetDish.HasValue)
                        {
                            continue;
                        }

                        if (BistroRules.CanDropOnTray(dst, stack.Dish, stack.Count))
                        {
                            var nextTrays = BistroRules.CloneTrays(curr.Trays);
                            var moved = nextTrays[i].Items.GetRange(stack.StartIndex, stack.Count);
                            nextTrays[i].Items.RemoveRange(stack.StartIndex, stack.Count);
                            nextTrays[j].Items.AddRange(moved);

                            int nextServed = curr.Served;
                            var readyDish = BistroRules.CheckTrayOrderReady(nextTrays[j]);
                            if (readyDish.HasValue)
                            {
                                nextTrays[j].Items.Clear();
                                nextServed++;
                                for (int k = 0; k < nextTrays.Count; k++)
                                {
                                    if (nextTrays[k].LockCount > 0) nextTrays[k].LockCount--;
                                }
                            }
                            BistroRules.RevealExposedCloches(nextTrays);

                            string key = EncodeState(nextTrays, nextServed);
                            if (visited.Add(key))
                            {
                                int nextDepth = curr.Depth + 1;
                                heap.Push(new SearchNode
                                {
                                    Trays = nextTrays,
                                    Served = nextServed,
                                    Depth = nextDepth,
                                    Score = EvaluateHeuristic(nextTrays, nextServed, nextDepth),
                                    FirstMove = curr.FirstMove ?? new MoveHint
                                    {
                                        FromTrayId = src.Id,
                                        ToTrayId = dst.Id,
                                        StartIndex = stack.StartIndex,
                                        Count = stack.Count
                                    }
                                });
                            }
                        }
                    }
                }
            }

            return new SolveResult
            {
                Solvable = false,
                HintMove = null
            };
        }

        public static MoveHint? FindAnyLegalMove(IList<TrayState> trays)
        {
            for (int i = 0; i < trays.Count; i++)
            {
                var maybeStack = BistroRules.GetMovableStack(trays[i]);
                if (!maybeStack.HasValue) continue;
                var stack = maybeStack.Value;

                for (int j = 0; j < trays.Count; j++)
                {
                    if (i == j) continue;
                    if (BistroRules.CanDropOnTray(trays[j], stack.Dish, stack.Count))
                    {
                        return new MoveHint
                        {
                            FromTrayId = trays[i].Id,
                            ToTrayId = trays[j].Id,
                            StartIndex = stack.StartIndex,
                            Count = stack.Count
                        };
                    }
                }
            }
            return null;
        }
    }
}
