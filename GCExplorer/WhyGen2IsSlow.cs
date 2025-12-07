using System.Diagnostics;

namespace GCExplorer
{
    // ═══════════════════════════════════════════════════════════════════════
    // DEMO 4: Why Gen 2 Collections Are Slow
    // ═══════════════════════════════════════════════════════════════════════
    internal class WhyGen2IsSlow
    {
        internal static void Demo()
        {
            Console.WriteLine("\n┌───────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ DEMO 4: Why Gen 2 Collections Are SLOW                    │");
            Console.WriteLine("└───────────────────────────────────────────────────────────┘");

            var sw = Stopwatch.StartNew();

            // Create some Gen 2 objects
            var gen2Objects = new List<byte[]>();
            for (int i = 0; i < 100; i++)
            {
                gen2Objects.Add(new byte[100_000]); // 100KB each → Gen 2
            }

            Console.WriteLine("Created 100 large objects (all in Gen 2)\n");

            // Measure Gen 0 collection time
            sw.Restart();
            GC.Collect(0, GCCollectionMode.Forced, blocking: true);
            sw.Stop();
            var gen0Time = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"→ Gen 0 collection time: {gen0Time:F3} ms (Fast!)");

            // Measure Gen 1 collection time
            sw.Restart();
            GC.Collect(1, GCCollectionMode.Forced, blocking: true);
            sw.Stop();
            var gen1Time = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"→ Gen 1 collection time: {gen1Time:F3} ms (Medium)");

            // Measure Gen 2 collection time
            sw.Restart();
            GC.Collect(2, GCCollectionMode.Forced, blocking: true);
            GC.WaitForPendingFinalizers();
            sw.Stop();
            var gen2Time = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"→ Gen 2 collection time: {gen2Time:F3} ms (SLOW!)\n");

            Console.WriteLine("✓ Key Takeaway:");
            Console.WriteLine($"  • Gen 0 is fast: {gen0Time:F3} ms");
            Console.WriteLine($"  • Gen 2 is slow: {gen2Time:F3} ms ({gen2Time / Math.Max(gen0Time, 0.001):F1}x slower!)");
            Console.WriteLine("  • Gen 2 pauses your ENTIRE app!");
            Console.WriteLine("  • In production: 50-500ms pauses = BAD user experience");

            Common.PressKeyToContinue();
        }

    }
}
