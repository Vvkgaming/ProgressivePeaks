

using System;
using System.Collections.Generic;

namespace MathSim23
{
    public struct ReelDetails
    {
        public double wins;
        public long hitCount;
        public long winHitCount;
        public List<int> scatterCounts;//Like 3FG,4FG,5FG
    }
    public class ReelWiseStats
    {
        public ReelDetails details;
        public string name;
        public ReelWiseStats(string name)
        {
            this.name = name;
            details = new ReelDetails();
            details.scatterCounts = new List<int>() { 0, 0, 0 };
        }
        public void AddReelData(double win, int scatterCount = 0)
        {
            details.hitCount++;
            if (scatterCount >= 3)
            {
                scatterCount = Math.Min(scatterCount, 5);
                details.scatterCounts[scatterCount - 3]++;
            }
            if (win > 0)
            {
                details.wins += win;
                details.winHitCount++;
            }
        }

       
    }
}
