using System;
using System.Collections.Generic;
using BistroSort.Core;
using UnityEngine;

namespace BistroSort.Rendering
{
    /// <summary>
    /// Runtime procedural anti-aliased 2D sprite generator matching the HTML5 Canvas vector illustrations
    /// (all 8 dishes, Silver Dome Cloche, 8 customer portraits, trays, bubbles, and crisp HUD icons).
    /// </summary>
    public sealed class BistroVectorSprites
    {
        private readonly Dictionary<DishType, Sprite> _dishSprites = new Dictionary<DishType, Sprite>();
        private readonly Dictionary<int, Sprite> _customerNormalSprites = new Dictionary<int, Sprite>();
        private readonly Dictionary<int, Sprite> _customerHappySprites = new Dictionary<int, Sprite>();

        public Sprite ClocheSprite { get; private set; }
        public Sprite RoundedRectWhite { get; private set; }
        public Sprite RoundedCardBorder { get; private set; }
        public Sprite PillWhite { get; private set; }
        public Sprite PillBorder { get; private set; }
        public Sprite CircleWhite { get; private set; }
        public Sprite RingSprite { get; private set; }
        public Sprite DashedCircle { get; private set; }
        public Sprite StarSprite { get; private set; }
        public Sprite CheckeredTileSprite { get; private set; }
        public Sprite SpeechBubbleSprite { get; private set; }
        public Sprite SpeechBubbleBorderSprite { get; private set; }
        public Sprite SpeechBubbleTailSprite { get; private set; }
        public Sprite TrayBodySprite { get; private set; }
        public Sprite TrayUWallSprite { get; private set; }
        public Sprite TrayDashedLipSprite { get; private set; }
        public Sprite TrayDashedHighlightSprite { get; private set; }

        // Crisp HUD & Modal Vector Icons (no OS emoji font dependency)
        public Sprite LockIcon { get; private set; }
        public Sprite MiniClockIcon { get; private set; }
        public Sprite SoundOnIcon { get; private set; }
        public Sprite SoundOffIcon { get; private set; }
        public Sprite UndoIcon { get; private set; }
        public Sprite HintIcon { get; private set; }
        public Sprite PrepTrayIcon { get; private set; }
        public Sprite RestartIcon { get; private set; }
        public Sprite VictoryBadgeIcon { get; private set; }
        public Sprite DeadlockBadgeIcon { get; private set; }
        public Sprite FailedTimerIcon { get; private set; }
        public Sprite HeartSprite { get; private set; }

        public BistroVectorSprites()
        {
            BuildUiPrimitives();
            BuildIcons();
            BuildDishes();
            BuildCustomers();
        }

        public Sprite GetDishSprite(DishType dish, bool mystery)
        {
            if (mystery) return ClocheSprite;
            return _dishSprites[dish];
        }

        public Sprite GetCustomerSprite(int presetIndex, bool celebrating)
        {
            int idx = Mathf.Abs(presetIndex) % BistroCatalog.Customers.Length;
            return celebrating ? _customerHappySprites[idx] : _customerNormalSprites[idx];
        }

        // =====================================================================
        // 1. UI PRIMITIVES
        // =====================================================================
        private void BuildUiPrimitives()
        {
            RoundedRectWhite = CreateRoundedRectSprite(128, 128, 28f, Color.white, Color.clear, 0f, 32, 200f);
            RoundedCardBorder = CreateRoundedRectSprite(128, 128, 28f, Color.clear, Color.white, 4.4f, 32, 200f);
            PillWhite = CreatePillSprite(128, 44, Color.white, Color.clear, 0f, 200f);
            PillBorder = CreatePillSprite(128, 44, Color.clear, Color.white, 4.0f, 200f);
            CircleWhite = CreateCircleSprite(64);
            RingSprite = CreateRingSprite(96, 6f);
            DashedCircle = CreateDashedRoundedRectSprite(96, 96, 20f, 3f, 6f, 4f);
            StarSprite = CreateStarSprite(64);
            HeartSprite = CreateHeartSprite(48);
            CheckeredTileSprite = CreateCheckeredTileSprite(72);
            SpeechBubbleSprite = CreateRoundedRectSprite(152, 88, 24f, Color.white, Color.clear, 0f, 28, 200f);
            SpeechBubbleBorderSprite = CreateRoundedRectSprite(152, 88, 24f, Color.clear, Color.white, 4.8f, 28, 200f);
            SpeechBubbleTailSprite = CreateBubbleTailSprite(28, 18, 200f);
            TrayBodySprite = CreateRoundedRectSprite(96, 160, 18f, Color.white, Color.clear, 0f, 22);
            TrayUWallSprite = CreateOpenBottomUWallSprite(96, 160, 18f, 4.2f, 22);
            TrayDashedLipSprite = CreateDashedLineSprite(96, 8, 6, 6);
            TrayDashedHighlightSprite = CreateDashedRoundedRectSprite(112, 184, 20f, 3.5f, 8f, 5f);
        }

        // =====================================================================
        // 2. DISHES & SILVER CLOCHE (Exact match to HTML drawDishIcon)
        // =====================================================================
        private void BuildDishes()
        {
            const int S = 144;
            const float R = 48f; // matches radius relative to S

            ClocheSprite = RenderCanvas(S, S, c =>
            {
                DrawPlateAndShadow(c, S * 0.5f, S * 0.5f, R);
                float cx = S * 0.5f;
                float cy = S * 0.5f;

                // Metallic dome gradient
                c.FillHalfCircleGradient(cx, cy + R * 0.24f, R * 0.82f,
                    Hex("#F8FAFC"), Hex("#94A3B8"), Hex("#475569"),
                    Hex("#334155"), 2.6f);

                // Top knob
                c.FillCircle(cx, cy - R * 0.65f, R * 0.16f, Hex("#E2E8F0"));
                c.StrokeCircle(cx, cy - R * 0.65f, R * 0.16f, Hex("#334155"), 2.4f);

                // Bold white '?'
                DrawQuestionMark(c, cx, cy - R * 0.14f, R * 0.36f, Color.white);
            });

            _dishSprites[DishType.Pizza] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                Vector2 top = new Vector2(cx, cy - R * 0.78f);
                Vector2 right = new Vector2(cx + R * 0.72f, cy + R * 0.45f);
                Vector2 left = new Vector2(cx - R * 0.72f, cy + R * 0.45f);
                Vector2 midCurve = new Vector2(cx, cy + R * 0.60f);

                // Cheese wedge
                var pts = BuildCurvedWedge(top, right, midCurve, left);
                c.FillPolygon(pts, Hex("#FACC15"));
                c.StrokePolygon(pts, Hex("#B45309"), 2.5f);

                // Thick golden crust
                c.StrokeQuadCurve(
                    new Vector2(cx + R * 0.66f, cy + R * 0.42f),
                    new Vector2(cx, cy + R * 0.62f),
                    new Vector2(cx - R * 0.66f, cy + R * 0.42f),
                    Hex("#D97706"), 6.2f);

                // 3 Pepperoni slices
                c.FillCircle(cx, cy - R * 0.25f, R * 0.15f, Hex("#DC2626"));
                c.FillCircle(cx - R * 0.24f, cy + R * 0.16f, R * 0.15f, Hex("#DC2626"));
                c.FillCircle(cx + R * 0.24f, cy + R * 0.16f, R * 0.15f, Hex("#DC2626"));
            });

            _dishSprites[DishType.Burger] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                // Bottom bun
                c.FillRoundRect(cx - R * 0.66f, cy + R * 0.16f, R * 1.32f, R * 0.25f, 7f, Hex("#D97706"));
                // Patty
                c.FillRoundRect(cx - R * 0.74f, cy - R * 0.04f, R * 1.48f, R * 0.23f, 7f, Hex("#5C2D16"));
                // Lettuce
                c.FillRoundRect(cx - R * 0.76f, cy - R * 0.14f, R * 1.52f, R * 0.12f, 5f, Hex("#22C55E"));

                // Melted cheese triangle
                var cheese = new[]
                {
                    new Vector2(cx - R * 0.48f, cy - R * 0.04f),
                    new Vector2(cx + R * 0.48f, cy - R * 0.04f),
                    new Vector2(cx, cy + R * 0.14f)
                };
                c.FillPolygon(cheese, Hex("#FACC15"));

                // Top bun dome
                c.FillHalfCircle(cx, cy - R * 0.14f, R * 0.68f, Hex("#F59E0B"), Hex("#92400E"), 2.4f);

                // Sesame seeds
                Color seed = Hex("#FEF3C7");
                c.FillEllipse(cx - R * 0.24f, cy - R * 0.44f, 4.0f, 2.3f, -0.3f, seed);
                c.FillEllipse(cx + R * 0.22f, cy - R * 0.44f, 4.0f, 2.3f, 0.3f, seed);
                c.FillEllipse(cx, cy - R * 0.56f, 4.0f, 2.3f, 0f, seed);
            });

            _dishSprites[DishType.Sushi] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                // Rice block
                c.FillRoundRect(cx - R * 0.65f, cy - R * 0.08f, R * 1.30f, R * 0.45f, 12f, Hex("#F8FAFC"));
                c.StrokeRoundRect(cx - R * 0.65f, cy - R * 0.08f, R * 1.30f, R * 0.45f, 12f, Hex("#94A3B8"), 2.4f);

                // Salmon topping
                c.FillRoundRect(cx - R * 0.74f, cy - R * 0.42f, R * 1.48f, R * 0.40f, 13f, Hex("#FB7185"));
                c.StrokeRoundRect(cx - R * 0.74f, cy - R * 0.42f, R * 1.48f, R * 0.40f, 13f, Hex("#BE123C"), 2.4f);

                // Diagonal salmon stripes
                Color stripe = Hex("#FFE4E6");
                c.DrawLine(cx - R * 0.35f, cy - R * 0.36f, cx - R * 0.20f, cy - R * 0.08f, stripe, 2.5f);
                c.DrawLine(cx, cy - R * 0.36f, cx + R * 0.15f, cy - R * 0.08f, stripe, 2.5f);
                c.DrawLine(cx + R * 0.34f, cy - R * 0.36f, cx + R * 0.48f, cy - R * 0.08f, stripe, 2.5f);

                // Nori seaweed wrap
                c.FillRect(cx - R * 0.16f, cy - R * 0.43f, R * 0.32f, R * 0.80f, Hex("#1E293B"));
            });

            _dishSprites[DishType.Taco] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                // Lettuce
                c.FillHalfCircle(cx, cy + R * 0.06f, R * 0.72f, Hex("#22C55E"), Color.clear, 0f);
                // Tomato
                c.FillCircle(cx - R * 0.25f, cy - R * 0.34f, R * 0.14f, Hex("#EF4444"));
                c.FillCircle(cx + R * 0.25f, cy - R * 0.34f, R * 0.14f, Hex("#EF4444"));

                // Crispy taco shell
                c.FillHalfCircle(cx, cy + R * 0.36f, R * 0.76f, Hex("#FBBF24"), Hex("#B45309"), 2.8f);

                // Shell texture dots
                Color dot = Hex("#D97706");
                c.FillCircle(cx - R * 0.25f, cy + R * 0.08f, 3.2f, dot);
                c.FillCircle(cx + R * 0.20f, cy + R * 0.04f, 3.2f, dot);
                c.FillCircle(cx, cy + R * 0.18f, 3.2f, dot);
            });

            _dishSprites[DishType.Donut] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                // Golden dough
                c.FillCircle(cx, cy - R * 0.04f, R * 0.68f, Hex("#E09F5A"));
                c.StrokeCircle(cx, cy - R * 0.04f, R * 0.68f, Hex("#92400E"), 2.5f);

                // Pink frosting
                c.FillCircle(cx, cy - R * 0.08f, R * 0.62f, Hex("#F472B6"));

                // Center hole
                c.FillCircle(cx, cy - R * 0.06f, R * 0.22f, Color.white);
                c.StrokeCircle(cx, cy - R * 0.06f, R * 0.22f, Hex("#DB2777"), 2.2f);

                // Sprinkles
                c.FillRect(cx - R * 0.42f, cy - R * 0.34f, 8.5f, 3.6f, Hex("#FACC15"));
                c.FillRect(cx + R * 0.28f, cy - R * 0.30f, 8.5f, 3.6f, Hex("#38BDF8"));
                c.FillRect(cx - R * 0.32f, cy + R * 0.22f, 8.5f, 3.6f, Hex("#4ADE80"));
                c.FillRect(cx + R * 0.22f, cy + R * 0.24f, 8.5f, 3.6f, Color.white);
            });

            _dishSprites[DishType.Cupcake] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                var wrapper = new[]
                {
                    new Vector2(cx - R * 0.52f, cy - R * 0.06f),
                    new Vector2(cx + R * 0.52f, cy - R * 0.06f),
                    new Vector2(cx + R * 0.38f, cy + R * 0.42f),
                    new Vector2(cx - R * 0.38f, cy + R * 0.42f)
                };
                c.FillPolygon(wrapper, Hex("#60A5FA"));
                c.StrokePolygon(wrapper, Hex("#1D4ED8"), 2.4f);

                // Frosting tiers
                c.FillHalfCircle(cx, cy - R * 0.14f, R * 0.56f, Hex("#C084FC"), Hex("#6B21A8"), 2.4f);
                c.FillHalfCircle(cx, cy - R * 0.44f, R * 0.34f, Hex("#E9D5FF"), Hex("#6B21A8"), 2.4f);

                // Cherry
                c.FillCircle(cx, cy - R * 0.68f, R * 0.16f, Hex("#EF4444"));
            });

            _dishSprites[DishType.Fries] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                float[] offsets = { -0.36f, -0.18f, 0f, 0.18f, 0.36f };
                for (int idx = 0; idx < offsets.Length; idx++)
                {
                    float topY = cy - R * (0.64f + (idx % 2) * 0.14f);
                    float fx = cx + R * offsets[idx] - 5.5f;
                    c.FillRoundRect(fx, topY, 11f, R * 0.65f, 3.5f, Hex("#FACC15"));
                    c.StrokeRoundRect(fx, topY, 11f, R * 0.65f, 3.5f, Hex("#A16207"), 2.0f);
                }

                // Red fries carton with curved top
                var carton = new List<Vector2>
                {
                    new Vector2(cx - R * 0.52f, cy - R * 0.14f)
                };
                for (int i = 1; i <= 10; i++)
                {
                    float t = i / 10f;
                    Vector2 p = EvalQuad(
                        new Vector2(cx - R * 0.52f, cy - R * 0.14f),
                        new Vector2(cx, cy - R * 0.02f),
                        new Vector2(cx + R * 0.52f, cy - R * 0.14f),
                        t);
                    carton.Add(p);
                }
                carton.Add(new Vector2(cx + R * 0.38f, cy + R * 0.44f));
                carton.Add(new Vector2(cx - R * 0.38f, cy + R * 0.44f));

                var poly = carton.ToArray();
                c.FillPolygon(poly, Hex("#EF4444"));
                c.StrokePolygon(poly, Hex("#991B1B"), 2.5f);
            });

            _dishSprites[DishType.Ramen] = RenderCanvas(S, S, c =>
            {
                float cx = S * 0.5f, cy = S * 0.5f;
                DrawPlateAndShadow(c, cx, cy, R);

                // Noodles dome
                c.FillHalfCircle(cx, cy - R * 0.12f, R * 0.56f, Hex("#FEF08A"), Hex("#CA8A04"), 2.3f);

                // Soft-boiled egg
                c.FillCircle(cx - R * 0.22f, cy - R * 0.34f, R * 0.16f, Color.white);
                c.FillCircle(cx - R * 0.22f, cy - R * 0.34f, R * 0.08f, Hex("#F59E0B"));

                // Chopsticks
                Color stick = Hex("#78350F");
                c.DrawLine(cx - R * 0.68f, cy - R * 0.56f, cx + R * 0.72f, cy - R * 0.44f, stick, 3.4f);
                c.DrawLine(cx - R * 0.68f, cy - R * 0.42f, cx + R * 0.72f, cy - R * 0.34f, stick, 3.4f);

                // Blue ramen bowl (lower half circle)
                c.FillBottomHalfCircle(cx, cy - R * 0.12f, R * 0.68f, Hex("#0284C7"), Hex("#075985"), 2.6f);
            });
        }

        private static void DrawPlateAndShadow(PixelCanvas c, float cx, float cy, float r)
        {
            // Soft shadow
            c.FillEllipse(cx, cy + r * 0.78f, r * 0.84f, r * 0.26f, 0f, new Color(42f / 255f, 24f / 255f, 12f / 255f, 0.18f));
            // White porcelain plate
            c.FillEllipse(cx, cy + r * 0.35f, r * 0.90f, r * 0.35f, 0f, Color.white);
            c.StrokeEllipse(cx, cy + r * 0.35f, r * 0.90f, r * 0.35f, Hex("#CBD5E1"), 2.5f);
        }

        // =====================================================================
        // 3. CUSTOMER PORTRAITS (Exact match to HTML drawCustomerAtCounter)
        // =====================================================================
        private void BuildCustomers()
        {
            for (int i = 0; i < BistroCatalog.Customers.Length; i++)
            {
                var preset = BistroCatalog.Customers[i];
                _customerNormalSprites[i] = BuildCustomerPortrait(preset, false);
                _customerHappySprites[i] = BuildCustomerPortrait(preset, true);
            }
        }

        private static Sprite BuildCustomerPortrait(CustomerPreset cust, bool celebrating)
        {
            const int W = 128;
            const int H = 128;
            const float scale = 2.0f;
            float cx = W * 0.5f;
            float cy = H * 0.58f;
            Color dark = Hex("#3D291A");
            Color eyeDark = Hex("#2D1B10");

            return RenderCanvas(W, H, c =>
            {
                // Torso / Shoulders (half circle at bottom)
                c.FillHalfCircle(cx, cy + 28f * scale * 0.5f, 21f * scale, cust.Outfit, dark, 3.5f);

                // Head
                c.FillCircle(cx, cy - 6f * scale, 16f * scale, cust.Skin);
                c.StrokeCircle(cx, cy - 6f * scale, 16f * scale, dark, 3.2f);

                // Hair / Hat
                if (cust.Style == CustomerHairStyle.Chef)
                {
                    c.FillRoundRect(cx - 13f * scale, cy - 30f * scale, 26f * scale, 14f * scale, 10f, Color.white);
                    c.StrokeRoundRect(cx - 13f * scale, cy - 30f * scale, 26f * scale, 14f * scale, 10f, dark, 3.0f);
                }
                else if (cust.Style == CustomerHairStyle.Bun)
                {
                    c.FillCircle(cx, cy - 24f * scale, 8f * scale, cust.Hair);
                    c.FillArcCap(cx, cy - 9f * scale, 16.5f * scale, cust.Hair);
                }
                else
                {
                    c.FillArcCap(cx, cy - 9f * scale, 16.8f * scale, cust.Hair);
                }

                // Eyes
                if (celebrating)
                {
                    DrawTinyHeart(c, cx - 6f * scale, cy - 7f * scale, 5.5f, eyeDark);
                    DrawTinyHeart(c, cx + 6f * scale, cy - 7f * scale, 5.5f, eyeDark);
                }
                else
                {
                    c.FillCircle(cx - 5.5f * scale, cy - 7f * scale, 2.2f * scale, eyeDark);
                    c.FillCircle(cx + 5.5f * scale, cy - 7f * scale, 2.2f * scale, eyeDark);
                }

                // Smile arc
                c.StrokeSmileArc(cx, cy - 4f * scale, 4.8f * scale, eyeDark, 2.8f);
            });
        }

        // =====================================================================
        // 4. HUD & MODAL VECTOR ICONS
        // =====================================================================
        private void BuildIcons()
        {
            LockIcon = RenderCanvas(48, 48, c =>
            {
                Color body = Hex("#3D291A");
                c.StrokeHalfCircle(24, 19, 8.5f, body, 4.2f);
                c.FillRoundRect(12, 19, 24, 19, 4.5f, body);
                c.FillCircle(24, 27, 2.6f, Hex("#FACC15"));
                c.FillRect(22.7f, 28f, 2.6f, 5f, Hex("#FACC15"));
            });

            MiniClockIcon = RenderCanvas(48, 48, c =>
            {
                Color ink = Hex("#3D291A");
                // Tiny top alarm ears + button
                c.FillCircle(13, 12, 4.5f, ink);
                c.FillCircle(35, 12, 4.5f, ink);
                c.FillRect(22, 6, 4, 5, ink);
                // Clock face
                c.FillCircle(24, 26, 15.5f, Color.white);
                c.StrokeCircle(24, 26, 15.5f, ink, 3.6f);
                // Hands (12 o'clock and ~2 o'clock)
                c.DrawLine(24, 26, 24, 16, ink, 3.0f);
                c.DrawLine(24, 26, 31, 29, Hex("#E03131"), 2.8f);
                c.FillCircle(24, 26, 2.3f, ink);
            });

            SoundOnIcon = RenderCanvas(48, 48, c =>
            {
                Color ink = Hex("#4A301B");
                var cone = new[]
                {
                    new Vector2(10, 19), new Vector2(18, 19),
                    new Vector2(28, 11), new Vector2(28, 37),
                    new Vector2(18, 29), new Vector2(10, 29)
                };
                c.FillPolygon(cone, ink);
                c.StrokeRightArc(29, 24, 7f, ink, 3.0f);
                c.StrokeRightArc(29, 24, 12.5f, ink, 3.0f);
            });

            SoundOffIcon = RenderCanvas(48, 48, c =>
            {
                Color ink = Hex("#4A301B");
                var cone = new[]
                {
                    new Vector2(10, 19), new Vector2(18, 19),
                    new Vector2(28, 11), new Vector2(28, 37),
                    new Vector2(18, 29), new Vector2(10, 29)
                };
                c.FillPolygon(cone, ink);
                Color cross = Hex("#E03131");
                c.DrawLine(32, 17, 42, 31, cross, 3.6f);
                c.DrawLine(42, 17, 32, 31, cross, 3.6f);
            });

            UndoIcon = RenderCanvas(48, 48, c =>
            {
                Color ink = Hex("#4A301B");
                c.StrokeArc(26, 26, 11f, -Mathf.PI * 0.85f, Mathf.PI * 0.45f, ink, 4.0f);
                var head = new[] { new Vector2(10, 20), new Vector2(20, 14), new Vector2(19, 26) };
                c.FillPolygon(head, ink);
            });

            HintIcon = RenderCanvas(48, 48, c =>
            {
                Color bulb = Hex("#F59E0B");
                Color rim = Hex("#78350F");
                c.FillCircle(24, 19, 10.5f, bulb);
                c.StrokeCircle(24, 19, 10.5f, rim, 2.2f);
                c.FillRoundRect(18, 27, 12, 8, 3f, bulb);
                c.FillRoundRect(19, 36, 10, 4, 2f, rim);
                c.FillCircle(21, 16, 2.5f, Hex("#FEF3C7"));
            });

            PrepTrayIcon = RenderCanvas(48, 48, c =>
            {
                Color steel = Hex("#475569");
                c.FillRoundRect(9, 14, 30, 20, 6f, Hex("#CBD5E1"));
                c.StrokeRoundRect(9, 14, 30, 20, 6f, steel, 3.0f);
                c.FillRect(22, 18, 4, 12, steel);
                c.FillRect(18, 22, 12, 4, steel);
            });

            RestartIcon = RenderCanvas(48, 48, c =>
            {
                Color ink = Hex("#4A301B");
                c.StrokeArc(24, 24, 12f, -Mathf.PI * 0.25f, Mathf.PI * 1.35f, ink, 4.0f);
                var head = new[] { new Vector2(36, 13), new Vector2(38, 24), new Vector2(27, 21) };
                c.FillPolygon(head, ink);
            });

            VictoryBadgeIcon = RenderCanvas(96, 64, c =>
            {
                // Chef hat + golden counter bell
                Color dark = Hex("#3D291A");
                c.FillCircle(26, 24, 11f, Color.white);
                c.FillCircle(37, 21, 12f, Color.white);
                c.FillCircle(48, 24, 11f, Color.white);
                c.FillRoundRect(23, 28, 28, 16, 4f, Color.white);
                c.StrokeRoundRect(23, 28, 28, 16, 4f, dark, 2.4f);

                // Golden bell on right
                c.FillHalfCircle(69, 43, 14f, Hex("#FACC15"), Hex("#B45309"), 2.4f);
                c.FillCircle(69, 27, 3.5f, Hex("#B45309"));
                c.FillRoundRect(53, 43, 32, 6, 3f, Hex("#78350F"));
            });

            DeadlockBadgeIcon = RenderCanvas(96, 64, c =>
            {
                // Skillet + flame
                Color pan = Hex("#334155");
                c.FillRoundRect(46, 36, 26, 6, 3f, Hex("#78350F"));
                c.FillCircle(36, 36, 16f, pan);
                c.FillCircle(36, 36, 12f, Hex("#1E293B"));
                // Flame
                c.FillCircle(68, 26, 9f, Hex("#EF4444"));
                c.FillCircle(68, 28, 5.5f, Hex("#FACC15"));
            });

            FailedTimerIcon = RenderCanvas(96, 64, c =>
            {
                // Red alarm clock badge
                Color dark = Hex("#7F1D1D");
                Color red = Hex("#E03131");
                c.FillCircle(33, 18, 8f, red);
                c.StrokeCircle(33, 18, 8f, dark, 2.2f);
                c.FillCircle(63, 18, 8f, red);
                c.StrokeCircle(63, 18, 8f, dark, 2.2f);
                c.FillCircle(48, 35, 20f, red);
                c.StrokeCircle(48, 35, 20f, dark, 2.6f);
                c.FillCircle(48, 35, 15f, Hex("#FFFDF9"));
                c.DrawLine(48, 35, 48, 25, dark, 3.0f);
                c.DrawLine(48, 35, 55, 38, red, 2.6f);
            });
        }

        // =====================================================================
        // 5. PIXEL RASTERIZER HELPERS
        // =====================================================================
        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.white;
        }

        private static Sprite RenderCanvas(int w, int h, Action<PixelCanvas> draw)
        {
            var pc = new PixelCanvas(w, h);
            draw(pc);
            return pc.ToSprite();
        }

        private static Sprite CreateRoundedRectSprite(int w, int h, float radius, Color fill, Color stroke, float strokeW, int borderPx, float ppu = 100f)
        {
            var pc = new PixelCanvas(w, h);
            if (fill.a > 0f) pc.FillRoundRect(strokeW * 0.5f, strokeW * 0.5f, w - strokeW, h - strokeW, radius, fill);
            if (stroke.a > 0f && strokeW > 0f) pc.StrokeRoundRect(strokeW * 0.5f, strokeW * 0.5f, w - strokeW, h - strokeW, radius, stroke, strokeW);
            return pc.ToSprite(new Vector4(borderPx, borderPx, borderPx, borderPx), ppu);
        }

        private static Sprite CreatePillSprite(int w, int h, Color fill, Color stroke, float strokeW, float ppu)
        {
            var pc = new PixelCanvas(w, h);
            float rad = (h - strokeW) * 0.5f;
            if (fill.a > 0f) pc.FillRoundRect(strokeW * 0.5f, strokeW * 0.5f, w - strokeW, h - strokeW, rad, fill);
            if (stroke.a > 0f && strokeW > 0f) pc.StrokeRoundRect(strokeW * 0.5f, strokeW * 0.5f, w - strokeW, h - strokeW, rad, stroke, strokeW);
            int cap = Mathf.CeilToInt(h * 0.5f) + 2;
            return pc.ToSprite(new Vector4(cap, 2, cap, 2), ppu);
        }

        private static Sprite CreateBubbleTailSprite(int w, int h, float ppu)
        {
            var pc = new PixelCanvas(w, h);
            pc.FillPolygon(new[]
            {
                new Vector2(2f, 0f),
                new Vector2(w - 2f, 0f),
                new Vector2(w * 0.5f, h - 2f)
            }, Color.white);
            return pc.ToSprite(default, ppu);
        }

        private static Sprite CreateOpenBottomUWallSprite(int w, int h, float radius, float strokeW, int borderPx)
        {
            var pc = new PixelCanvas(w, h);
            pc.StrokeOpenBottomRoundRect(strokeW * 0.5f, strokeW * 0.5f, w - strokeW, h - strokeW, radius, Color.white, strokeW);
            return pc.ToSprite(new Vector4(borderPx, 4, borderPx, borderPx));
        }

        private static Sprite CreateDashedLineSprite(int w, int h, int dash, int gap)
        {
            var pc = new PixelCanvas(w, h);
            float cy = h * 0.5f;
            for (int x = 0; x < w; x += dash + gap)
            {
                pc.FillRoundRect(x, cy - 1.5f, Mathf.Min(dash, w - x), 3f, 1.5f, Color.white);
            }
            return pc.ToSprite();
        }

        private static Sprite CreateDashedRoundedRectSprite(int w, int h, float radius, float strokeW, float dashLen, float gapLen)
        {
            var pc = new PixelCanvas(w, h);
            pc.StrokeDashedRoundRect(strokeW * 0.5f + 1f, strokeW * 0.5f + 1f, w - strokeW - 2f, h - strokeW - 2f, radius, Color.white, strokeW, dashLen, gapLen);
            return pc.ToSprite(new Vector4(24, 24, 24, 24));
        }

        private static Sprite CreateCircleSprite(int size)
        {
            var pc = new PixelCanvas(size, size);
            pc.FillCircle(size * 0.5f, size * 0.5f, size * 0.48f, Color.white);
            return pc.ToSprite();
        }

        private static Sprite CreateRingSprite(int size, float strokeW)
        {
            var pc = new PixelCanvas(size, size);
            pc.StrokeCircle(size * 0.5f, size * 0.5f, size * 0.44f, Color.white, strokeW);
            return pc.ToSprite();
        }

        private static Sprite CreateStarSprite(int size)
        {
            var pc = new PixelCanvas(size, size);
            float cx = size * 0.5f, cy = size * 0.5f;
            float outer = size * 0.45f;
            float inner = size * 0.20f;
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = -Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                float r = (i % 2 == 0) ? outer : inner;
                pts[i] = new Vector2(cx + Mathf.Cos(angle) * r, cy + Mathf.Sin(angle) * r);
            }
            pc.FillPolygon(pts, Color.white);
            return pc.ToSprite();
        }

        private static Sprite CreateHeartSprite(int size)
        {
            var pc = new PixelCanvas(size, size);
            DrawTinyHeart(pc, size * 0.5f, size * 0.5f, size * 0.36f, Color.white);
            return pc.ToSprite();
        }

        private static Sprite CreateCheckeredTileSprite(int size)
        {
            int half = size / 2;
            var pc = new PixelCanvas(size, size);
            Color c = new Color(1f, 1f, 1f, 0.32f);
            pc.FillRect(0, 0, half, half, c);
            pc.FillRect(half, half, half, half, c);
            return pc.ToSprite();
        }

        private static Sprite CreateSpeechBubbleSprite(int w, int h, bool filled)
        {
            var pc = new PixelCanvas(w, h);
            float boxH = h - 12f;
            if (filled)
            {
                pc.FillRoundRect(2f, 2f, w - 4f, boxH, 16f, Color.white);
                pc.FillPolygon(new[]
                {
                    new Vector2(w * 0.5f - 8f, boxH),
                    new Vector2(w * 0.5f + 8f, boxH),
                    new Vector2(w * 0.5f, h - 2f)
                }, Color.white);
            }
            else
            {
                pc.StrokeRoundRect(2.5f, 2.5f, w - 5f, boxH - 1f, 16f, Color.white, 3.2f);
            }
            return pc.ToSprite(new Vector4(20, 20, 20, 20));
        }

        private static void DrawTinyHeart(PixelCanvas c, float cx, float cy, float size, Color color)
        {
            float r = size * 0.45f;
            c.FillCircle(cx - r * 0.72f, cy - r * 0.25f, r, color);
            c.FillCircle(cx + r * 0.72f, cy - r * 0.25f, r, color);
            c.FillPolygon(new[]
            {
                new Vector2(cx - size * 0.80f, cy),
                new Vector2(cx + size * 0.80f, cy),
                new Vector2(cx, cy + size * 0.90f)
            }, color);
        }

        private static void DrawQuestionMark(PixelCanvas c, float cx, float cy, float scale, Color color)
        {
            c.StrokeArc(cx, cy - scale * 0.28f, scale * 0.48f, -Mathf.PI * 0.95f, Mathf.PI * 0.25f, color, scale * 0.32f);
            c.DrawLine(cx + scale * 0.34f, cy - scale * 0.05f, cx, cy + scale * 0.25f, color, scale * 0.32f);
            c.DrawLine(cx, cy + scale * 0.22f, cx, cy + scale * 0.42f, color, scale * 0.32f);
            c.FillCircle(cx, cy + scale * 0.75f, scale * 0.18f, color);
        }

        private static Vector2[] BuildCurvedWedge(Vector2 top, Vector2 right, Vector2 ctrl, Vector2 left)
        {
            var list = new List<Vector2> { top, right };
            for (int i = 1; i <= 10; i++)
            {
                list.Add(EvalQuad(right, ctrl, left, i / 10f));
            }
            return list.ToArray();
        }

        private static Vector2 EvalQuad(Vector2 a, Vector2 b, Vector2 c, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * b + t * t * c;
        }

        // =====================================================================
        // 6. ANTI-ALIASED 2D PIXEL CANVAS (Y-down coordinate system matching HTML)
        // =====================================================================
        private sealed class PixelCanvas
        {
            private readonly int _w;
            private readonly int _h;
            private readonly Color[] _pixels;

            public PixelCanvas(int w, int h)
            {
                _w = w;
                _h = h;
                _pixels = new Color[w * h];
            }

            public Sprite ToSprite(Vector4 border = default, float ppu = 100f)
            {
                var tex = new Texture2D(_w, _h, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                tex.SetPixels(_pixels);
                tex.Apply(false, true);
                return Sprite.Create(tex, new Rect(0, 0, _w, _h), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect, border);
            }

            private void Blend(int x, int yDown, Color src, float coverage)
            {
                if (x < 0 || x >= _w || yDown < 0 || yDown >= _h || coverage <= 0f) return;
                int yTex = _h - 1 - yDown;
                int idx = yTex * _w + x;

                float sa = src.a * Mathf.Clamp01(coverage);
                if (sa <= 0.001f) return;

                Color dst = _pixels[idx];
                float outA = sa + dst.a * (1f - sa);
                if (outA <= 0.0001f) return;

                _pixels[idx] = new Color(
                    (src.r * sa + dst.r * dst.a * (1f - sa)) / outA,
                    (src.g * sa + dst.g * dst.a * (1f - sa)) / outA,
                    (src.b * sa + dst.b * dst.a * (1f - sa)) / outA,
                    outA);
            }

            public void FillRect(float x, float y, float w, float h, Color color)
            {
                int minX = Mathf.Max(0, Mathf.FloorToInt(x));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(x + w));
                int minY = Mathf.Max(0, Mathf.FloorToInt(y));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(y + h));
                for (int py = minY; py <= maxY; py++)
                {
                    float cy = py + 0.5f;
                    float covY = Mathf.Clamp01(Mathf.Min(cy - y, y + h - cy) + 0.5f);
                    for (int px = minX; px <= maxX; px++)
                    {
                        float cx = px + 0.5f;
                        float covX = Mathf.Clamp01(Mathf.Min(cx - x, x + w - cx) + 0.5f);
                        Blend(px, py, color, covX * covY);
                    }
                }
            }

            public void FillCircle(float cx, float cy, float r, Color color)
            {
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + r + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + r + 2));
                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float d = Vector2.Distance(new Vector2(px + 0.5f, py + 0.5f), new Vector2(cx, cy)) - r;
                        Blend(px, py, color, 0.5f - d);
                    }
                }
            }

            public void StrokeCircle(float cx, float cy, float r, Color color, float width)
            {
                float halfW = width * 0.5f;
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - halfW - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + r + halfW + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - halfW - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + r + halfW + 2));
                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float dist = Mathf.Abs(Vector2.Distance(new Vector2(px + 0.5f, py + 0.5f), new Vector2(cx, cy)) - r) - halfW;
                        Blend(px, py, color, 0.5f - dist);
                    }
                }
            }

            public void FillHalfCircle(float cx, float cy, float r, Color fill, Color stroke, float strokeW)
            {
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - strokeW - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + r + strokeW + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - strokeW - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + strokeW + 2));
                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float x = px + 0.5f, y = py + 0.5f;
                        float dCircle = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) - r;
                        float dBottom = y - cy;
                        float sdf = Mathf.Max(dCircle, dBottom);
                        Blend(px, py, fill, 0.5f - sdf);
                        if (stroke.a > 0f && strokeW > 0f)
                        {
                            float strokeSdf = Mathf.Abs(sdf) - strokeW * 0.5f;
                            Blend(px, py, stroke, 0.5f - strokeSdf);
                        }
                    }
                }
            }

            public void FillHalfCircleGradient(float cx, float cy, float r, Color c0, Color c1, Color c2, Color stroke, float strokeW)
            {
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - strokeW - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + r + strokeW + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - strokeW - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + strokeW + 2));
                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float x = px + 0.5f, y = py + 0.5f;
                        float dCircle = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) - r;
                        float dBottom = y - cy;
                        float sdf = Mathf.Max(dCircle, dBottom);
                        float t = Mathf.Clamp01(((x - (cx - r)) + (y - (cy - r))) / (2.4f * r));
                        Color grad = t < 0.5f ? Color.Lerp(c0, c1, t * 2f) : Color.Lerp(c1, c2, (t - 0.5f) * 2f);
                        Blend(px, py, grad, 0.5f - sdf);
                        if (strokeW > 0f)
                        {
                            float strokeSdf = Mathf.Abs(sdf) - strokeW * 0.5f;
                            Blend(px, py, stroke, 0.5f - strokeSdf);
                        }
                    }
                }
            }

            public void FillBottomHalfCircle(float cx, float cy, float r, Color fill, Color stroke, float strokeW)
            {
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - strokeW - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + r + strokeW + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - strokeW - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + r + strokeW + 2));
                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float x = px + 0.5f, y = py + 0.5f;
                        float dCircle = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) - r;
                        float dTop = cy - y;
                        float sdf = Mathf.Max(dCircle, dTop);
                        Blend(px, py, fill, 0.5f - sdf);
                        if (stroke.a > 0f && strokeW > 0f)
                        {
                            float strokeSdf = Mathf.Abs(sdf) - strokeW * 0.5f;
                            Blend(px, py, stroke, 0.5f - strokeSdf);
                        }
                    }
                }
            }

            public void FillArcCap(float cx, float cy, float r, Color color)
            {
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + r + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + 2));
                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float x = px + 0.5f, y = py + 0.5f;
                        float dCircle = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) - r;
                        float dBottom = y - (cy - r * 0.08f);
                        float sdf = Mathf.Max(dCircle, dBottom);
                        Blend(px, py, color, 0.5f - sdf);
                    }
                }
            }

            public void FillEllipse(float cx, float cy, float rx, float ry, float rotRad, Color color)
            {
                float cos = Mathf.Cos(-rotRad), sin = Mathf.Sin(-rotRad);
                float maxR = Mathf.Max(rx, ry) + 2f;
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - maxR));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + maxR));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - maxR));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + maxR));

                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float dx = (px + 0.5f) - cx;
                        float dy = (py + 0.5f) - cy;
                        float lx = dx * cos - dy * sin;
                        float ly = dx * sin + dy * cos;
                        float norm = Mathf.Sqrt((lx * lx) / (rx * rx) + (ly * ly) / (ry * ry));
                        float approxDist = (norm - 1f) * Mathf.Min(rx, ry);
                        Blend(px, py, color, 0.5f - approxDist);
                    }
                }
            }

            public void StrokeEllipse(float cx, float cy, float rx, float ry, Color color, float width)
            {
                float halfW = width * 0.5f;
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - rx - halfW - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(cx + rx + halfW + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - ry - halfW - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(cy + ry + halfW + 2));

                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float dx = (px + 0.5f) - cx;
                        float dy = (py + 0.5f) - cy;
                        float norm = Mathf.Sqrt((dx * dx) / (rx * rx) + (dy * dy) / (ry * ry));
                        float approxDist = Mathf.Abs(norm - 1f) * Mathf.Min(rx, ry) - halfW;
                        Blend(px, py, color, 0.5f - approxDist);
                    }
                }
            }

            public void FillRoundRect(float x, float y, float w, float h, float r, Color color)
            {
                float rad = Mathf.Min(r, w * 0.5f, h * 0.5f);
                float cx = x + w * 0.5f, cy = y + h * 0.5f;
                float hx = w * 0.5f - rad, hy = h * 0.5f - rad;

                int minX = Mathf.Max(0, Mathf.FloorToInt(x - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(x + w + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(y - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(y + h + 2));

                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float dx = Mathf.Abs((px + 0.5f) - cx) - hx;
                        float dy = Mathf.Abs((py + 0.5f) - cy) - hy;
                        float sdf = new Vector2(Mathf.Max(dx, 0f), Mathf.Max(dy, 0f)).magnitude + Mathf.Min(Mathf.Max(dx, dy), 0f) - rad;
                        Blend(px, py, color, 0.5f - sdf);
                    }
                }
            }

            public void StrokeRoundRect(float x, float y, float w, float h, float r, Color color, float width)
            {
                float rad = Mathf.Min(r, w * 0.5f, h * 0.5f);
                float cx = x + w * 0.5f, cy = y + h * 0.5f;
                float hx = w * 0.5f - rad, hy = h * 0.5f - rad;
                float halfW = width * 0.5f;

                int minX = Mathf.Max(0, Mathf.FloorToInt(x - halfW - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(x + w + halfW + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(y - halfW - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(y + h + halfW + 2));

                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        float dx = Mathf.Abs((px + 0.5f) - cx) - hx;
                        float dy = Mathf.Abs((py + 0.5f) - cy) - hy;
                        float sdf = new Vector2(Mathf.Max(dx, 0f), Mathf.Max(dy, 0f)).magnitude + Mathf.Min(Mathf.Max(dx, dy), 0f) - rad;
                        Blend(px, py, color, 0.5f - (Mathf.Abs(sdf) - halfW));
                    }
                }
            }

            public void StrokeOpenBottomRoundRect(float x, float y, float w, float h, float r, Color color, float width)
            {
                float rad = Mathf.Min(r, w * 0.5f, h * 0.5f);
                DrawLine(x, y + h - 4f, x, y + rad, color, width);
                DrawLine(x + w, y + h - 4f, x + w, y + rad, color, width);
                DrawLine(x + rad, y, x + w - rad, y, color, width);
                StrokeArc(x + rad, y + rad, rad, Mathf.PI, Mathf.PI * 1.5f, color, width);
                StrokeArc(x + w - rad, y + rad, rad, Mathf.PI * 1.5f, Mathf.PI * 2f, color, width);
            }

            public void StrokeDashedRoundRect(float x, float y, float w, float h, float r, Color color, float width, float dash, float gap)
            {
                float rad = Mathf.Min(r, w * 0.5f, h * 0.5f);
                var pts = new List<Vector2>();
                void AddArc(float cx, float cy, float startA, float endA)
                {
                    for (int i = 0; i <= 8; i++)
                    {
                        float a = Mathf.Lerp(startA, endA, i / 8f);
                        pts.Add(new Vector2(cx + Mathf.Cos(a) * rad, cy + Mathf.Sin(a) * rad));
                    }
                }
                AddArc(x + rad, y + rad, Mathf.PI, Mathf.PI * 1.5f);
                AddArc(x + w - rad, y + rad, Mathf.PI * 1.5f, Mathf.PI * 2f);
                AddArc(x + w - rad, y + h - rad, 0f, Mathf.PI * 0.5f);
                AddArc(x + rad, y + h - rad, Mathf.PI * 0.5f, Mathf.PI);
                pts.Add(pts[0]);

                float accum = 0f;
                float cycle = dash + gap;
                for (int i = 0; i < pts.Count - 1; i++)
                {
                    Vector2 a = pts[i], b = pts[i + 1];
                    float segLen = Vector2.Distance(a, b);
                    float walked = 0f;
                    while (walked < segLen)
                    {
                        float mod = accum % cycle;
                        bool isDash = mod < dash;
                        float remainPhase = isDash ? (dash - mod) : (cycle - mod);
                        float step = Mathf.Min(segLen - walked, remainPhase);
                        if (isDash && step > 0.25f)
                        {
                            Vector2 p0 = Vector2.Lerp(a, b, walked / segLen);
                            Vector2 p1 = Vector2.Lerp(a, b, (walked + step) / segLen);
                            DrawLine(p0.x, p0.y, p1.x, p1.y, color, width);
                        }
                        walked += step;
                        accum += step;
                    }
                }
            }

            public void DrawLine(float x0, float y0, float x1, float y1, Color color, float width)
            {
                Vector2 a = new Vector2(x0, y0), b = new Vector2(x1, y1);
                float halfW = width * 0.5f;
                int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(x0, x1) - halfW - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(Mathf.Max(x0, x1) + halfW + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(y0, y1) - halfW - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(Mathf.Max(y0, y1) + halfW + 2));

                Vector2 ab = b - a;
                float abLenSq = Mathf.Max(0.0001f, Vector2.Dot(ab, ab));

                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        Vector2 p = new Vector2(px + 0.5f, py + 0.5f);
                        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / abLenSq);
                        float d = Vector2.Distance(p, a + ab * t) - halfW;
                        Blend(px, py, color, 0.5f - d);
                    }
                }
            }

            public void StrokeQuadCurve(Vector2 a, Vector2 b, Vector2 c, Color color, float width)
            {
                Vector2 prev = a;
                for (int i = 1; i <= 16; i++)
                {
                    Vector2 next = EvalQuad(a, b, c, i / 16f);
                    DrawLine(prev.x, prev.y, next.x, next.y, color, width);
                    prev = next;
                }
            }

            public void StrokeSmileArc(float cx, float cy, float r, Color color, float width)
            {
                StrokeArc(cx, cy, r, 0.15f * Mathf.PI, 0.85f * Mathf.PI, color, width);
            }

            public void StrokeRightArc(float cx, float cy, float r, Color color, float width)
            {
                StrokeArc(cx, cy, r, -0.35f * Mathf.PI, 0.35f * Mathf.PI, color, width);
            }

            public void StrokeHalfCircle(float cx, float cy, float r, Color color, float width)
            {
                StrokeArc(cx, cy, r, Mathf.PI, Mathf.PI * 2f, color, width);
            }

            public void StrokeArc(float cx, float cy, float r, float startAngle, float endAngle, Color color, float width)
            {
                int steps = 20;
                Vector2 prev = new Vector2(cx + Mathf.Cos(startAngle) * r, cy + Mathf.Sin(startAngle) * r);
                for (int i = 1; i <= steps; i++)
                {
                    float a = Mathf.Lerp(startAngle, endAngle, i / (float)steps);
                    Vector2 next = new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r);
                    DrawLine(prev.x, prev.y, next.x, next.y, color, width);
                    prev = next;
                }
            }

            public void FillPolygon(Vector2[] pts, Color color)
            {
                if (pts == null || pts.Length < 3) return;
                float minXf = float.MaxValue, maxXf = float.MinValue, minYf = float.MaxValue, maxYf = float.MinValue;
                for (int i = 0; i < pts.Length; i++)
                {
                    minXf = Mathf.Min(minXf, pts[i].x);
                    maxXf = Mathf.Max(maxXf, pts[i].x);
                    minYf = Mathf.Min(minYf, pts[i].y);
                    maxYf = Mathf.Max(maxYf, pts[i].y);
                }
                int minX = Mathf.Max(0, Mathf.FloorToInt(minXf - 2));
                int maxX = Mathf.Min(_w - 1, Mathf.CeilToInt(maxXf + 2));
                int minY = Mathf.Max(0, Mathf.FloorToInt(minYf - 2));
                int maxY = Mathf.Min(_h - 1, Mathf.CeilToInt(maxYf + 2));

                for (int py = minY; py <= maxY; py++)
                {
                    for (int px = minX; px <= maxX; px++)
                    {
                        Vector2 p = new Vector2(px + 0.5f, py + 0.5f);
                        bool inside = IsPointInPolygon(p, pts);
                        float minDist = MinDistToEdges(p, pts);
                        float sdf = inside ? -minDist : minDist;
                        Blend(px, py, color, 0.5f - sdf);
                    }
                }
            }

            public void StrokePolygon(Vector2[] pts, Color color, float width)
            {
                if (pts == null || pts.Length < 2) return;
                for (int i = 0; i < pts.Length; i++)
                {
                    Vector2 a = pts[i];
                    Vector2 b = pts[(i + 1) % pts.Length];
                    DrawLine(a.x, a.y, b.x, b.y, color, width);
                }
            }

            private static bool IsPointInPolygon(Vector2 p, Vector2[] pts)
            {
                bool inside = false;
                for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
                {
                    if (((pts[i].y > p.y) != (pts[j].y > p.y)) &&
                        (p.x < (pts[j].x - pts[i].x) * (p.y - pts[i].y) / ((pts[j].y - pts[i].y) + 1e-6f) + pts[i].x))
                    {
                        inside = !inside;
                    }
                }
                return inside;
            }

            private static float MinDistToEdges(Vector2 p, Vector2[] pts)
            {
                float minD = float.MaxValue;
                for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
                {
                    Vector2 a = pts[j], b = pts[i];
                    Vector2 ab = b - a;
                    float lenSq = Mathf.Max(0.0001f, Vector2.Dot(ab, ab));
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
                    float d = Vector2.Distance(p, a + ab * t);
                    if (d < minD) minD = d;
                }
                return minD;
            }
        }
    }
}
