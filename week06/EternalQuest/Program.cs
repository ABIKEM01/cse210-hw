using System;
using System.Collections.Generic;
using System.IO;

// Creativity & Exceeded Requirements:
// 1. Added Leveling System, you level up every 500 points.
// 2. Added Celebration Messages when leveling up.
// 3. Added colored console text for fun feedback.
// 4. Added date/time stamps for recorded goals.
// 5. Friendly beginner comments for clarity.


class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
