

namespace MathSim23
{
    public struct ReelDetails
    {
        public double wins;
        public long hitCount;
        public long winHitCount;
    }
    public class ReelWiseStats
    {
        public ReelDetails details;
        public string name;
        public ReelWiseStats(string name)
        {
            this.name = name;
            details = new ReelDetails();
        }
        public void AddReelData(double win)
        {
            details.hitCount++;
            if (win > 0)
            {
                details.wins += win;
                details.winHitCount++;
            }
        }
    }
}
