

using System;
using System.Collections.Generic;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
namespace MathSim23
{
    public struct WildsData
    {
        public List<int> wildCountValues;
        public List<List<int>> wildWeights;//Normal for regular spin 
        public List<List<int>> tumbleWildsWeights;
    }
    public class ClusterAdditionalWilds : TumblingClusterServer
    {
        private double maxFGMultiplier = 0;//20, 45, 100
        private ClusterAdditionalWildsDI dep;//130
        private List<double> fsThreshold = new List<double>() { 10, 60, 80, 120, 150 };// 10, 60, 90, 150 
        protected WildsData wdData;
        protected List<List<List<int>>> reelSetsWOWDSCsList = null;
        private List<int> initialFreeSpins = new List<int>();
        private List<int> baseReelSelectionWeights = new List<int>();
        private List<List<int>> freeReelSelectionWeights = new List<List<int>>();
        public ClusterAdditionalWilds(ClusterAdditionalWildsDI dep) : base(dep)
        {
            this.dep = dep;
        }
        public override void ParseXLSX()
        {
            Excel.Application xlApp = (Excel.Application)System.Runtime.InteropServices.Marshal.GetActiveObject("Excel.Application");
            Excel._Workbook xlFile = null;
            xlFile = xlApp.Workbooks[dep.XLFILENAME];
            xlApp.Calculation = Excel.XlCalculation.xlCalculationManual;
            xlFile.Activate();
            Excel.Range range;
            object[,] values;
            range = xlApp.get_Range("NormalWildWeights");
            values = (object[,])range.Value2;
            wdData = new WildsData();
            wdData.tumbleWildsWeights = new List<List<int>>();
            wdData.wildWeights = new List<List<int>>();
            wdData.wildCountValues = new List<int>();
            for (int kk = 0; kk < values.GetLength(1); kk++)
            {
                wdData.wildWeights.Add(new List<int>());
                for (int p = 0; p < values.GetLength(0); p++)
                {
                    wdData.wildWeights[wdData.wildWeights.Count - 1].Add(Convert.ToInt32(values[(1 + p), kk + 1]));
                }
            }
            int reelCount = dep.REELSETS_POSTFIX.Length / 2;
            for (int i = 0; i < reelCount; i++)
            {
                range = xlApp.get_Range("TumbleWildsWeights_" + (i + 1));
                values = (object[,])range.Value2;
                for (int kk = 0; kk < values.GetLength(1); kk++)
                {
                    wdData.tumbleWildsWeights.Add(new List<int>());
                    for (int p = 0; p < values.GetLength(0); p++)
                    {
                        wdData.tumbleWildsWeights[wdData.tumbleWildsWeights.Count - 1].Add(Convert.ToInt32(values[(1 + p), kk + 1]));
                    }
                }
            }

            range = xlApp.get_Range("InitialFG");
            values = (object[,])range.Value2;
            for (int j = 0; j < values.GetLength(0); j++)
                initialFreeSpins.Add(Convert.ToInt32(values[j + 1, 1]));
            range = xlApp.get_Range("WildCountsWeights");
            values = (object[,])range.Value2;
            for (int j = 0; j < values.GetLength(0); j++)
                wdData.wildCountValues.Add(Convert.ToInt32(values[j + 1, 1]));
            base.ParseXLSX();

            range = xlApp.get_Range("BG_Reel_Selection");
            values = (object[,])range.Value2;
            for (int j = 0; j < values.GetLength(0); j++)
                baseReelSelectionWeights.Add(Convert.ToInt32(values[j + 1, 1]));
            for (int i = 0; i <= fsThreshold.Count; i++)
            {
                freeReelSelectionWeights.Add(new List<int>());
                range = xlApp.get_Range("FG_Reel_Selection_" + i);
                values = (object[,])range.Value2;
                for (int j = 0; j < values.GetLength(0); j++)
                    freeReelSelectionWeights[i].Add(Convert.ToInt32(values[j + 1, 1]));
            }
        }
        protected override void AddReelWiseStats(StreamWriter outFile, bool onTerminal, long sampleSize)
        {

            string scatterCounts = "";
            string awAvgPerTumble = "\nBase     T1    T2    T3    T4    T5    T6";
            for (int i = 0; i < reelStats.Count; i++)
            {
                scatterCounts += "\n";
                awAvgPerTumble += "\n";
                outFile.WriteLine("Reel {1}   {0:p5}", (reelStats[i].details.wins / totalWagers), reelStats[i].name);
                for (int p = 0; p < reelStats[i].details.scatterCounts.Count; p++)
                    scatterCounts += (double)reelStats[i].details.scatterCounts[p] / (sampleSize) + "  ";
                for (int j = 0; j < reelStats[i].details.awTotal.Count; j++)
                {
                    awAvgPerTumble += reelStats[i].GetAWAvg(j).ToString("#.##") + "     ";
                }
                if (onTerminal)
                    Console.WriteLine("Reel {1}   {0:p5}", (reelStats[i].details.wins / totalWagers), reelStats[i].name);
            }
            outFile.WriteLine("\nFG Counts :" + scatterCounts);
            outFile.WriteLine("\nAW Avg :" + awAvgPerTumble);
            if (onTerminal)
            {
                Console.WriteLine(" FG Counts :" + scatterCounts);
                Console.WriteLine("\nAW Avg :" + awAvgPerTumble);
            }
            outFile.WriteLine();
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
            outFile.WriteLine("Retrigger Odds= {0:n3}", (totalfsSpins / additionalFS));
            DebugAndWriteStats("Avg. Tumbling in BG " + (baseTumblingCount / baseTumblingTriggerCount), outFile);
            DebugAndWriteStats("Wild Feature Odds in Base Spin in BG " + ((double)sampleSize / tumbler.baseSpinWildFeature), outFile);
            outFile.WriteLine();
            DebugAndWriteStats("Avg. Tumbling in FG " + (freeTumblingCount / freeTumblingTriggerCount), outFile);
            DebugAndWriteStats("Wild Feature Odds in Base Spin in FG " + ((double)totalfsSpins / tumbler.freeSpinWildFeature), outFile);
            outFile.WriteLine();
            DebugAndWriteStats("Max Multiplier " + maxFGMultiplier, outFile);
            outFile.WriteLine();
            AddHistrogram(outFile, sampleSize);
        }

        protected void DebugAndWriteStats(string msg, StreamWriter outFile)
        {
            Console.WriteLine(msg);
            outFile.WriteLine(msg);
        }

        protected override void ParseReelSets(Excel.Application xlApp)
        {
            Excel.Range range;
            object[,] values;
            reelSetsWOWDSCsList = new List<List<List<int>>>();
            //Parsing Reel Set here all
            for (int p = 0; p < dep.REELSETS_POSTFIX.Length; p++)
            {
                reelSetsList.Add(new List<List<int>>());
                reelStats.Add(new ReelWiseStats(dep.REELSETS_POSTFIX[p]));
                reelSetsWOWDSCsList.Add(new List<List<int>>());
                range = xlApp.get_Range("Reel_" + dep.REELSETS_POSTFIX[p]);
                values = (object[,])range.Value2;
                for (int i = 0; i < values.GetLength(1); i++)
                {
                    reelSetsList[p].Add(new List<int>());
                    reelSetsWOWDSCsList[p].Add(new List<int>());
                    for (int j = 0; j < values.GetLength(0); j++)
                    {
                        int temp = Convert.ToInt32(values[(j + 1), i + 1]);
                        if (j > 1)
                        {
                            reelSetsWOWDSCsList[p][i].Add(temp);
                        }
                        else
                            reelSetsWOWDSCsList[p][i].Add(0);
                        reelSetsList[p][i].Add(temp);
                    }
                }
            }
        }

        public override void PrintPartialRTP(long roundNo, long sampleSize)
        {
            Console.WriteLine("{0} of 10: {1:p5}  {2:n1} {3:p5} {4:n0} ", roundNo / (sampleSize / 10), TotalPays_All.Mean() / (bet), ((maxPossibleWin) / (bet)), (TotalPays_Freespin.Mean() / bet), capHit);
        }

        protected override void InitializeTumbler()
        {
            tumbler = new CAW_Tumbler(this.numberOfReels, this.slotHeight, this.EMPTY_ID, new List<string>(), this, this.dep, wdData);
        }

        protected int GetFSSelectionIndex()
        {
            for (int i = 0; i < fsThreshold.Count; i++)
            {
                if (singleFSWins <= (fsThreshold[i] * bet))
                    return i;
            }
            return fsThreshold.Count;
        }
        public override void CalculateSpinResponse()
        {
            if (!IsFreeSpins() && (dep.BONUS_BOOST_FEATURE || dep.BUY_FEATURE))
            {
                isBonusBoostOn = true;
                isBuyFeatureOn = dep.BUY_FEATURE;
            }
            if (!IsFreeSpins())
            {
                totalNumberOfSpinsSIMULATEDinBasegame++;
            }
            if (!IsFreeSpins())
            {
                totalWagers += bet * (isBuyFeatureOn ? buyFeatureBetMultiplier : 1);
                singleSpinWin = 0;
                singleSpinWin_WoCap = 0;
                singleFSWins = 0;
                singleFSWinsWoCap = 0;
                isCapHit = false;
                if (randomLogRequired)
                {
                    dep.ON_NEW_SESSION();
                }
            }
            WeightLog log;
            int textlog = 0;
            if (!IsFreeSpins())
            {
                ChangeReelSet(GenerateWeightedRandomNumber(null, baseReelSelectionWeights, out log));
            }
            else
            {
                int index = GetFSSelectionIndex();
                //textlog = index;
                ChangeReelSet(GenerateWeightedRandomNumber(null, freeReelSelectionWeights[index], out log) + 2);
            }
            if (randomLogRequired)
                dep.PUSH_REEL_SETS(log);
            screenSymbols = ComputeScreenSymbols(currentReelSymbols);


            //screenSymbols = new List<List<int>>()
            //{
            //    new List<int>(){2,2,2,2,2,3},
            //    new List<int>(){2,2,2,2,2,3},
            //    new List<int>(){2,2,2,2,2,3},
            //    new List<int>(){2,2,2,2,2,3},
            //    new List<int>(){2,2,2,2,2,3},
            //    new List<int>(){2,2,2,2,2,3}
            //};
            //if (randomLogRequired)
            //    dep.ADD_DETAILS(screenSymbols, IsFreeSpins());
            tumbles = tumbler.Do(true, reelSetsList[currentReelSet + reelSetsList.Count / 2], IsFreeSpins(), 1);
            if (tumbles.Count > 0)
            {
                if (IsFreeSpins())
                {
                    freeTumblingTriggerCount++;
                    freeTumblingCount += tumbles.Count;
                }
                else
                {
                    baseTumblingTriggerCount++;
                    baseTumblingCount += tumbles.Count;
                }
            }
            totalWinWoCap = 0;
            totalWin = tumbler.GetWins(tumbles);// (textlog>=1)?0: 
            totalWinWoCap = totalWin;
            ////// TODO Testing for FG 
            //if (!IsFreeSpins())
            //    tumbler.totalScatterCount = 3;
            reelStats[currentReelSet].AddReelData(totalWin, tumbler.totalScatterCount);//, scattersOnScreen
            double scWin = ComputeScatterWins(tumbler.totalScatterCount);
            totalSCWins += scWin;
            singleSpinWin_WoCap += totalWin;
            CapLimit();
            if (IsFreeSpins())
            {
                singleFSWins += totalWin;
                singleFSWinsWoCap += totalWinWoCap;
            }
            if (isCapHit)
            {
                currentFreeSpin = maxFreeSpins;
            }
            singleSpinWin += totalWin;
            if (!IsFreeSpins())
            {
                TotalPays_BGLines.Push(totalWin - scWin, true);
                basePayhits.PushPay(totalWin - scWin, 1);
                basePayWoCaphits.PushPay(totalWinWoCap - scWin, 1);
            }
            if (tumbler.totalScatterCount > 2)
            {
                if (!IsFreeSpins())
                {
                    if (tumbler.totalScatterCount > 5)
                        tumbler.totalScatterCount = 5;
                    InitFreeSpins(tumbler.totalScatterCount);
                    singleFSWins += scWin;
                    singleFSWinsWoCap += scWin;
                }
                else
                    AwardAdditionalFreeSpins(tumbler.totalScatterCount);
            }
            if (IsFreeSpins() || initFS)
            {
                currentFreeSpin++;
                if (currentFreeSpin > 1)
                {
                    TotalPays_FGLines.Push(totalWin, true);
                }

                if (IsLastFreeSpin())
                {
                    TotalPays_Freespin.Push(singleFSWins, true);
                    freePayhits.PushPay(singleFSWins, 1);
                    freePayWoCaphits.PushPay(singleFSWinsWoCap, 1);
                }
            }

            if (!IsFreeSpins() || (IsFreeSpins() && IsLastFreeSpin()))
            {
                TotalPays_All.Push(singleSpinWin, true);
                totalPayHits.PushPay(singleSpinWin, 1);
                if (dep.CUMULATIVE_BALANCE_FILE_REQUIRED)
                    balStats.AddSpinBalance(bet, singleSpinWin);
                totalPayWoCapHits.PushPay(singleSpinWin_WoCap, 1);
                if (singleSpinWin > 0)
                    MLHFCount++;
                //record Play Time session data
                if (currentSession_Time < SessionData_NumRuns)
                {
                    if (currentBankRoll_Time >= bet)
                    {
                        currentBankRoll_Time += (int)totalWin - bet;
                        numGamesPlayed_Time++;
                    }
                    else
                    {
                        SessionData_Time.Add(numGamesPlayed_Time);
                        numGamesPlayed_Time = 1;
                        currentBankRoll_Time = BankRoll_PlayTime + (int)singleSpinWin - bet;
                        currentSession_Time++;
                    }
                }

                //record Session Cost data
                if (currentSession_Cost < SessionData_NumRuns)
                {
                    if (numGamesPlayed_Cost < SessionCost_NumSpins)
                    {
                        numGamesPlayed_Cost++;
                        currentBankRoll_Cost += (int)singleSpinWin - bet;
                    }
                    else
                    {
                        SessionData_Cost.Add(BankRoll_SessionCost - currentBankRoll_Cost);
                        numGamesPlayed_Cost = 1;
                        currentBankRoll_Cost = BankRoll_SessionCost + (int)singleSpinWin - bet;
                        currentSession_Cost++;
                    }
                }
            }
            if (singleSpinWin_WoCap > maxPossibleWin)
            {
                maxPossibleWin = singleSpinWin_WoCap;
            }
            totalWins += totalWin;

            if (IsFreeSpins())
            {
                if (currentFreeSpin == 1)
                {
                    baseWins += totalWin - scWin;
                    fsWins += scWin;
                }
                else
                    fsWins += totalWin * freeSpinsCurrentMultiplier;
            }

            if (!IsFreeSpins())
            {
                baseWins += totalWin;
            }

            if (IsLastFreeSpin())
            {
                totalfsSpins += maxFreeSpins;
                maxFGMultiplier = Math.Max(maxFGMultiplier, globalMultiplier);
                ResetFreeSpins();
            }
            if (!IsFreeSpins())//Means free spins also lasted
            {
                if (singleSpinWin_WoCap >= (1000 * bet))
                    hit1000x++;
                if (singleSpinWin_WoCap >= (5000 * bet))
                    hit5000x++;
                if (singleSpinWin_WoCap >= (10000 * bet))
                    hit10000x++;
            }
        }

        protected override void AwardAdditionalFreeSpins(int numberOfScatters)
        {
            if (numberOfScatters > 5)
                numberOfScatters = 5;
            maxFreeSpins += initialFreeSpins[numberOfScatters - 3];
            additionalFS++;
        }

        protected override void InitFreeSpins(int numberOfScatters)
        {
            initFS = true;
            currentFreeSpin = 0;
            maxFreeSpins = initialFreeSpins[numberOfScatters - 3];
            totalFreeSpins = initialFreeSpins[numberOfScatters - 3];
            freeSpinsCurrentMultiplier = 1;
            freeSpinsTotalMultiplier = 1;
            freeSpinCurrentWin = 0;
            freeSpinTotalWinMultiplied = 0;
            freeSpinsSessions++;
            fsInitWin = totalWin;
            globalMultiplier = 1;
        }

        protected override List<List<int>> ComputeScreenSymbols(List<List<int>> reelSymbolsList)
        {
            WeightLog log;
            List<List<int>> computedScreenSymbols = new List<List<int>>();
            int wdScCount = 0;
            for (int i = 0; i < screenSymbols.Count; i++)
            {
                computedScreenSymbols.Add(new List<int>());
                for (int j = 0; j < screenSymbols[i].Count; j++)
                {
                    int currentIdx = GenerateWeightedRandomNumber(null, reelSymbolsList[i], out log);
                    if (currentIdx == 1 && IsFreeSpins())
                    {
                        wdScCount++;
                        if (randomLogRequired)
                            dep.ON_MULTIPIER_ADDITION();
                    }
                    computedScreenSymbols[i].Add(currentIdx + 1);
                }
            }

            return computedScreenSymbols;
        }
    }
}
