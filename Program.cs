using System;

namespace CSharpVariablesDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║      C# Variables - Educational Demo      ║");
            Console.WriteLine("╚══════════════════════════════════════════╝\n");

            // ─────────────────────────────────────────
            // 1. INTEGER TYPES
            // ─────────────────────────────────────────
            Console.WriteLine("── 1. Integer Types ──");

            byte myByte = 255;               // 0 to 255
            short myShort = -32768;            // -32,768 to 32,767
            int myInt = 2_147_483_647;     // most common integer type
            long myLong = 9_223_372_036_854_775_807L;

            Console.WriteLine($"  byte   : {myByte}");
            Console.WriteLine($"  short  : {myShort}");
            Console.WriteLine($"  int    : {myInt}");
            Console.WriteLine($"  long   : {myLong}\n");

            // ─────────────────────────────────────────
            // 2. FLOATING-POINT TYPES
            // ─────────────────────────────────────────
            Console.WriteLine("── 2. Floating-Point Types ──");

            float myFloat = 3.14f;           // ~7 digits precision  (suffix f)
            double myDouble = 3.141592653589;  // ~15 digits precision (default)
            decimal myDecimal = 3.14159265358979323846m; // ~28 digits (suffix m, use for money)

            Console.WriteLine($"  float   : {myFloat}");
            Console.WriteLine($"  double  : {myDouble}");
            Console.WriteLine($"  decimal : {myDecimal}\n");

            // ─────────────────────────────────────────
            // 3. TEXT TYPES
            // ─────────────────────────────────────────
            Console.WriteLine("── 3. Text Types ──");

            char myChar = 'A';               // single character, single quotes
            string myString = "Hello, C#!";      // sequence of characters, double quotes

            Console.WriteLine($"  char   : {myChar}");
            Console.WriteLine($"  string : {myString}\n");

            // ─────────────────────────────────────────
            // 4. BOOLEAN TYPE
            // ─────────────────────────────────────────
            Console.WriteLine("── 4. Boolean Type ──");

            bool isLearning = true;
            bool isExpert = false;

            Console.WriteLine($"  isLearning : {isLearning}");
            Console.WriteLine($"  isExpert   : {isExpert}\n");

            // ─────────────────────────────────────────
            // 5. VAR - IMPLICIT TYPING
            // ─────────────────────────────────────────
            Console.WriteLine("── 5. var (Implicit Typing) ──");

            // The compiler figures out the type automatically
            var name = "Alice";           // inferred as string
            var age = 30;               // inferred as int
            var score = 98.5;             // inferred as double

            Console.WriteLine($"  var name  = \"{name}\"   → {name.GetType().Name}");
            Console.WriteLine($"  var age   = {age}           → {age.GetType().Name}");
            Console.WriteLine($"  var score = {score}         → {score.GetType().Name}\n");

            // ─────────────────────────────────────────
            // 6. CONSTANTS
            // ─────────────────────────────────────────
            Console.WriteLine("── 6. Constants (const) ──");

            const double Pi = 3.14159265358979;
            const int MaxPlayers = 4;

            Console.WriteLine($"  const Pi         = {Pi}");
            Console.WriteLine($"  const MaxPlayers = {MaxPlayers}\n");

            // ─────────────────────────────────────────
            // 7. NULLABLE TYPES
            // ─────────────────────────────────────────
            Console.WriteLine("── 7. Nullable Types ──");

            int? nullableInt = null;   // can hold an int OR null
            string? nullableString = null;   // can hold a string OR null

            Console.WriteLine($"  int?    nullableInt    = {nullableInt ?? (object)"null"}");
            Console.WriteLine($"  string? nullableString = {nullableString ?? "null"}\n");

            // Give them a value
            nullableInt = 42;
            nullableString = "Now I have a value!";
            Console.WriteLine($"  After assignment:");
            Console.WriteLine($"  nullableInt    = {nullableInt}");
            Console.WriteLine($"  nullableString = {nullableString}\n");

            // ─────────────────────────────────────────
            // 8. TYPE CONVERSION
            // ─────────────────────────────────────────
            Console.WriteLine("── 8. Type Conversion ──");

            int source = 100;
            double implicit_conv = source;           // implicit (safe, no data loss)
            int explicit_conv = (int)3.99;        // explicit cast (data loss: becomes 3)
            string parsed = Convert.ToString(source); // using Convert class
            int parsed2 = int.Parse("250");        // parsing from string

            Console.WriteLine($"  int    → double (implicit) : {implicit_conv}");
            Console.WriteLine($"  double → int    (explicit) : {explicit_conv}  ← 3.99 truncated to 3");
            Console.WriteLine($"  int    → string (Convert)  : \"{parsed}\"");
            Console.WriteLine($"  string → int    (Parse)    : {parsed2}\n");

            // ─────────────────────────────────────────
            // SUMMARY TABLE
            // ─────────────────────────────────────────
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║             Quick Reference Summary           ║");
            Console.WriteLine("╠══════════════╦═══════════════╦═══════════════╣");
            Console.WriteLine("║ Type         ║ Example Value ║ Use For       ║");
            Console.WriteLine("╠══════════════╬═══════════════╬═══════════════╣");
            Console.WriteLine("║ int          ║ 42            ║ Whole numbers ║");
            Console.WriteLine("║ double       ║ 3.14          ║ Decimals      ║");
            Console.WriteLine("║ decimal      ║ 9.99m         ║ Money/finance ║");
            Console.WriteLine("║ bool         ║ true/false    ║ Flags/logic   ║");
            Console.WriteLine("║ char         ║ 'A'           ║ One character ║");
            Console.WriteLine("║ string       ║ \"Hello\"       ║ Text          ║");
            Console.WriteLine("║ var          ║ (inferred)    ║ Shorthand     ║");
            Console.WriteLine("║ const        ║ fixed value   ║ Constants     ║");
            Console.WriteLine("║ int?         ║ null or int   ║ Optional data ║");
            Console.WriteLine("╚══════════════╩═══════════════╩═══════════════╝");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}