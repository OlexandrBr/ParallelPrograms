using System;
using System.IO;
using System.Linq;

namespace UniqueNumbersPLINQ
{
    internal class Logic
    {
        public static int CountUnique(string filePath)
        {

            string text = File.ReadAllText(filePath);

            int[] numbers = text
    .Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(s =>
    {
        bool ok = int.TryParse(s, out int value);
        return new { ok, value };
    })
    .Where(x => x.ok)
    .Select(x => x.value)
    .ToArray();



            // PLINQ
            int uniqueCount = numbers
                .AsParallel()
                .Distinct()
                .Count();

            return uniqueCount;
        }
    }
}