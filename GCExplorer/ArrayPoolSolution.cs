using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCExplorer
{
    // ═══════════════════════════════════════════════════════════════════════
    // DEMO 6: ArrayPool Solution (GOOD!)
    // ═══════════════════════════════════════════════════════════════════════
    internal class ArrayPoolSolution
    {
        internal static void Demo()
        {
            Console.WriteLine("\n┌───────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ DEMO 6: ArrayPool Solution (GOOD!)                        │");
            Console.WriteLine("└───────────────────────────────────────────────────────────┘");

            Console.WriteLine("Simulating API processing 500 image uploads WITH ArrayPool...\n");

            var sw = Stopwatch.StartNew();
            var beforeGen0 = GC.CollectionCount(0);
            var beforeGen1 = GC.CollectionCount(1);
            var beforeGen2 = GC.CollectionCount(2);

            // GOOD: Reuse buffers from ArrayPool
            for (int i = 0; i < 500; i++)
            {
                ProcessImageGood(); // Reuses same buffer!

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
            Console.WriteLine($"  Time: {sw.ElapsedMilliseconds} ms (FASTER!)");
            Console.WriteLine($"  Throughput: {500 / sw.Elapsed.TotalSeconds:F2} req/sec");
            Console.WriteLine($"\n→ Garbage Collections:");
            Console.WriteLine($"  Gen 0: {afterGen0 - beforeGen0}");
            Console.WriteLine($"  Gen 1: {afterGen1 - beforeGen1}");
            Console.WriteLine($"  Gen 2: {afterGen2 - beforeGen2} ← Should be 0 or very low!");

            Console.WriteLine($"\n✓ Key Takeaway:");
            Console.WriteLine($"  • ArrayPool REUSES buffers (same memory address)");
            Console.WriteLine($"  • No new allocations → No garbage!");
            Console.WriteLine($"  • No Gen 2 pressure → No pauses!");
            Console.WriteLine($"  • 'Rent' and 'Return' - like a library");
            Console.WriteLine($"  • Buffers live forever (until app shutdown)");
            Console.WriteLine($"  • Pool auto-trims excess buffers after ~30 seconds");

            Common.PressKeyToContinue();
        }

        static void ProcessImageGood()
        {
            // RENT buffer from pool (reused, not newly allocated!)
            var imageBuffer = ArrayPool<byte>.Shared.Rent(5 * 1024 * 1024);

            try
            {
                // "Process" it
                for (int i = 0; i < 100; i++)
                {
                    imageBuffer[i] = (byte)(i % 256);
                }
            }
            finally
            {
                // RETURN to pool (next request will reuse it!)
                ArrayPool<byte>.Shared.Return(imageBuffer);
            }

            // NO garbage created!
            // Buffer goes back to pool, ready for next request
        }

    }
}
