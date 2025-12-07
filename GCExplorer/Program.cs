using GCExplorer;

Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
Console.WriteLine("║   GARBAGE COLLECTION & MEMORY MANAGEMENT MASTER DEMO      ║");
Console.WriteLine("╚═══════════════════════════════════════════════════════════╝\n");

// Run all demos
BasicAllocationAndCollection.Demo();
GenerationsAndPromotion.Demo();
LargeObjectHeap.Demo();
WhyGen2IsSlow.Demo();
HighThroughputProblem.Demo();
ArrayPoolSolution.Demo();
ProcessRefresh.Demo();

Console.WriteLine("\n╔═══════════════════════════════════════════════════════════╗");
Console.WriteLine("║                    ALL DEMOS COMPLETE!                    ║");
Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

