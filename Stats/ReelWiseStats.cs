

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
        public List<long> awHit;
        public List<long> awTotal;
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
            details.awHit = new List<long>();
            details.awTotal = new List<long>();
            for (int i = 0; i < 7; i++)
            {
                details.awTotal.Add(0);
                details.awHit.Add(0);
            }
        }
        public string GetScatterDetails(double sample)
        {
            string scStr = "";
            for (int k = 0; k < details.scatterCounts.Count; k++)
            {
                scStr += ((double)details.scatterCounts[k] / sample).ToString("0.000000") + "    ";
            }
            return scStr;   
        }
        public void AddReelData(double win, int scatterCount = 0)
        {
            details.hitCount++;
            if (scatterCount >= 4)
            {
                scatterCount = Math.Min(scatterCount, 6);
                details.scatterCounts[scatterCount - 4]++;
            }
            if (win > 0)
            {
                details.wins += win;
                details.winHitCount++;
            }
        }

       
    }
}
