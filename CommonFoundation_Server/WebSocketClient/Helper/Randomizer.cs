using System;

namespace WebSocketClient
{
    internal static class Randomizer
    {
        static Random _rnd = new Random(DateTime.Now.Millisecond);
        
        internal static int GetRandom(int minValueInclusive, int maxValueExclusive)
        {
            return _rnd.Next(minValueInclusive, maxValueExclusive);           
        }
    }
}