# C# 8 Live Demo Script (10–15 mins)

**Setup**: Open terminal in `CSharp8Demo/`, run `dotnet run`. Share terminal + editor.

1) Nullable Reference Types (2 min)
- Show `#nullable enable` in `1_NullableDemo.cs`.
- Hover the commented line where null warning would appear.
- Explain nullability annotations (`?`) and `??=`.

2) Async Streams (2 min)
- Run option 2.
- Point out `await foreach` and how items stream in with delays.

3) Default Interface Members (1 min)
- Show interface with default `LogError` implementation.
- Emphasize non-breaking API evolution.

4) Switch Expressions (1 min)
- Open `4_SwitchExpressionsDemo.cs`.
- Show concise expression form vs old `switch`.

5) Pattern Matching (2 min)
- Show property patterns `{ Age: >=18, Address: { City: "Pune" } }`.
- Show tuple pattern `("Pune", "IN")`.

6) Indices & Ranges (1 min)
- Show `^1`, `1..4`, `2..^1` on arrays and strings.

7) Using Declarations (1 min)
- Run option 7; open `out.txt` to prove disposal at end of scope.

8) Null-Coalescing Assignment (30 sec)
- Show lazy init for list and string.

9) Readonly members in structs (1 min)
- Emphasize copying avoidance and intent.

10) Static Local Functions (30 sec)
- Show `static` local `Compute` and why no captures.

11) Stackalloc (30 sec)
- Talk perf and avoiding heap allocs.

12) Unmanaged constructed types (30 sec)
- Show generic constraint and why `string` fails.

**Wrap**: Mention how these features improve safety, readability, and performance.
