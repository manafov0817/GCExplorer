# .NET Garbage Collection & Memory Management Demo

A complete hands-on demo that teaches you how .NET's Garbage Collector works.

## What You'll Learn

1. **Allocation & Collection** - What happens when you create and destroy objects
2. **The 3 Generations** - Gen 0, Gen 1, Gen 2 and how they work
3. **Object Promotion** - How objects move between generations when they survive
4. **Large Object Heap** - Why objects >= 85KB behave differently
5. **Gen 2 Performance** - Why Gen 2 collections are slow and scary
6. **Real-World Problem** - High-throughput APIs with garbage piling up
7. **The Solution** - Using ArrayPool to reuse buffers instead of allocating
8. **Memory Monitoring** - Why Process.Refresh() is needed to see memory changes

## How to Run

**Option 1: Command Line**
```bash
csc GCMasterDemo.cs
GCMasterDemo.exe
```

**Option 2: Visual Studio / Rider**
- Create new Console App
- Copy the code
- Run it

## What to Expect

The demo runs 7 interactive demonstrations. Each one:
- Shows you what's happening
- Displays real numbers (memory usage, collection counts, timing)
- Explains the key takeaway
- Pauses so you can read and understand

## Key Concepts

### Allocation
Creating objects reserves memory:
```csharp
var data = new byte[1000];  // Allocates 1000 bytes
```

### Collection
GC frees memory from dead objects:
```csharp
data = null;   // Object becomes garbage
GC.Collect();  // GC frees the memory
```

### The 3 Generations
- **Gen 0**: New objects (fast, frequent collections)
- **Gen 1**: Objects that survived Gen 0 (medium speed)
- **Gen 2**: Long-lived objects (slow, rare collections)

### Promotion (Surviving)
Objects that are still referenced get promoted:
```
Gen 0 → (survive) → Gen 1 → (survive) → Gen 2
```

### Large Object Heap
Objects >= 85KB skip Gen 0 and Gen 1, go directly to Gen 2:
```csharp
var large = new byte[100_000];  // Goes straight to Gen 2!
```

### Why Gen 2 is Slow
- Gen 0 collection: ~1ms (small area to scan)
- Gen 2 collection: ~100ms (huge area to scan, pauses your app)

### The Problem
High-throughput applications that allocate large objects:
```csharp
// BAD: Creates garbage in Gen 2 every request
for (int i = 0; i < 1000; i++)
{
    var buffer = new byte[5MB];  // → Gen 2
    // Use buffer...
}  // Garbage piles up → Gen 2 GC → slow!
```

### The Solution
Use ArrayPool to reuse buffers:
```csharp
// GOOD: Reuses the same buffer
for (int i = 0; i < 1000; i++)
{
    var buffer = ArrayPool<byte>.Shared.Rent(5MB);
    try
    {
        // Use buffer...
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(buffer);  // Reuse it!
    }
}
// No garbage, no Gen 2 pressure!
```

## Real-World Impact

**Without ArrayPool:**
- 14 Gen 2 collections for 1000 requests
- Each pause: ~100ms
- Total pause time: 1.4+ seconds
- Slow API response times

**With ArrayPool:**
- 0 Gen 2 collections
- No pauses
- 5-10x faster throughput
- Happy users, lower cloud bills

## When Does This Matter?

You need to understand GC when building:
- High-performance APIs (100+ req/sec)
- Real-time games (60 FPS)
- Financial systems (low latency)
- Image/video processing
- Any app with memory issues

For simple CRUD apps, .NET's GC "just works" and you don't need to think about it.

## Credits

This demo covers the fundamentals of .NET garbage collection in a practical, hands-on way. Run it, read the output, and you'll understand how GC really works!
