namespace GCExplorer
{
    // ═══════════════════════════════════════════════════════════════════════
    // DEMO 1: What is Allocation and Collection?
    // ═══════════════════════════════════════════════════════════════════════
    internal class BasicAllocationAndCollection
    {
        internal static void Demo()
        {
            Console.WriteLine("\n┌───────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ DEMO 1: Allocation & Collection Basics                    │");
            Console.WriteLine("└───────────────────────────────────────────────────────────┘");

            var beforeMemory = GC.GetTotalMemory(false);
            Console.WriteLine($"Memory before allocation: {beforeMemory / 1024} KB\n");

            // ALLOCATION: Create objects (reserve memory)
            Console.WriteLine("→ ALLOCATING: Creating 1000 objects...");
            var list = new List<byte[]>();
            for (int i = 0; i < 1000; i++)
            {
                list.Add(new byte[10000]); // 10KB each = 10MB total
            }

            var afterAllocation = GC.GetTotalMemory(false);
            Console.WriteLine($"Memory after allocation: {afterAllocation / 1024} KB");
            Console.WriteLine($"Allocated: {(afterAllocation - beforeMemory) / 1024} KB\n");

            // COLLECTION: Free unused memory
            Console.WriteLine("→ Making objects garbage (removing references)...");
            list = null; // Now those 1000 objects are garbage

            var beforeCollection = GC.GetTotalMemory(false);
            Console.WriteLine($"Memory before collection: {beforeCollection / 1024} KB");
            Console.WriteLine("  (Garbage still there, not collected yet)\n");

            Console.WriteLine("→ COLLECTING: Forcing garbage collection...");
            GC.Collect();
            GC.WaitForPendingFinalizers();

            var afterCollection = GC.GetTotalMemory(false);
            Console.WriteLine($"Memory after collection: {afterCollection / 1024} KB");
            Console.WriteLine($"Freed: {(beforeCollection - afterCollection) / 1024} KB\n");

            Console.WriteLine("✓ Key Takeaway:");
            Console.WriteLine("  • Allocation = Create objects (reserve memory)");
            Console.WriteLine("  • Collection = Free unused objects (reclaim memory)");

            Common.PressKeyToContinue();
        }
    }
}
