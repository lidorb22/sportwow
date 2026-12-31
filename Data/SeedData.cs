using WebApplication1.Models;

namespace WebApplication1.Data
{
    public static class SeedData
    {
        private static Product P(int id, string name, int categoryId, decimal price, int stock,
                                 string photo, string description, string specs)
        {
            return new Product
            {
                Id = id,
                Name = name,
                CategoryId = categoryId,
                Price = price,
                Stock = stock,
                ImageUrl = $"https://images.unsplash.com/photo-{photo}?w=900",
                Description = description,
                Specifications = specs.Replace("; ", "\n")
            };
        }

        public static Product[] GetProducts()
        {
            const string ball = "1579952363873-27f3bade9f55", boots = "1511886929837-354d827aae26",
                field = "1431324155629-1a6deb1dec8d", hoop = "1546519638-68e109498ffc",
                court = "1519861531473-9200262188bf", tennis = "1595435934249-5df7ed86e1c0",
                tennis2 = "1622279457486-62dcc4a431d6", gym = "1517836357463-d25dfeac3438",
                weights = "1581009146145-b5ef050c2e1e", yoga = "1601925260368-ae2f83cf8b7f",
                run = "1552674605-db6ffd4facb5";

            return new[]
            {
                P(1, "AeroStrike Match Ball", 1, 34.99m, 18, ball, "Match ball with a soft touch and stable flight.", "Size: 5; Material: PU leather; Weight: 430 g"),
                P(2, "Velocity Pro Boots", 1, 89.99m, 7, boots, "Light boots for quick runs on natural grass.", "Surface: Firm ground; Upper: Knit mesh; Fit: Regular"),
                P(3, "Club Training Cones", 1, 19.99m, 32, field, "Flexible cones for agility and passing drills.", "Count: 20; Height: 5 cm; Material: Flexible PE"),
                P(4, "Goalkeeper Grip Gloves", 1, 42.50m, 0, ball, "Latex palms for a secure catch in any weather.", "Cut: Negative; Palm: 4 mm latex; Closure: Elastic strap"),
                P(5, "Precision Pop-up Goal", 1, 59.00m, 9, field, "Folding goal that sets up in seconds.", "Width: 120 cm; Frame: Fiberglass; Bag: Included"),
                P(6, "Core Shin Guards", 1, 17.99m, 24, boots, "Anatomical guards with foam backing.", "Shell: PP; Lining: EVA foam; Size: M / L"),
                P(7, "Academy Team Jersey", 1, 29.99m, 15, field, "Breathable jersey that dries quickly.", "Fabric: Recycled polyester; Fit: Athletic; Size: XS-XL"),
                P(8, "NovaGrip Indoor Ball", 2, 28.99m, 21, hoop, "Deep channels give better control indoors.", "Size: 7; Cover: Composite; Surface: Indoor"),
                P(9, "Skyline Outdoor Ball", 2, 24.00m, 13, court, "Durable rubber ball for street courts.", "Size: 7; Cover: Rubber; Surface: Outdoor"),
                P(10, "Court Vision Shoes", 2, 104.99m, 6, hoop, "Cushioned mid-cut shoes for hard landings.", "Cushioning: Air cell; Cut: Mid; Grip: Herringbone"),
                P(11, "Portable Hoop System", 2, 189.00m, 0, court, "Height-adjustable hoop on a wheeled base.", "Height: 2.3-3.05 m; Backboard: Polycarbonate; Rim: 45 cm"),
                P(12, "Pro Shooting Sleeve", 2, 16.50m, 28, hoop, "Compression sleeve that keeps the arm warm.", "Fabric: Compression knit; UV: UPF 40; Size: S-XL"),
                P(13, "Coach Strategy Board", 2, 31.99m, 11, court, "Dry-erase board for planning plays.", "Size: 40 x 25 cm; Magnets: Included; Sides: Double"),
                P(14, "Baseline Backpack", 2, 49.99m, 17, hoop, "Backpack with separate ball and laptop pockets.", "Volume: 28 L; Laptop: 15 inch; Material: 600D poly"),
                P(15, "Arc 100 Tennis Racket", 3, 119.00m, 8, tennis, "Balanced racket for control and comfort.", "Head: 100 sq in; Weight: 285 g; Balance: 320 mm"),
                P(16, "Championship Tennis Balls", 3, 8.99m, 45, tennis2, "Approved balls for matches on any court.", "Count: 4 balls; Court: All court; Approval: ITF"),
                P(17, "CourtLite Tennis Shoes", 3, 79.99m, 10, tennis, "Wide-fit shoes with a non-marking sole.", "Surface: All court; Upper: Mesh; Fit: Wide"),
                P(18, "Control Overgrip 3-Pack", 3, 10.50m, 39, tennis2, "Tacky overgrips that absorb sweat.", "Count: 3; Thickness: 0.6 mm; Color: White"),
                P(19, "Tour 6 Racket Bag", 3, 64.99m, 0, tennis, "Padded bag with a thermal compartment.", "Capacity: 6 rackets; Compartments: 3; Strap: Padded"),
                P(20, "Training Rebound Net", 3, 94.00m, 5, tennis2, "Adjustable net for solo practice.", "Width: 2 m; Angle: Adjustable; Frame: Steel"),
                P(21, "Performance Wristbands", 3, 12.00m, 26, tennis, "Soft wristbands that keep hands dry.", "Count: 2; Fabric: Cotton blend; Width: 8 cm"),
                P(22, "Adjustable Dumbbell 20kg", 4, 139.99m, 12, weights, "One dumbbell that replaces a full set.", "Range: 2-20 kg; Steps: 8; Handle: Knurled steel"),
                P(23, "Studio Yoga Mat", 4, 39.99m, 22, yoga, "Non-slip natural rubber mat.", "Thickness: 6 mm; Length: 183 cm; Material: Natural rubber"),
                P(24, "PowerLoop Bands Set", 4, 24.99m, 34, gym, "Five resistance levels for strength training.", "Levels: 5; Range: 5-45 kg; Material: Latex"),
                P(25, "Core Kettlebell 12kg", 4, 54.50m, 9, weights, "Cast iron kettlebell with a flat base.", "Weight: 12 kg; Material: Cast iron; Finish: Powder coat"),
                P(26, "Smart Speed Rope", 4, 21.99m, 0, run, "Jump rope with a digital counter.", "Length: Adjustable; Counter: Digital; Bearings: Steel"),
                P(27, "Foam Roller Pro", 4, 28.00m, 19, yoga, "Textured roller for muscle recovery.", "Length: 45 cm; Density: Medium-firm; Core: Hollow"),
                P(28, "Balance Trainer Dome", 4, 84.99m, 7, gym, "Half dome for core and balance work.", "Diameter: 58 cm; Limit: 150 kg; Pump: Included")
            };
        }
    }
}