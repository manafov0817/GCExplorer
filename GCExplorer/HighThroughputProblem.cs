using System.Diagnostics;

namespace GCExplorer
{
    // ═══════════════════════════════════════════════════════════════════════
    // DEMO 5: High-Throughput Problem (Garbage Piling Up)
    // ═══════════════════════════════════════════════════════════════════════
    internal class HighThroughputProblem
    {
        internal static void Demo()
        {
            Console.WriteLine("\n┌───────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ DEMO 5: High-Throughput Problem (BAD!)                    │");
            Console.WriteLine("└───────────────────────────────────────────────────────────┘");

            Console.WriteLine("Simulating API processing 500 image uploads...\n");

            var sw = Stopwatch.StartNew();
            var beforeGen0 = GC.CollectionCount(0);
            var beforeGen1 = GC.CollectionCount(1);
            var beforeGen2 = GC.CollectionCount(2);

            // BAD: Allocate large objects repeatedly
            for (int i = 0; i < 500; i++)
            {
                ProcessImageBad(); // Allocates 5MB, becomes garbage

                if (i > 0 && i % 100 == 0)
                {
                    Console.WriteLine($"Processed {i} requests | Gen 2 collections: {GC.CollectionCount(2) - beforeGen2}");
                }
            }

            sw.Stop();

            var afterGen0 = GC.CollectionCount(0);
            var afterGen1 = GC.CollectionCount(1);
            var afterGen2 = GC.CollectionCount(2);

            Console.WriteLine($"\n→ Results:");
            Console.WriteLine($"  Time: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"  Throughput: {500 / sw.Elapsed.TotalSeconds:F2} req/sec");
            Console.WriteLine($"\n→ Garbage Collections:");
            Console.WriteLine($"  Gen 0: {afterGen0 - beforeGen0}");
            Console.WriteLine($"  Gen 1: {afterGen1 - beforeGen1}");
            Console.WriteLine($"  Gen 2: {afterGen2 - beforeGen2} ← PROBLEM! Expensive pauses!");

            Console.WriteLine($"\n✓ Key Takeaway:");
            Console.WriteLine($"  • Large allocations (5MB) → Gen 2 (LOH)");
            Console.WriteLine($"  • Objects become garbage after each request");
            Console.WriteLine($"  • Garbage PILES UP in Gen 2");
            Console.WriteLine($"  • Gen 2 GC runs frequently → slow pauses");
            Console.WriteLine($"  • NOT 'surviving' - just PILING UP as garbage!");

            Common.PressKeyToContinue();
        }

        static void ProcessImageBad()
        {
            // Simulate processing: allocate large buffer
            var imageBuffer = new byte[5 * 1024 * 1024]; // 5MB → Gen 2!

            // "Process" it
            for (int i = 0; i < 100; i++)
            {
                imageBuffer[i] = (byte)(i % 256);
            }

            // imageBuffer goes out of scope → becomes GARBAGE in Gen 2
            // GC will collect it later (expensive!)
        }
    }
}
