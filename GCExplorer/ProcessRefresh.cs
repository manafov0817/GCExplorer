using System.Diagnostics;

namespace GCExplorer
{
    // ═══════════════════════════════════════════════════════════════════════
    // DEMO 7: Process.Refresh() - Seeing Memory Changes
    // ═══════════════════════════════════════════════════════════════════════
    internal class ProcessRefresh
    {
        internal static void Demo()
        {
            Console.WriteLine("\n┌───────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ DEMO 7: Process.Refresh() - Why It's Needed               │");
            Console.WriteLine("└───────────────────────────────────────────────────────────┘");

            var process = Process.GetCurrentProcess();
            var list = new List<byte[]>();

            Console.WriteLine("Creating 10MB of data in 10 iterations...\n");

            for (int i = 0; i < 10; i++)
            {
                // Allocate 1MB
                list.Add(new byte[1024 * 1024]);

                if (i % 2 == 0)
                {
                    // WITHOUT Refresh
                    Console.WriteLine($"Iteration {i} (NO Refresh):");
                    Console.WriteLine($"  Working Set: {process.WorkingSet64 / 1024 / 1024} MB (STALE!)");

                    // WITH Refresh
                    process.Refresh();
                    Console.WriteLine($"Iteration {i} (WITH Refresh):");
                    Console.WriteLine($"  Working Set: {process.WorkingSet64 / 1024 / 1024} MB (CURRENT!)\n");
                }
            }

            Console.WriteLine("✓ Key Takeaway:");
            Console.WriteLine("  • Process.GetCurrentProcess() = snapshot at that moment");
            Console.WriteLine("  • Properties (WorkingSet64) don't auto-update");
            Console.WriteLine("  • process.Refresh() = updates from OS (like F5 refresh)");
            Console.WriteLine("  • Without Refresh: You see OLD/stale data");
            Console.WriteLine("  • With Refresh: You see CURRENT data");

            Common.PressKeyToContinue();
        }
    }
}
