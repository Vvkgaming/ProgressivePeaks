

using MathSim23;
using System.Collections.Generic;
using System.IO;

namespace CustomToolCode
{
    public class WaysServer : CustomServer
    {
        private CustomServerDI dep;
        public WaysServer(CustomServerDI dep) : base(dep)
        {
            this.dep = dep;
        }
        public override void DebugLogSheet(long sampleSize, string diffs)
        {
            base.DebugLogSheet(sampleSize, diffs);
            StreamWriter outFile = new StreamWriter(dep.TXTFILE + dep.GAME_NAME + ".txt");
            AddBasicStats(outFile, sampleSize);
            outFile.WriteLine();
            AddReelWiseStats(outFile, true, sampleSize);
            outFile.WriteLine();
            PrintCapLimits(outFile, sampleSize);
            outFile.WriteLine();
            AddHistrogram(outFile, sampleSize);
        }

        protected override void ComputeWins()
        {
            windowWiseWildMultiplier = 1;
            List<WinLineInfo> screenWinList = ComputeScreenWaysWins();
            totalWin = 0;
            for (int screenWinIdx = 0; screenWinIdx < screenWinList.Count; screenWinIdx++)
            {
                double lineWin = payoutData[screenWinList[screenWinIdx].dominatingSymbol][screenWinList[screenWinIdx].Positions.Length - 1];
                lineWin *= ApplyLineOrWaysWiseWildMultiplier(screenWinList[screenWinIdx]);//TODO for lineorWayWise Multiplier update logic in method
                totalWin += lineWin;
                if (!IsFreeSpins())
                {
                    baseDistribution.PushData(screenWinList[screenWinIdx].dominatingSymbol, (screenWinList[screenWinIdx].Positions.Length - 1), lineWin);
                }
                else
                {
                    freeDistribution.PushData(screenWinList[screenWinIdx].dominatingSymbol, (screenWinList[screenWinIdx].Positions.Length - 1), lineWin);
                }
            }

            totalWin *= windowWiseWildMultiplier;
        }
    }
}
