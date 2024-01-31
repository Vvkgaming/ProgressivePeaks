using System;
using System.Collections.Generic;
using System.IO;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */
namespace MathSim23
{

    //Need to true PAyout helper required constant
    public class ClusterServer : CustomServer
    {

        private CustomServerDI dep;
        protected ClusterFinder finder = null;
        /// <summary>
        /// Symbols for which we need to calculate cluster combinatoin 
        /// </summary>
        protected List<int> payingSymbols = new List<int>();
        protected int workingLevel = 1;
        public ClusterServer(CustomServerDI dep) : base(dep)
        {
            this.dep = dep;
        }
        //public override void DebugLogSheet(long sampleSize, string diffs)
        //{
        //    base.DebugLogSheet(sampleSize, diffs);
        //    StreamWriter outFile = new StreamWriter(dep.TXTFILE + dep.GAME_NAME + ".txt");
        //    AddBasicStats(outFile, sampleSize);
        //    outFile.WriteLine();
        //    AddReelWiseStats(outFile, true, sampleSize);
        //    outFile.WriteLine();
        //    PrintCapLimits(outFile, sampleSize);
        //    outFile.WriteLine();
        //    AddHistrogram(outFile, sampleSize);
        //}

        public override void ParseXLSX()
        {
            base.ParseXLSX();
            finder = new ClusterFinder(numberOfReels, slotHeight, new PayoutDataHelper(payoutData));
            for (int i = 3; i < dep.symbols.Length; i++)
            {
                payingSymbols.Add(i);
            }
        }
        /// <summary>
        /// Method will calculate Cluster wins for all symbols
        /// </summary>
        /// <returns></returns>
        public override List<WinLineInfo> ComputeScreenClusterWins()
        {
            List<WinLineInfo> lineWins = new List<WinLineInfo>();
            int id = 1;
            int mul = IsFreeSpins() ? globalMultiplier : 1;
            for (int i = 0; i < payingSymbols.Count; i++)
            {
                List<List<int>> islands = finder.FindFor(payingSymbols[i], screenSymbols, workingLevel);
                for (int j = 0; j < islands.Count; j++)
                {
                    WinLineInfo linewin = new WinLineInfo();
                    linewin.containsWild = false;
                    linewin.dominatingSymbol = payingSymbols[i];
                    linewin.Id = id;
                    linewin.Positions = islands[j].ToArray();
                    linewin.win = mul * finder.payoutData.GetPay(linewin.dominatingSymbol, linewin.Positions.Length, workingLevel);
                    if (IsFreeSpins())
                        freeDistribution.PushData(linewin.dominatingSymbol, (Math.Min(linewin.Positions.Length, dep.MAX_WIN_OAK) - 1), linewin.win);
                    else
                        baseDistribution.PushData(linewin.dominatingSymbol, (Math.Min(linewin.Positions.Length, dep.MAX_WIN_OAK) - 1), linewin.win);
                    lineWins.Add(linewin);
                    id++;
                }
            }

            return lineWins;
        }

        protected override void ComputeWins()
        {
            List<WinLineInfo> screenWinList = ComputeScreenClusterWins();
            totalWin = 0;
            for (int screenWinIdx = 0; screenWinIdx < screenWinList.Count; screenWinIdx++)
            {
                totalWin += screenWinList[screenWinIdx].win;
            }
        }
    }
}
