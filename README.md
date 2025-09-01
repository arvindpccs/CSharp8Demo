# C# 8 Demo Pack

A single console app with a **menu** to run the main C# 8 features one by one.

## Prereqs
- .NET 8 SDK (or .NET 6/7). Newer SDKs compile C# 8 just fine.
- Windows/macOS/Linux terminal.

## Run
```bash
dotnet run
```
Pick a number from the menu to execute that feature's demo.

## Features Included
1. Nullable Reference Types
2. Async Streams (IAsyncEnumerable<T>)
3. Default Interface Members
4. Switch Expressions
5. Pattern Matching Enhancements
6. Indices & Ranges (^ and ..)
7. Using Declarations
8. Null-Coalescing Assignment (??=)
9. Readonly Members in Structs
10. Static Local Functions
11. Stackalloc in nested expressions
12. Unmanaged constructed types

## Notes
- `Using Declarations` demo writes an `out.txt` to the working directory.
- Demos are minimal and safe to run multiple times.
- If you want to **force** the project to compile as C# 8, uncomment `<LangVersion>8.0</LangVersion>` in the `.csproj`.
