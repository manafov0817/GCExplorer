namespace GCExplorer
{
    // ═══════════════════════════════════════════════════════════════════════
    // DEMO 3: Large Object Heap (Direct to Gen 2)
    // ═══════════════════════════════════════════════════════════════════════
    internal class LargeObjectHeap
    {
        internal static void Demo()
        {
            Console.WriteLine("\n┌───────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ DEMO 3: Large Object Heap (Objects >= 85KB)               │");
            Console.WriteLine("└───────────────────────────────────────────────────────────┘");

            // Small object
            var smallObject = new byte[1000]; // 1KB
            Console.WriteLine($"→ Small object (1 KB): Generation {GC.GetGeneration(smallObject)} (Gen 0)");
            Console.WriteLine("  Starts in Gen 0 (normal)\n");

            // Large object
            var largeObject = new byte[100_000]; // 100KB
            Console.WriteLine($"→ Large object (100 KB): Generation {GC.GetGeneration(largeObject)} (Gen 2)");
            Console.WriteLine("  Goes DIRECTLY to Gen 2 (Large Object Heap)!");
            Console.WriteLine("  Skipped Gen 0 and Gen 1 entirely!\n");

            Console.WriteLine("✓ Key Takeaway:");
            Console.WriteLine("  • Objects < 85KB: Start in Gen 0, can be promoted");
            Console.WriteLine("  • Objects >= 85KB: Go DIRECTLY to Gen 2 (LOH)");
            Console.WriteLine("  • LOH is part of Gen 2");

            Common.PressKeyToContinue();
        }
    }
}
