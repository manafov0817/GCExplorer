
════════════════════════════════════════════════════
 COMPLETE GARBAGE COLLECTION & MEMORY MANAGEMENT DEMO
════════════════════════════════════════════════════
 
 
 This demo recaps:
 1. What is allocation and collection
 2. Gen 0, Gen 1, Gen 2 generations
 3. How objects move between generations (surviving)
 4. Large Object Heap (LOH) - objects >= 85KB go directly to Gen 2
 5. Why Gen 2 is slow and feared
 6. High-throughput problem (garbage piling up)
 7. ArrayPool solution (reuse instead of allocate)
 8. Process.Refresh() to see memory changes
 
Run this and watch the output to understand everything!
