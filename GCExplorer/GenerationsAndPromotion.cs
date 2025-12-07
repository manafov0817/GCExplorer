namespace GCExplorer
{
    // ═══════════════════════════════════════════════════════════════════════
    // DEMO 2: Generations and Promotion (Surviving)
    // ═══════════════════════════════════════════════════════════════════════
    public class GenerationsAndPromotion
    {
        public static void Demo()
        {
            Console.WriteLine("\n┌───────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ DEMO 2: Generations & Promotion (How Objects Survive)     │");
            Console.WriteLine("└───────────────────────────────────────────────────────────┘");

            Console.WriteLine($"Max Generation in .NET: {GC.MaxGeneration}");
            Console.WriteLine("Generations: Gen 0 → Gen 1 → Gen 2\n");

            // Create object
            var survivor = new byte[1000];
            Console.WriteLine($"→ Created object, generation: {GC.GetGeneration(survivor)} (Gen 0)");

            // Force Gen 0 collection
            Console.WriteLine("→ Forcing Gen 0 collection...");
            GC.Collect(0);
            Console.WriteLine($"  After Gen 0 GC, generation: {GC.GetGeneration(survivor)} (Gen 1)");
            Console.WriteLine("  Object SURVIVED → promoted to Gen 1!\n");

            // Force Gen 1 collection
            Console.WriteLine("→ Forcing Gen 1 collection...");
            GC.Collect(1);
            Console.WriteLine($"  After Gen 1 GC, generation: {GC.GetGeneration(survivor)} (Gen 2)");
            Console.WriteLine("  Object SURVIVED again → promoted to Gen 2!\n");

            Console.WriteLine("✓ Key Takeaway:");
            Console.WriteLine("  • Objects start in Gen 0");
            Console.WriteLine("  • If they survive GC(still referenced), they get PROMOTED");
            Console.WriteLine("  • Gen 0 → Gen 1 → Gen 2 (automatic promotion)");
            Console.WriteLine("  • YOU don't manually move them - GC does it!");

            Common.PressKeyToContinue();
        }
    }
}
