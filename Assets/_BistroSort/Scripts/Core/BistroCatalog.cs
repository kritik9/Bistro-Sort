using System.Collections.Generic;
using UnityEngine;

namespace BistroSort.Core
{
    public static class BistroCatalog
    {
        public const int TotalLevels = 30;
        public const int TrayCapacity = 4;

        public static float GetCustomerPatienceSeconds(int levelNum)
        {
            var spec = LevelSpecs[(levelNum - 1) % LevelSpecs.Length];
            if (levelNum <= 5) return 55f;
            if (levelNum <= 12) return spec.Dishes.Length >= 5 ? 65f : 60f;
            if (levelNum <= 20) return spec.Locks.Length >= 3 ? 75f : 70f;
            return spec.Dishes.Length >= 7 ? 75f : 65f;
        }

        private static Color Hex(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return Color.white;
            string s = hex[0] == '#' ? hex.Substring(1) : hex;
            if (s.Length == 6 &&
                byte.TryParse(s.Substring(0, 2), System.Globalization.NumberStyles.HexNumber, null, out byte r) &&
                byte.TryParse(s.Substring(2, 2), System.Globalization.NumberStyles.HexNumber, null, out byte g) &&
                byte.TryParse(s.Substring(4, 2), System.Globalization.NumberStyles.HexNumber, null, out byte b))
            {
                return new Color(r / 255f, g / 255f, b / 255f, 1f);
            }
            return Color.white;
        }

        public static readonly Dictionary<DishType, DishTheme> Dishes = new Dictionary<DishType, DishTheme>
        {
            {
                DishType.Pizza, new DishTheme
                {
                    Type = DishType.Pizza,
                    Id = "pizza",
                    DisplayName = "Pizza",
                    ShortCode = 'p',
                    TrayFill = Hex("#FFE3E3"),
                    TrayBorder = Hex("#E03131"),
                    TrayHeader = Hex("#E03131"),
                    Accent = Hex("#FF6B6B")
                }
            },
            {
                DishType.Burger, new DishTheme
                {
                    Type = DishType.Burger,
                    Id = "burger",
                    DisplayName = "Burger",
                    ShortCode = 'b',
                    TrayFill = Hex("#FFF0DB"),
                    TrayBorder = Hex("#D97706"),
                    TrayHeader = Hex("#D97706"),
                    Accent = Hex("#F59E0B")
                }
            },
            {
                DishType.Taco, new DishTheme
                {
                    Type = DishType.Taco,
                    Id = "taco",
                    DisplayName = "Taco",
                    ShortCode = 't',
                    TrayFill = Hex("#E2F8EA"),
                    TrayBorder = Hex("#16A34A"),
                    TrayHeader = Hex("#16A34A"),
                    Accent = Hex("#4ADE80")
                }
            },
            {
                DishType.Sushi, new DishTheme
                {
                    Type = DishType.Sushi,
                    Id = "sushi",
                    DisplayName = "Sushi",
                    ShortCode = 's',
                    TrayFill = Hex("#FFE4E6"),
                    TrayBorder = Hex("#F43F5E"),
                    TrayHeader = Hex("#F43F5E"),
                    Accent = Hex("#FB7185")
                }
            },
            {
                DishType.Donut, new DishTheme
                {
                    Type = DishType.Donut,
                    Id = "donut",
                    DisplayName = "Donut",
                    ShortCode = 'd',
                    TrayFill = Hex("#FCE7F3"),
                    TrayBorder = Hex("#DB2777"),
                    TrayHeader = Hex("#DB2777"),
                    Accent = Hex("#F472B6")
                }
            },
            {
                DishType.Cupcake, new DishTheme
                {
                    Type = DishType.Cupcake,
                    Id = "cupcake",
                    DisplayName = "Cupcake",
                    ShortCode = 'c',
                    TrayFill = Hex("#F3E8FF"),
                    TrayBorder = Hex("#7E22CE"),
                    TrayHeader = Hex("#7E22CE"),
                    Accent = Hex("#C084FC")
                }
            },
            {
                DishType.Fries, new DishTheme
                {
                    Type = DishType.Fries,
                    Id = "fries",
                    DisplayName = "Fries",
                    ShortCode = 'f',
                    TrayFill = Hex("#FEF9C3"),
                    TrayBorder = Hex("#CA8A04"),
                    TrayHeader = Hex("#CA8A04"),
                    Accent = Hex("#FACC15")
                }
            },
            {
                DishType.Ramen, new DishTheme
                {
                    Type = DishType.Ramen,
                    Id = "ramen",
                    DisplayName = "Ramen",
                    ShortCode = 'r',
                    TrayFill = Hex("#DFF4FF"),
                    TrayBorder = Hex("#0284C7"),
                    TrayHeader = Hex("#0284C7"),
                    Accent = Hex("#38BDF8")
                }
            }
        };

        public static readonly DishTheme PrepTrayTheme = new DishTheme
        {
            Id = "prep",
            DisplayName = "PREP",
            ShortCode = 'P',
            TrayFill = Hex("#EDF1F6"),
            TrayBorder = Hex("#64748B"),
            TrayHeader = Hex("#475569"),
            Accent = Hex("#94A3B8")
        };

        public static readonly CustomerPreset[] Customers = new CustomerPreset[]
        {
            new CustomerPreset { Skin = Hex("#FAD2B8"), Hair = Hex("#3B2314"), Style = CustomerHairStyle.Bob, Outfit = Hex("#EF4444") },
            new CustomerPreset { Skin = Hex("#E5A982"), Hair = Hex("#1E1B18"), Style = CustomerHairStyle.Spiky, Outfit = Hex("#3B82F6") },
            new CustomerPreset { Skin = Hex("#8D5524"), Hair = Hex("#181412"), Style = CustomerHairStyle.Bun, Outfit = Hex("#10B981") },
            new CustomerPreset { Skin = Hex("#FFDFC4"), Hair = Hex("#D97706"), Style = CustomerHairStyle.Curly, Outfit = Hex("#8B5CF6") },
            new CustomerPreset { Skin = Hex("#C68642"), Hair = Hex("#2D1B10"), Style = CustomerHairStyle.Cap, Outfit = Hex("#F59E0B") },
            new CustomerPreset { Skin = Hex("#F5CBA7"), Hair = Hex("#991B1B"), Style = CustomerHairStyle.Ponytail, Outfit = Hex("#EC4899") },
            new CustomerPreset { Skin = Hex("#A66E44"), Hair = Hex("#1F2937"), Style = CustomerHairStyle.Chef, Outfit = Hex("#0D9488") },
            new CustomerPreset { Skin = Hex("#F3C6A5"), Hair = Hex("#4B5563"), Style = CustomerHairStyle.Bob, Outfit = Hex("#EA580C") }
        };

        public static readonly LevelSpec[] LevelSpecs = new LevelSpec[]
        {
            // Levels 1–5: Crisp Onboarding & Foundational Multi-Tray Sorting
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco }, PrepTrays = 2, Cloches = 0, Locks = new int[0], CounterSeats = 3 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi }, PrepTrays = 1, Cloches = 0, Locks = new int[0], CounterSeats = 3 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Donut }, PrepTrays = 2, Cloches = 0, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Cupcake }, PrepTrays = 2, Cloches = 0, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Fries }, PrepTrays = 1, Cloches = 0, Locks = new int[0], CounterSeats = 4 },

            // Levels 6–12: Silver Dome Cloches ('?')
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi }, PrepTrays = 2, Cloches = 2, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Donut, DishType.Cupcake }, PrepTrays = 2, Cloches = 3, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Fries }, PrepTrays = 2, Cloches = 4, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Donut, DishType.Ramen }, PrepTrays = 2, Cloches = 3, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Cupcake, DishType.Fries }, PrepTrays = 2, Cloches = 4, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Taco, DishType.Donut }, PrepTrays = 2, Cloches = 5, Locks = new int[0], CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Cupcake, DishType.Fries, DishType.Ramen }, PrepTrays = 2, Cloches = 6, Locks = new int[0], CounterSeats = 4 },

            // Levels 13–20: VIP Reserved Tray Locks
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi }, PrepTrays = 2, Cloches = 0, Locks = new[] { 1 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Donut, DishType.Cupcake, DishType.Fries }, PrepTrays = 2, Cloches = 0, Locks = new[] { 1, 2 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi, DishType.Ramen }, PrepTrays = 2, Cloches = 2, Locks = new[] { 1, 2 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Donut, DishType.Cupcake, DishType.Fries }, PrepTrays = 2, Cloches = 2, Locks = new[] { 1, 2 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Taco, DishType.Fries, DishType.Ramen }, PrepTrays = 2, Cloches = 3, Locks = new[] { 1, 2, 2 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Donut, DishType.Cupcake, DishType.Ramen }, PrepTrays = 2, Cloches = 3, Locks = new[] { 1, 2, 3 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Donut, DishType.Cupcake, DishType.Fries }, PrepTrays = 2, Cloches = 4, Locks = new[] { 2, 2, 3 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi, DishType.Cupcake, DishType.Fries }, PrepTrays = 2, Cloches = 4, Locks = new[] { 1, 2, 3 }, CounterSeats = 4 },

            // Levels 21–30: Multi-Wave Dinner Rush
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi, DishType.Donut }, PrepTrays = 2, Cloches = 3, Locks = new[] { 1, 2 }, CounterSeats = 3 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi, DishType.Cupcake, DishType.Fries }, PrepTrays = 2, Cloches = 4, Locks = new[] { 1, 2, 3 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Donut, DishType.Cupcake, DishType.Ramen }, PrepTrays = 2, Cloches = 5, Locks = new[] { 2, 2, 3 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Taco, DishType.Fries, DishType.Ramen }, PrepTrays = 2, Cloches = 5, Locks = new[] { 1, 3, 3 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi, DishType.Donut, DishType.Cupcake, DishType.Fries }, PrepTrays = 2, Cloches = 4, Locks = new[] { 1, 2, 3 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi, DishType.Donut, DishType.Fries, DishType.Ramen }, PrepTrays = 2, Cloches = 5, Locks = new[] { 2, 3, 4 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Cupcake, DishType.Fries, DishType.Donut, DishType.Ramen }, PrepTrays = 2, Cloches = 6, Locks = new[] { 1, 2, 3, 4 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Taco, DishType.Cupcake, DishType.Donut, DishType.Ramen }, PrepTrays = 2, Cloches = 6, Locks = new[] { 2, 3, 3, 4 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Sushi, DishType.Taco, DishType.Cupcake, DishType.Fries, DishType.Donut }, PrepTrays = 2, Cloches = 7, Locks = new[] { 2, 3, 4, 4 }, CounterSeats = 4 },
            new LevelSpec { Dishes = new[] { DishType.Pizza, DishType.Burger, DishType.Taco, DishType.Sushi, DishType.Donut, DishType.Cupcake, DishType.Fries, DishType.Ramen }, PrepTrays = 2, Cloches = 7, Locks = new[] { 2, 3, 4, 5 }, CounterSeats = 4 }
        };
    }
}
