using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Excel = Microsoft.Office.Interop.Excel;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Statistics;
using MathNet.Numerics.Random;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */

namespace MathSim23
{
    public class WinLineInfo
    {
        public int Id;
        public int[] Positions;
        public int dominatingSymbol;
        public bool containsWild;
        public double win;
    }

    /// <summary>
    /// Used for Line Pay and Ways Game Only
    /// </summary>
    public class CustomServer
    {
        //Game Variables
        public List<int> multiplierValues = new List<int>();
        public List<List<int>> multiplierWeightsBG = new List<List<int>>();
        public List<List<int>> multiplierWeightsFG = new List<List<int>>();
        public List<List<int>> freeReelSelectionWeights = new List<List<int>>();
        public List<int> baseReelSelectionWeights = new List<int>();
        public double mulFgHit = 0, mulBgHit = 0;

        public List<double> fsThreshold = new List<double>();
        //Keep it private to make sure in drived class we can have more dependecnies variable dep.
        private CustomServerDI dep;//This dependecey we can create as per our requirement in Drived class 
        protected int slotHeight = 0;
        protected int numberOfReels = 0;
        protected int lines = 0;
        protected int bet = 0;
        protected LINES_EVALUATION_TYPE evalType = LINES_EVALUATION_TYPE.L2R;
        public int globalMultiplier = 1;
        public CustomServer(CustomServerDI dep)
        {
            this.dep = dep;
        }
        public Random rnd = new MersenneTwister();
        protected LongRandom lRnd = new LongRandom();
        protected double totalWagers = 0;
        protected double totalWins = 0;
        protected double baseWins = 0;
        protected double fsWins = 0;
        protected double additionalFS = 0;
        protected double respinWins = 0;
        protected double respinInFSWins = 0;
        protected int freeSpinsSessions = 0;
        protected int jackpotSessions = 0;
        protected int respinSessions = 0;
        protected int respinInFSSession = 0;
        protected double jackpotWinsDiamondStrike = 0;


        public int stopOffset = 1;
        protected double balance = 500;
        protected List<List<int>> currentReelSymbols = null;
        public List<List<int>> screenSymbols = null;
        protected List<List<int>> payoutData = null;
        public int[] stopPositions = new int[] { };
        protected int[][] linesDef;
        protected double totalWin = 0;
        protected double totalWinWoCap = 0;
        protected double windowWiseWildMultiplier = 1;
        protected double totalSCWins = 0;

        protected List<List<List<int>>> reelSetsList = null;
        public int currentReelSet = 0;

        //free spins parameters
        protected bool initFS = false;
        protected int currentFreeSpin = 0;
        protected int maxFreeSpins = 0;
        protected int totalFreeSpins = 0;
        protected int freeSpinsCurrentMultiplier = 0;
        protected int freeSpinsTotalMultiplier = 0;
        protected double freeSpinCurrentWin = 0;
        protected double freeSpinTotalWinMultiplied = 0;
        protected double fsInitWin = 0;
        protected double totalfsSpins = 0;

        //RTP and HITRATE per symbol
        protected SymbolsDistributionStats baseDistribution;
        protected SymbolsDistributionStats freeDistribution;

        //respin variables
        protected int currentRespin = -1;

        public WaysUtil waysUtil = null;

        protected double totalNumberOfSpinsSIMULATEDinBasegame = 0;
        protected double maxPossibleWin = 0;
        protected bool isFsDebug = false;
        //int totalNumberOfSymbols = 13;
        protected string[] symbolsNames;
        //bool isFeatureDebug = false;


        protected RunningStats TotalPays_All;
        protected RunningStats TotalPays_BGLines;
        protected RunningStats TotalPays_FGLines;
        protected RunningStats TotalPays_Freespin;
        protected RunningStats NumFreespinsPlayed;
        /*PayHits for Base Game, free Game and other featuyres*/
        protected PayHitsStats basePayhits;
        protected PayHitsStats basePayWoCaphits;
        protected PayHitsStats freePayhits;
        protected PayHitsStats freePayWoCaphits;
        protected PayHitsStats totalPayHits;
        protected PayHitsStats totalPayWoCapHits;
        protected CumulativeBalanceStats balStats;

        protected int MLHFCount = 0;
        Normal normal = new Normal(0, 1);
        /*confindence Level*/
        protected double Z_90 = 0;
        protected double Z_95 = 0;
        protected double Z_99 = 0;
        /*Standard Deviation Variables*/
        double StdDev_All = 0.0;
        double StdDev_BGWays = 0.0;
        double StdDev_Freespin = 0.0;
        /*Confidence Interval Variables*/
        double[] CI_All = new double[2];
        double[] CI_BGWays = new double[2];
        double[] CI_Freespin = new double[2];

        /*Theortical RTPS*/
        protected double tGameRTP = 0;
        protected double tBaseWaysRTP = 0;
        protected double tFreespinRTP = 0;
        protected double tFreespinMean = 0;

        double[] HandlePulls = { 1000, 10000, 100000, 1000000, 10000000, 100000000, 1000000000 };
        double[,] DeviationTables;

        /*Random Log Vriable*/
        public bool randomLogRequired = false;

        /*Bank Roll Variables*/
        protected long BankRoll_SessionCost = 0; //100 * (int)TotalBet[SimBetLevel];
        protected long BankRoll_PlayTime = 0; //50 * (int)TotalBet[SimBetLevel];
        protected long SessionData_NumRuns = 100000;
        protected long SessionCost_NumSpins = 100;
        protected long currentBankRoll_Time = 0;
        protected long currentBankRoll_Cost = 0;
        protected long numGamesPlayed_Time = 0;
        protected long numGamesPlayed_Cost = 0;
        protected long currentSession_Time = 0;
        protected long currentSession_Cost = 0;
        protected List<double> SessionData_Cost = new List<double>();
        protected List<double> SessionData_Time = new List<double>();

        //ReelWise Stats
        public List<ReelWiseStats> reelStats = new List<ReelWiseStats>();
        /**Cap Variables**/
        protected int hit1000x = 0, hit5000x = 0, hit10000x = 0;
        protected int capLimit = 10000, capHit = 0;
        protected bool isCapHit = false;
        protected double singleSpinWin = 0, singleSpinWin_WoCap = 0, singleFSWins = 0, singleFSWinsWoCap = 0;
        public PayoutDataHelper payoutDataHelper;

        /** Buy Feature Variables**/
        protected bool isBuyFeatureOn = false;
        protected int buyFeatureBetMultiplier = 100;

        /** Bonus Boost Feature Variables**/
        protected bool isBonusBoostOn = false;


        protected virtual void ParseReelSets(Excel.Application xlApp)
        {
            Excel.Range range;
            object[,] values;
            //Parsing Reel Set here all
            for (int p = 0; p < dep.REELSETS_POSTFIX.Length; p++)
            {
                reelSetsList.Add(new List<List<int>>());
                reelStats.Add(new ReelWiseStats(dep.REELSETS_POSTFIX[p]));
                for (int i = 0; i < numberOfReels; i++)
                {
                    reelSetsList[p].Add(new List<int>());
                    range = xlApp.get_Range("Reel" + (i + 1) + "_" + dep.REELSETS_POSTFIX[p]);
                    values = (object[,])range.Value2;
                    for (int j = 0; j < values.GetLength(0); j++)
                    {
                        reelSetsList[p][i].Add(Array.IndexOf(symbolsNames, (string)values[(1 + j), 1]));
                    }
                }
            }
            UpdateReelSymbols(reelSetsList[currentReelSet]);
        }
        /**
* Parse Excel Sheet 
*/
        public virtual void ParseXLSX()
        {
            reelSetsList = new List<List<List<int>>>();
            Excel.Application xlApp = (Excel.Application)System.Runtime.InteropServices.Marshal.GetActiveObject("Excel.Application");
            Excel._Workbook xlFile = null;
            try
            {
                xlFile = xlApp.Workbooks[dep.XLFILENAME];
            }
            catch (System.Runtime.InteropServices.COMException e)
            {
                Console.WriteLine("Closing sim. Please open {0} before restarting.", dep.XLFILENAME);
                Console.WriteLine("Press any key to exit." + e);
                Console.ReadKey();
                Environment.Exit(1);
            }

            stopPositions = new int[numberOfReels];
            xlApp.Calculation = Excel.XlCalculation.xlCalculationManual;
            xlFile.Activate();
            Excel.Range range;
            //object[,] values;
            ParseReelSets(xlApp);
            capLimit = dep.CAP_LIMIT;
            range = xlApp.get_Range(dep.PAYTABLE_KEY);
            ParsePayoutData(range);
            if (!dep.NON_PAYLINES_GAME)
            {
                range = xlApp.get_Range(dep.PAYLINES);
                ParsePaylines(range);
            }
            //Theoretical RTPs
            range = xlApp.get_Range(dep.T_GameRTP);
            tGameRTP = range.Value2;
            range = xlApp.get_Range(dep.B_GameRTP);
            tBaseWaysRTP = range.Value2;
            range = xlApp.get_Range(dep.F_GameRTP);
            tFreespinRTP = range.Value2;
            range = xlApp.get_Range("tFreespinMean");
            tFreespinMean = range.Value2;
            object[,] values;
            range = xlApp.get_Range("BG_Reel_Selection");
            values = (object[,])range.Value2;
            for (int j = 0; j < values.GetLength(0); j++)
                baseReelSelectionWeights.Add(Convert.ToInt32(values[j + 1, 1]));
            for (int i = 0; i <= fsThreshold.Count; i++)
            {
                freeReelSelectionWeights.Add(new List<int>());
                range = xlApp.get_Range("FG_Reel_Selection" + i);
                values = (object[,])range.Value2;
                for (int j = 0; j < values.GetLength(0); j++)
                    freeReelSelectionWeights[i].Add(Convert.ToInt32(values[j + 1, 1]));
            }

            if (dep.PAYOUT_HELPER_REQUIRED)
            {
                payoutDataHelper = new PayoutDataHelper(payoutData);
            }

            if (dep.BUY_FEATURE)
                Console.WriteLine("************************************** BUY Feature **************************************");


            if (dep.BONUS_BOOST_FEATURE)
                Console.WriteLine("************************************** BONUS Feature **************************************");


            if (!dep.BONUS_BOOST_FEATURE && !dep.BUY_FEATURE)
                Console.WriteLine("************************************** Regular Game **************************************");
        }

        /*
         * Method to Print RTP on partiation as Run 10M then after each 1m RTP will be print
         */
        public virtual void PrintPartialRTP(long roundNo, long sampleSize)
        {
            Console.WriteLine("{0} of 10: {1:p5}", roundNo / (sampleSize / 10), TotalPays_All.Mean() / (bet));
        }

        protected int GetFSSelectionIndex(List<double> thresohld)
        {
            for (int i = 0; i < thresohld.Count; i++)
            {
                if (singleFSWins <= (thresohld[i] * bet))
                    return i;
            }
            return thresohld.Count;
        }
        /*
         * Parse PAytable Table in 2d Array
         */
        protected void ParsePayoutData(Excel.Range range)
        {
            int forceEntry = 1;
            payoutData = new List<List<int>>();
            payoutData.Add(new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0 });//Add for Bonus symbol
            object[,] values;
            values = (object[,])range.Value2;
            for (int j = 0; j < values.GetLength(0); j++)
            {
                payoutData.Add(new List<int>());
                for (int k = 1; k < values.GetLength(1); k++)
                {
                    payoutData[j + forceEntry].Add(Convert.ToInt32(values[(j + 1), (k + 1)]));
                }

                if (j == 0 && !dep.HAS_WILD)
                {
                    payoutData.Add(new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0 });//Added for Wild Symbol if wild is not in Game
                    forceEntry++;
                }
            }
        }

        /*
         * Parse Paylines 
         */
        protected void ParsePaylines(Excel.Range range)
        {
            //linesDef
            List<int[]> temp = new List<int[]>();
            object[,] values;
            values = (object[,])range.Value2;
            int linesInMathSheet = (int)(lines * (evalType == LINES_EVALUATION_TYPE.Both ? 0.5 : 1));
            for (int i = 0; i < linesInMathSheet; i++)
            {
                temp.Add(new int[numberOfReels]);
                for (int j = 0; j < numberOfReels; j++)
                {
                    temp[i][j] = Convert.ToInt32(values[i + 1, j + 1]);
                }
            }

            if (evalType == LINES_EVALUATION_TYPE.Both)//if only R2L then it will be filled exactly R2l way in Mathsheet
            {
                for (int j = 0; j < linesInMathSheet; j++)
                {
                    temp.Add(new int[numberOfReels]);
                    for (int k = 0; k < numberOfReels; k++)
                    {
                        temp[temp.Count - 1][k] = temp[j][numberOfReels - k - 1];
                    }
                }
            }
            linesDef = temp.ToArray();
        }


        protected void PrintCapLimits(StreamWriter outFile, long sampleSize)
        {
            outFile.WriteLine(" 1000x Odds : {0:n0}", (double)sampleSize / hit1000x);
            outFile.WriteLine(" 5000x Odds : {0:n0}", (double)sampleSize / hit5000x);
            outFile.WriteLine(" 10000x Odds : {0:n0}", (double)sampleSize / hit10000x);
        }
        /*
         * Method used to print stats in Files and console on completion of Sim.
         *    base.DebugLogSheet(sampleSize, diffs);
         * Override this method in Extened class and call following 
         * StreamWriter outFile = new StreamWriter(dep.TXTFILE + dep.GAME_NAME + ".txt");
            AddBasicStats(outFile, sampleSize);
            AddHistrogram(outFile, sampleSize);
         */
        public virtual void DebugLogSheet(long sampleSize, string diffs)
        {
            #region /*Just to Show how it will work in Derived class .... Override and paste below commented statements*/
            //base.DebugLogSheet(sampleSize, diffs);
            //StreamWriter outFile = new StreamWriter(dep.TXTFILE + dep.GAME_NAME + ".txt");
            //AddBasicStats(outFile, sampleSize);
            //outFile.WriteLine();
            //AddReelWiseStats(outFile, true);
            //outFile.WriteLine();
            //PrintCapLimits(outFile, sampleSize);
            //outFile.WriteLine();
            //AddHistrogram(outFile, sampleSize);
            #endregion
            GetSimStats(sampleSize);
            string dataSheet = diffs + "\n";
            dataSheet += "******************** Simulation " + sampleSize + " *******************\n";
            dataSheet += "balance=" + string.Format("{0:N2}", balance) + "\n";
            dataSheet += "totalWagers=" + string.Format("{0:N2}", totalWagers) + "\n";
            dataSheet += "totalWins=" + string.Format("{0:N2}", totalWins) + "\n";
            dataSheet += "baseGameWins=" + string.Format("{0:N2}", baseWins) + "\n";
            dataSheet += "freeSpinsSessions=" + freeSpinsSessions + "\n";
            dataSheet += "additionalFSSessions=" + additionalFS + "\n";
            dataSheet += "maxPossibleWin=" + ((maxPossibleWin) / (bet)) + "\n";
            dataSheet += "fsWins=" + string.Format("{0:N2}", fsWins) + "\n";
            dataSheet += "Avg. Fs Pay=" + string.Format("{0:N2}", (fsWins / (bet * freeSpinsSessions))) + "\n";
            dataSheet += "Avg. Free Spins =" + string.Format("{0:N2}", (totalfsSpins / (freeSpinsSessions))) + "\n";
            dataSheet += "Scatter RTP =" + (totalSCWins / totalWagers) * 100 + "\n";
            dataSheet += "BaseGameHITRATE=" + totalNumberOfSpinsSIMULATEDinBasegame / MLHFCount + "\n";
            dataSheet += "Cap Hit" + capHit + "\n";
            if (freeSpinsSessions > 0)
                dataSheet += "fsHITRATE=" + totalNumberOfSpinsSIMULATEDinBasegame / freeSpinsSessions + "\n";
            if (jackpotSessions > 0)
                dataSheet += "JackpotHITRATE=" + (totalNumberOfSpinsSIMULATEDinBasegame / jackpotSessions) + "\n";
            // dataSheet+="respinHITRATE=" + (respinSessions > 0 ? (spinCounter + sampleSize) / respinSessions : 0);
            double baseGameRTP = (baseWins / totalWagers) * 100;
            double fsRTP = ((fsWins) / totalWagers) * 100;
            double jackpotRTP = ((jackpotWinsDiamondStrike) / totalWagers) * 100;
            // dataSheet += "Jackpot RTP " + jackpotRTP + "\n";
            dataSheet += "baseGameRtp=" + baseGameRTP + "\n";
            dataSheet += "fsRTP=" + fsRTP + "\n";
            dataSheet += "totalRTP=" + (baseGameRTP + fsRTP) + "\n";

            Console.WriteLine("baseGameRtp " + baseGameRTP);
            Console.WriteLine("fsRTP " + fsRTP);
            Console.WriteLine("totalRTP " + (baseGameRTP + fsRTP));
            dataSheet += "MLHFCount " + (MLHFCount / (double)sampleSize) * 100;
            Console.WriteLine(dataSheet);

            //StreamWriter outFile = new StreamWriter(Constants.TXTFILE);
            //AddBasicStats(outFile,sampleSize);
            //AddHistrogram(outFile, sampleSize);

            //outFile.WriteLine("Base Game - Scatter RTP: {0:p5}", TotalPays_BGScatter.Sum() / ((double)NumSims * TotalBet[SimBetLevel]));
            //if (tBaseScatterRTP[SimBetLevel] < CI_BGScatter[0] || tBaseScatterRTP[SimBetLevel] > CI_BGScatter[1])
            //    outFile.WriteLine("FAILED: ({0:n5}, {1:n5}); tRTP = {2:n5}", CI_BGScatter[0], CI_BGScatter[1], tBaseScatterRTP[SimBetLevel]);
            //outFile.WriteLine();

            //outFile.WriteLine("Base Game - Total RTP: {0:p5}", TotalPays_BGTotal.Sum() / ((double)NumSims * TotalBet[SimBetLevel]));
            ////if (tBaseScatterRTP[SimBetLevel] < CI_BGScatter[0] || tBaseScatterRTP[SimBetLevel] > CI_BGScatter[1])
            ////    outFile.WriteLine("FAILED: ({0:n5}, {1:n5}); tRTP = {2:n5}", CI_BGScatter[0], CI_BGScatter[1], tBaseScatterRTP[SimBetLevel]);
            //outFile.WriteLine();



            //outFile.WriteLine("Pick Feature RTP: {0:p5}", TotalPays_PickBonus.Sum() / ((double)NumSims * TotalBet[SimBetLevel]));
            //outFile.WriteLine("Pick Feature Total Avg Pay: {0:n5}", TotalPays_PickBonus.Mean() / TotalBet[SimBetLevel]);
            //outFile.WriteLine("Pick Feature Frequency: {0:n5}", (double)NumSims / TotalPays_PickBonus.Count());
            //outFile.WriteLine("Pick Feature Max Pay: {0:n0}", TotalPays_PickBonus.Max());
            //if (tPickMean[SimBetLevel] < CI_Pick[0] || tPickMean[SimBetLevel] > CI_Pick[1])
            //    outFile.WriteLine("FAILED: ({0:n5}, {1:n5}); tMean = {2:n5}", CI_Pick[0], CI_Pick[1], tPickMean[SimBetLevel]);
            //outFile.WriteLine();


            //outFile.WriteLine("Wheel Bonus Details");
            //outFile.WriteLine("Pick Bonus RTP: {0:p5}", TotalPays_PickBonus.Sum() / ((double)NumSims * TotalBet[SimBetLevel]));
            //outFile.WriteLine("Pick Bonus Avg Pay: {0:n5}", TotalPays_PickBonus.Mean() / TotalBet[SimBetLevel]);
            //outFile.WriteLine("Pick Bonus Frequency: {0:n5}", (double)NumSims / TotalPays_PickBonus.Count());
            //outFile.WriteLine("Pick Bonus Max Pay: {0:n0}", TotalPays_PickBonus.Max());
            //if (tPickBonusMean < CI_Pick[0] || tPickBonusMean > CI_Pick[1])
            //    outFile.WriteLine("FAILED: ({0:n5}, {1:n5}); tMean = {2:n5}", CI_Pick[0], CI_Pick[1], tPickBonusMean);
            //outFile.WriteLine();


            //outFile.WriteLine("Credit Award Avg Pay - Low: {0:n5}", TotalPays_CreditLow.Mean() / TotalBet[SimBetLevel]);
            //outFile.WriteLine("Credit Award Avg Pay - Mid: {0:n5}", TotalPays_CreditMid.Mean() / TotalBet[SimBetLevel]);
            //outFile.WriteLine("Credit Award Avg Pay - Hi: {0:n5}", TotalPays_CreditHi.Mean() / TotalBet[SimBetLevel]);
            //outFile.WriteLine();

            baseDistribution.Print(sampleSize, totalWagers);
            freeDistribution.Print(freeSpinsSessions, totalWagers);

        }

        protected virtual void AddReelWiseStats(StreamWriter outFile, bool onTerminal, long sampleSize)
        {
            string scStr = "";
            for (int i = 0; i < reelStats.Count; i++)
            {
                scStr+= reelStats[i].GetScatterDetails(sampleSize)+"\n";   
                outFile.WriteLine("Reel {1} {0:p5}", (reelStats[i].details.wins / totalWagers), reelStats[i].name);
                if (onTerminal)
                    Console.WriteLine("Reel {1} {0:p5}", (reelStats[i].details.wins / totalWagers), reelStats[i].name);
            }
            outFile.WriteLine("{0:s}", scStr);
            if (onTerminal)
                Console.WriteLine("{0:s}", scStr);
        }

        protected void AddHistrogram(StreamWriter outFile, long sampleSize)
        {
            outFile.WriteLine("95% Deviation Table");
            outFile.WriteLine("{0,-20:s}{1,-15:s}{2,-15:s}{3,-15:s}", "Handle Pulls", "Conf Factor", "Lower Bound", "Upper Bound");
            for (int i = 0; i < DeviationTables.GetLength(0); i++)
                outFile.WriteLine("{0,-20:n0}{1,-15:p5}{2,-15:p5}{3,-15:p5}", DeviationTables[i, 0], DeviationTables[i, 1], DeviationTables[i, 2], DeviationTables[i, 3]);

            double[] HitsHistogram_All = TotalPays_All.HitsHistogram();
            double[] PaysHistogram_All = TotalPays_All.PaysHistogram();
            double[] HitsHistogram_BG = TotalPays_BGLines.HitsHistogram();
            double[] PaysHistogram_BG = TotalPays_BGLines.PaysHistogram();
            double[] HitsHistogram_Freespin = TotalPays_Freespin.HitsHistogram();
            double[] PaysHistogram_Freespin = TotalPays_Freespin.PaysHistogram();

            outFile.WriteLine("\nHistogram Data:");
            outFile.WriteLine("{0,-30:s}{1,-30:s}{2,-30:s}{3,-30:s}", "Bins", "Total", "Base Game", "Free Spin Feature");
            outFile.WriteLine("{0,-30:s}{1,-30:s}{2,-30:s}{3,-30:s}", "Bins", "Total", "Base Game", "Free Spin Feature");
            for (int i = 0; i < TotalPays_All.bounds.Count() - 1; i++)
            {
                outFile.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15}{7,-15}", TotalPays_All.bounds[i], TotalPays_All.bounds[i + 1] - 1, HitsHistogram_All[i], PaysHistogram_All[i], HitsHistogram_BG[i], PaysHistogram_BG[i], HitsHistogram_Freespin[i], PaysHistogram_Freespin[i]);
            }
            long lastIndex = TotalPays_All.bounds.Count() - 1;
            outFile.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15}{7,-15}", TotalPays_All.bounds[lastIndex], "Max", HitsHistogram_All[lastIndex], PaysHistogram_All[lastIndex], HitsHistogram_BG[lastIndex], PaysHistogram_BG[lastIndex], HitsHistogram_Freespin[lastIndex], PaysHistogram_Freespin[lastIndex]);
            outFile.WriteLine();
            outFile.Close();
        }
        /*Will add basic game stats in out put file
         */
        protected void AddBasicStats(StreamWriter outFile, long sampleSize)
        {
            outFile.WriteLine("Game Name: {0:s}", dep.GAME_NAME);
            outFile.WriteLine("Theoretical Game RTP: {0:p5}", tGameRTP);//TODO need theoretical Game RTP
            outFile.WriteLine("Number of Simulations: {0:n0}", sampleSize);
            outFile.WriteLine("Number of Ways: {0:n0}", (int)Math.Pow(3, numberOfReels));
            outFile.WriteLine("Total Bet: {0:n0}", totalWagers);
            outFile.WriteLine("Simulated Game Total RTP: {0:p5}", TotalPays_All.Sum() / ((double)sampleSize * bet));
            if (tGameRTP < CI_All[0] || tGameRTP > CI_All[1])
                outFile.WriteLine("FAILED");
            outFile.WriteLine("95% CI: ( {0:p5}, {1:p5} )", CI_All[0], CI_All[1]);
            outFile.WriteLine();

            outFile.WriteLine("MLHF: {0:p5}", TotalPays_All.HitFreq() / (double)sampleSize);
            outFile.WriteLine("Max Liability: {0:n0}", TotalPays_All.Max());
            outFile.WriteLine();

            outFile.WriteLine("90% VI: {0:n5}", StdDev_All * Z_90);
            outFile.WriteLine("95% VI: {0:n5}", StdDev_All * Z_95);
            outFile.WriteLine("99% VI: {0:n5}", StdDev_All * Z_99);
            outFile.WriteLine();

            outFile.WriteLine("Median Play Time: {0:n0}", Statistics.Median(SessionData_Time));
            outFile.WriteLine("Median Session Cost: {0:n0}", Statistics.Median(SessionData_Cost));
            outFile.WriteLine();

            outFile.WriteLine("Base Game -  RTP: {0:p5}", TotalPays_BGLines.Sum() / ((double)sampleSize * bet));
            if (tBaseWaysRTP < CI_BGWays[0] || tBaseWaysRTP > CI_BGWays[1])
                outFile.WriteLine("FAILED: ({0:n5}, {1:n5}); tRTP = {2:n5}", CI_BGWays[0], CI_BGWays[1], tBaseWaysRTP);

            outFile.WriteLine("Max win with min coverage in a spin in BaseGame: {0:n0}", TotalPays_BGLines.Max());
            outFile.WriteLine();
            outFile.WriteLine("Average value of the BaseGame: {0:n5}", TotalPays_BGLines.Mean());// TotalBet[SimBetLevel]);
            outFile.WriteLine();
            outFile.WriteLine("Base Game HF: {0:p5}", TotalPays_BGLines.HitFreq() / (double)sampleSize);
            outFile.WriteLine();

            outFile.WriteLine("Freespin Feature RTP: {0:p5}", TotalPays_Freespin.Sum() / ((double)sampleSize * bet));
            outFile.WriteLine("Freespin Feature Total Avg Pay: {0:n5}", TotalPays_Freespin.Mean() / bet);
            outFile.WriteLine("Freespin Feature Frequency: {0:n5}", (double)sampleSize / TotalPays_Freespin.Count());
            outFile.WriteLine("Freespin Feature Max Pay: {0:n0}", TotalPays_Freespin.Max());
            outFile.WriteLine("Avg Free Spins Per session :{0:n3} ", (totalfsSpins / freeSpinsSessions));
            if (tFreespinMean < CI_Freespin[0] || tFreespinMean > CI_Freespin[1])
                outFile.WriteLine("FAILED: ({0:n5}, {1:n5}); tMean = {2:n5}", CI_Freespin[0], CI_Freespin[1], tFreespinMean);
            outFile.WriteLine();

            outFile.WriteLine("Max win with min coverage in a spin in FreeGame: {0:n0}", TotalPays_FGLines.Max());
            outFile.WriteLine();
        }
        /*
         * Method used to calculate Standard Deviation , confidecnde interval for each feature
         */
        void GetSimStats(long NumSimsRun)
        {
            StdDev_All = TotalPays_All.StandardDeviation() / bet;
            CI_All[0] = (TotalPays_All.Sum() / NumSimsRun / bet) - (Z_95 * StdDev_All / Math.Sqrt(TotalPays_All.Count() - 1));
            CI_All[1] = (TotalPays_All.Sum() / NumSimsRun / bet) + (Z_95 * StdDev_All / Math.Sqrt(TotalPays_All.Count() - 1));
            for (int i = 0; i < HandlePulls.Count(); i++)
            {
                DeviationTables[i, 0] = HandlePulls[i];
                DeviationTables[i, 1] = Z_95 * StdDev_All / Math.Sqrt(HandlePulls[i] - 1);
                DeviationTables[i, 2] = TotalPays_All.Mean() / bet - DeviationTables[i, 1];
                DeviationTables[i, 3] = TotalPays_All.Mean() / bet + DeviationTables[i, 1];
            }

            StdDev_BGWays = TotalPays_BGLines.StandardDeviation() / bet;
            CI_BGWays[0] = (TotalPays_BGLines.Sum() / NumSimsRun / bet) - (Z_95 * StdDev_BGWays / Math.Sqrt(TotalPays_BGLines.Count() - 1));
            CI_BGWays[1] = (TotalPays_BGLines.Sum() / NumSimsRun / bet) + (Z_95 * StdDev_BGWays / Math.Sqrt(TotalPays_BGLines.Count() - 1));

            //StdDev_BGScatter = TotalPays_BGScatter.StandardDeviation() / TotalBet[SimBetLevel];
            //CI_BGScatter[0] = (TotalPays_BGScatter.Sum() / NumSimsRun / TotalBet[SimBetLevel]) - (Z_95 * StdDev_BGScatter / Math.Sqrt(TotalPays_BGScatter.Count() - 1));
            //CI_BGScatter[1] = (TotalPays_BGScatter.Sum() / NumSimsRun / TotalBet[SimBetLevel]) + (Z_95 * StdDev_BGScatter / Math.Sqrt(TotalPays_BGScatter.Count() - 1));

            StdDev_Freespin = TotalPays_Freespin.StandardDeviation() / bet;
            CI_Freespin[0] = (TotalPays_Freespin.Mean() / bet) - (Z_99 * StdDev_Freespin / Math.Sqrt(TotalPays_Freespin.Count() - 1));
            CI_Freespin[1] = (TotalPays_Freespin.Mean() / bet) + (Z_99 * StdDev_Freespin / Math.Sqrt(TotalPays_Freespin.Count() - 1));
        }
        /*
         * Method used to print Id and Pay Mapping
         */
        public virtual void PrintHistrogram(long sampleSize)
        {
            totalPayHits.Print(totalWagers, sampleSize, (StdDev_All * Z_95));
            basePayhits.Print(totalWagers, sampleSize, (StdDev_All * Z_95));
            basePayWoCaphits.Print(totalWagers, sampleSize, (StdDev_All * Z_95));
            freePayhits.Print(freeSpinsSessions * bet, freeSpinsSessions, (StdDev_All * Z_95));
            freePayWoCaphits.Print(freeSpinsSessions * bet, freeSpinsSessions, (StdDev_All * Z_95));
            totalPayWoCapHits.Print(totalWagers, sampleSize, (StdDev_All * Z_95));

            if (dep.CUMULATIVE_BALANCE_FILE_REQUIRED)
                balStats.CloseFile();
        }
        /*
         * Get Symbol based on line and column
         */
        public int GetReelSymbol(int line, int column)
        {
            return GetSymbolFromReel(line, column);
        }
        /*
         * Check symbol is Wild or not with the help of Id
         */
        public bool GetSymbolIsWild(int id)
        {
            return SymbolIsWild(id);
        }

        protected virtual int GetSymbolFromReel(int pos, int reel)
        {
            return screenSymbols[reel][pos];
        }

        protected virtual bool SymbolIsWild(int id)
        {
            return (id == 2);
        }
        /*
         * Method used to initialize the game
         */
        public virtual void InitGame(bool onRandomLog, long sampleSize)
        {
            SessionData_NumRuns = sampleSize;
            randomLogRequired = onRandomLog;
            symbolsNames = dep.symbols;
            slotHeight = dep.REEL_HEIGHT;
            numberOfReels = dep.TOTAL_REELS;
            lines = dep.TOTAL_LINES * (dep.LINE_TYPE == LINES_EVALUATION_TYPE.Both ? 2 : 1);
            bet = dep.BET;
            BankRoll_PlayTime = 50 * bet;
            BankRoll_SessionCost = 100 * bet;
            currentBankRoll_Time = BankRoll_PlayTime;
            currentBankRoll_Cost = BankRoll_SessionCost;
            DeviationTables = new double[HandlePulls.Count(), 4];
            TotalPays_All = new RunningStats(bet, dep);
            TotalPays_BGLines = new RunningStats(bet, dep);
            TotalPays_FGLines = new RunningStats(bet, dep);
            TotalPays_Freespin = new RunningStats(bet, dep);
            NumFreespinsPlayed = new RunningStats(bet, dep);
            totalPayHits = new PayHitsStats("FullGame", dep);
            basePayhits = new PayHitsStats("BG", dep);
            basePayWoCaphits = new PayHitsStats("BG_NoCap", dep);
            freePayhits = new PayHitsStats("FG", dep);
            freePayWoCaphits = new PayHitsStats("FG_NoCap", dep);
            totalPayWoCapHits = new PayHitsStats("FullGame_NoCap", dep);
            baseDistribution = new SymbolsDistributionStats("BG", dep.symbols, dep.MAX_WIN_OAK);
            freeDistribution = new SymbolsDistributionStats("FG", dep.symbols, dep.MAX_WIN_OAK);
            if (dep.CUMULATIVE_BALANCE_FILE_REQUIRED)
            {
                balStats = new CumulativeBalanceStats();
                balStats.Initialization(dep.GAME_NAME);
            }
            Z_90 = normal.InverseCumulativeDistribution(.95);
            Z_95 = normal.InverseCumulativeDistribution(.975);
            Z_99 = normal.InverseCumulativeDistribution(.995);
            waysUtil = new WaysUtil(numberOfReels, slotHeight, this);
            //init screen symbols
            screenSymbols = new List<List<int>>();
            for (int i = 0; i < numberOfReels; i++)
            {
                screenSymbols.Add(new List<int>());
                for (int j = 0; j < slotHeight; j++)
                    screenSymbols[i].Add(0);
            }
            stopOffset = 0;// Mathf.FloorToInt(slotHeight / 2);
        }
        /*
         * This method will be called for each spin either normal, free spin or respin 
         */
        public virtual void CalculateSpinResponse()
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
            ChangeReelSet(0);
            if (randomLogRequired)
                dep.PUSH_REEL_SETS(new WeightLog(currentReelSet, 0));//0 means no weight
            GenerateStopPositions();
            screenSymbols = ComputeScreenSymbols(currentReelSymbols);
            if (randomLogRequired)
                dep.ADD_DETAILS(screenSymbols, IsFreeSpins());
            totalWinWoCap = 0;
            ComputeWins();
            totalWinWoCap = totalWin;
            reelStats[currentReelSet].AddReelData(totalWin);
            int scattersOnScreen = 0;
            for (int i = 0; i < slotHeight; i++)
            {
                for (int j = 0; j < numberOfReels; j++)
                {
                    if (screenSymbols[j][i] == 1)
                        scattersOnScreen++;
                }
            }
            //   ComputeScatterWins(scattersOnScreen);       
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
                TotalPays_BGLines.Push(totalWin, true);
                basePayhits.PushPay(totalWin, 1);
                basePayWoCaphits.PushPay(totalWinWoCap, 1);
            }
            if (scattersOnScreen > 2)
                if (!IsFreeSpins())
                    InitFreeSpins(scattersOnScreen);
                else
                    AwardAdditionalFreeSpins(scattersOnScreen);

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
                    baseWins += totalWin;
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
            if (randomLogRequired)
            {
                dep.PUSH_CURRENT_WIN(totalWin);
                dep.ON_NEW_ROUND(false);
            }
        }
        /*
         * method to convert char in number to run simulation eaisly
         */
        public long Validate(string sampleSizeStringParser)
        {
            long sampleSize = 10000;
            string auxString = sampleSizeStringParser;
            if (sampleSizeStringParser != "")
            {
                long totalMultiplier = 1;
                while (!Char.IsNumber(auxString[auxString.Length - 1]))
                {
                    char aux = auxString[auxString.Length - 1];
                    if (aux == 'k' || aux == 'K') totalMultiplier *= 1000;
                    if (aux == 'm' || aux == 'M') totalMultiplier *= 1000000;
                    if (aux == 'b' || aux == 'B') totalMultiplier *= 1000000000;
                    auxString = auxString.Substring(0, auxString.Length - 1);
                }
                if (long.TryParse(auxString, out sampleSize))
                {
                    sampleSize *= totalMultiplier;
                }
            }
            return sampleSize;
        }
        /*Method will Compute Scatter Wins
         */
        protected virtual double ComputeScatterWins(int scattersOnScreen)
        {
            double tempWins = (scattersOnScreen > 0) ? (payoutData[1][scattersOnScreen - 1] * bet) : 0;
            totalWin += tempWins;
            totalWinWoCap += tempWins;
            return tempWins;
        }

        protected virtual bool IsRespin()
        {
            return currentRespin >= 0;
        }
        /*
         * Method used to update reel set symbipols 
         */
        protected virtual void UpdateReelSymbols(List<List<int>> updatedSymbols)
        {
            currentReelSymbols = new List<List<int>>();
            for (int i = 0; i < updatedSymbols.Count; i++)
                currentReelSymbols.Add(updatedSymbols[i]);
        }


        /*Use this method to change reel set in game
         */
        protected virtual void ChangeReelSet(int reelSetIdx)
        {
            currentReelSet = reelSetIdx;
            UpdateReelSymbols(reelSetsList[reelSetIdx]);
        }
        /*Called this method on end of free spins
         */
        protected virtual void ResetFreeSpins()
        {
            initFS = false;
            currentFreeSpin = -1;
            maxFreeSpins = 0;
            ChangeReelSet(0);
            isBuyFeatureOn = false;
        }
        /*
         * Generate Random Stop poistions on Current Selected Reel set
         */
        protected virtual void GenerateStopPositions()
        {
            string reelsStopPositions = "";
            for (int i = 0; i < numberOfReels; i++)
            {
                stopPositions[i] = (int)lRnd.NextLong(rnd, 0, currentReelSymbols[i].Count, false);//replace tmp[i] with 0
                if (randomLogRequired)
                    dep.PUSH_STOP_POSITIONS(!IsFreeSpins(), stopPositions[i], currentReelSymbols[i].Count);
                reelsStopPositions += stopPositions[i] + ((i < numberOfReels - 1) ? "," : "");
            }
            //stopPositions[0] = 20;
            //stopPositions[1] = 20;
            //stopPositions[2] = 20;
            //stopPositions[3] = 18;
            //stopPositions[4] = 1;
            //reelsStopPositions = "";
            //for (int i = 0; i < numberOfReels; i++)
            //{
            //    reelsStopPositions += stopPositions[i] + ((i < numberOfReels - 1) ? "," : "");

            //}

            //if (isFsDebug)
            //{
            //    stopPositions[0] = 0;
            //    stopPositions[1] = 0;
            //    stopPositions[2] = 0;
            //    isFsDebug = false;
            //}

            //if (isFeatureDebug)
            //{
            //    stopPositions[0] = 10;
            //    stopPositions[1] = 10;
            //    stopPositions[2] = 10;

            //    if (numberOfReels > 3)
            //    {
            //        stopPositions[3] = 10;
            //        stopPositions[4] = 10;
            //    }

            //    isFeatureDebug = false;
            //}

        }

        /*
         * Method use to set window with all symbols
         */
        protected virtual List<List<int>> ComputeScreenSymbols(List<List<int>> reelSymbolsList)
        {
            List<List<int>> computedScreenSymbols = new List<List<int>>();
            for (int i = 0; i < screenSymbols.Count; i++)
            {
                computedScreenSymbols.Add(new List<int>());
                for (int j = 0; j < screenSymbols[i].Count; j++)
                {
                    int currentIdx = ((stopPositions[i] - stopOffset + j) + (reelSymbolsList[i].Count)) % (reelSymbolsList[i].Count);
                    computedScreenSymbols[i].Add(reelSymbolsList[i][currentIdx]);
                }
            }

            return computedScreenSymbols;
        }


        protected virtual void InitRespin()
        {

            currentRespin = 4;

            if (!IsFreeSpins())
                respinSessions++;
            if (IsFreeSpins())
                respinInFSSession++;
        }

        public List<WinLineInfo> ComputeAndReturnLineWins()
        {
            return null;
        }

        protected virtual void DoRespin()
        {
            currentRespin--;
            if (currentRespin == 0)
            {
                return;
            }
        }
        /*
         * Check Cap limit using this method
         */
        protected virtual void CapLimit()
        {
            if (singleSpinWin + totalWin >= (capLimit * bet))
            {
                totalWin = (capLimit * bet) - singleSpinWin;
                if (!isCapHit)
                {
                    capHit++;
                    isCapHit = true;
                }
            }
            if (singleSpinWin >= (capLimit * bet))
            {
                totalWin = 0;
            }

        }
        /*
         * Method used to select index based on Given weight list
         */
        public virtual int GenerateWeightedRandomNumber(List<int> values, List<int> weights, out WeightLog log, int fixedValue = -1)
        {
            long sum = 0;
            int weightSum = 0;
            for (int weightSumIdx = 0; weightSumIdx < weights.Count; weightSumIdx++)
            {
                weightSum += weights[weightSumIdx];
            }
            long r = fixedValue != -1 ? fixedValue : rnd.Next(0, weightSum);
            log.total = weightSum;
            log.picked = r;
            for (int i = 0; i < weights.Count; i++)
            {
                sum += weights[i];
                if (r < sum)
                    return (values != null) ? values[i] : i;
            }
            Console.Write("All weights are 0");
            return -1;

        }

        protected virtual void ResetRespin()
        {
            currentRespin = -1;
        }

        /*
         * Provide Additional Free spins 
         */
        protected virtual void AwardAdditionalFreeSpins(int numberOfScatters)
        {
            maxFreeSpins += 15;
            additionalFS++;
        }

        public virtual bool IsFreeSpins()
        {
            return currentFreeSpin > 0;
        }

        protected virtual bool IsLastFreeSpin()
        {
            return currentFreeSpin > maxFreeSpins;
        }
        /*
         * Methos will be called to start new free spin session
         */
        protected virtual void InitFreeSpins(int numberOfScatters)
        {
            initFS = true;
            currentFreeSpin = 0;
            maxFreeSpins = 1;
            totalFreeSpins = 1;
            freeSpinsCurrentMultiplier = 1;
            freeSpinsTotalMultiplier = 1;
            freeSpinCurrentWin = 0;
            freeSpinTotalWinMultiplied = 0;
            freeSpinsSessions++;
            fsInitWin = totalWin;
            ChangeReelSet(1);//testing
        }

        public virtual List<WinLineInfo> ComputeScreenLineWins()
        {
            return ComputeScreenWins(linesDef);
        }

        public virtual List<WinLineInfo> ComputeScreenWaysWins()
        {
            int[][] lDef = waysUtil.extractWinningWays(0, 3, 1);
            return ComputeScreenWins(lDef);
        }


        /*
         * Method is called to calcualte Screen wins
         */
        protected virtual List<WinLineInfo> ComputeScreenWins(int[][] lDef)
        {
            var betLines = new WinLineInfo[lDef.Length];

            for (int i = 0; i < lDef.Length; i++)
            {
                betLines[i] = new WinLineInfo();
                betLines[i].Id = i + 1;
                betLines[i].Positions = new int[lDef[i].Length];
                betLines[i].containsWild = false;

                for (int j = 0; j < lDef[i].Length; j++)
                {
                    betLines[i].Positions[j] = lDef[i][j];
                }
            }

            //Process active lines
            for (int betLinesIdx = 0; betLinesIdx < betLines.Length; betLinesIdx++)
            {
                //	bool scatterIsWild = XT.GetBool(Vars.ScatterSymbolIsWild);

                //	//Trim the winlines
                int winningsymbol = 2; //we assume wild is the winner
                int actualwinningsymbol = -1; //it's never wild, for PossibleWinComboPerSymbol

                int leadingWilds = 0;
                //we parse the line to find the symbol that generated the win
                for (int i = 0; i < betLines[betLinesIdx].Positions.Length; i++)
                {
                    int pos = betLines[betLinesIdx].Positions[i];
                    int reelIdx = pos % numberOfReels;
                    int reelPosIdx = pos / numberOfReels;
                    int symbol = GetSymbolFromReel(reelPosIdx, reelIdx);

                    if (actualwinningsymbol == -1)
                        actualwinningsymbol = symbol;

                    if (!SymbolIsWild(symbol))
                    {
                        if (((symbol != winningsymbol) && (!SymbolIsWild(winningsymbol))) || (symbol < 2)) //Stop the line at this point
                        {
                            int newLength = i;

                            if (leadingWilds > 0)
                                if (payoutData[2][leadingWilds - 1] > payoutData[winningsymbol][newLength - 1])
                                {
                                    newLength = leadingWilds;
                                    winningsymbol = 2;
                                }

                            int[] newPos = new int[newLength];
                            for (int j = 0; j < newLength; j++)
                                newPos[j] = betLines[betLinesIdx].Positions[j];
                            betLines[betLinesIdx].Positions = newPos;
                        }
                        else
                        {
                            winningsymbol = symbol;
                            actualwinningsymbol = symbol;
                        }
                    }
                    else
                    {
                        if (leadingWilds == i) //only increase if it was increased each loop
                            leadingWilds++;
                        UpdateWindowWildMultiplier();
                    }

                    if (!betLines[betLinesIdx].containsWild)
                        betLines[betLinesIdx].containsWild = SymbolIsWild(symbol);
                }

                betLines[betLinesIdx].dominatingSymbol = winningsymbol;
            }

            List<WinLineInfo> lineWins = new List<WinLineInfo>();
            foreach (WinLineInfo wli in betLines)
            {
                if (wli.Positions.Length >= 2 && payoutData[wli.dominatingSymbol][wli.Positions.Length - 1] > 0)
                {
                    lineWins.Add(wli);
                }
            }
            //  return lineWins;

            List<WinLineInfo> winLines = lineWins;
            // Calculation for High Pay SYmbols
            // /*
            betLines = new WinLineInfo[lDef.Length];
            for (int i = 0; i < lDef.Length; i++)
            {
                betLines[i] = new WinLineInfo();
                betLines[i].Id = i + 1;
                betLines[i].Positions = new int[lDef[i].Length];
                betLines[i].containsWild = false;
                for (int j = 0; j < lDef[i].Length; j++)
                {
                    betLines[i].Positions[j] = lDef[i][j];
                }
            }
            for (int betLinesIdx = 0; betLinesIdx < betLines.Length; betLinesIdx++)
            {
                betLines[betLinesIdx].dominatingSymbol = 2; // AH (anyhigh symbol Id)
                int newLength = 0;
                int leadingWild = 0;
                for (int i = 0; i < betLines[betLinesIdx].Positions.Length; i++)
                {
                    int pos = betLines[betLinesIdx].Positions[i];
                    int reelIdx = pos % numberOfReels;
                    int reelPosIdx = pos / numberOfReels;
                    int symbol = GetSymbolFromReel(reelPosIdx, reelIdx);
                    if (leadingWild == i && SymbolIsWild(symbol))
                    {
                        leadingWild++;
                    }
                    else
                    {
                        break;
                    }
                }
                if (leadingWild >= 3)
                {
                    newLength = leadingWild;
                }
                else
                {
                    newLength = 1;
                }
                int[] newPos = new int[newLength];
                for (int j = 0; j < newLength; j++)
                    newPos[j] = betLines[betLinesIdx].Positions[j];
                betLines[betLinesIdx].Positions = newPos;
            }

            List<WinLineInfo> removedWinLines = new List<WinLineInfo>();

            // Remove extra line and include only Highest pay Line
            for (int i = 0; i < betLines.Length; i++)
            {
                if (betLines[i].Positions.Length > 2 && SymbolIsWild(betLines[i].dominatingSymbol))
                {
                    foreach (WinLineInfo wli in winLines)
                    {
                        if (wli.Id == betLines[i].Id)
                        {
                            if (payoutData[betLines[i].dominatingSymbol][betLines[i].Positions.Length - 1] > payoutData[wli.dominatingSymbol][wli.Positions.Length - 1])
                            {
                                removedWinLines.Add(wli);
                                // duplicate++;
                            }
                            else // if less than
                                betLines[i].Positions = new int[1];
                            break;
                        }
                    }
                }
            }
            if (removedWinLines.Count > 0)
            {
                foreach (WinLineInfo wli in removedWinLines)
                {
                    // duplicateRemove++;
                    winLines.Remove(wli);
                }
            }
            for (int i = 0; i < betLines.Length; i++)
            {
                if ((betLines[i].Positions.Length > 2 && betLines[i].dominatingSymbol == 2) && payoutData[betLines[i].dominatingSymbol][betLines[i].Positions.Length - 1] > 0)
                {
                    winLines.Add(betLines[i]);
                }
            }

            return winLines;
        }

        protected List<List<int>> CopySymbols(List<List<int>> symbols)
        {
            List<List<int>> copy = new List<List<int>>();

            for (int reel = 0; reel < symbols.Count; reel++)
            {
                copy.Add(new List<int>());
                for (int line = 0; line < symbols[reel].Count; line++)
                {
                    copy[reel].Add(symbols[reel][line]);
                }
            }

            return copy;
        }

        protected virtual void ComputeWins()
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

        public virtual List<WinLineInfo> ComputeScreenClusterWins()
        {
            return null;
        }

        public virtual List<WinLineInfo> ComputeAnyWaysWins(int tumble = 0)
        {
            List<WinLineInfo> betLines = new List<WinLineInfo>();
            List<List<int>> winningPositions = new List<List<int>>();
            for (int i = 0; i < (dep.symbols.Length - 3); i++)
            {
                betLines.Add(new WinLineInfo());
                betLines[i].Id = i + 1;
                betLines[i].containsWild = false;
                betLines[i].dominatingSymbol = i + 3;
                winningPositions.Add(new List<int>());
            }

            for (int i = 0; i < (slotHeight * numberOfReels); i++)
            {
                int pos = i;
                int reelIdx = pos % numberOfReels;
                int reelPosIdx = pos / numberOfReels;
                int symbol = GetSymbolFromReel(reelPosIdx, reelIdx);
                if (symbol >= 3)
                    winningPositions[symbol - 3].Add(pos);
            }

            for (int i = 0; i < (dep.symbols.Length - 3); i++)
                betLines[i].Positions = winningPositions[i].ToArray();
            List<WinLineInfo> lineWins = new List<WinLineInfo>();
            foreach (WinLineInfo wli in betLines)
            {
                if (wli.Positions.Length >= dep.ANYWAYS_MIN_SYMBOLSTOWIN && payoutDataHelper.GetPay(wli.dominatingSymbol, wli.Positions.Length, 1) > 0)
                {
                    lineWins.Add(wli);
                }
            }

            return lineWins;
        }

        protected virtual void UpdateWindowWildMultiplier()
        {
            windowWiseWildMultiplier = 1;// TODO Write logic for wild multipliers whether they need to be added or multiplied also how we get their value i.e. like random or weighted
        }
        /// <summary>
        /// This mrhod is used to provide line wise multiplier
        /// </summary>
        /// <param name="detail"></param>
        /// <returns></returns>
        protected virtual double ApplyLineOrWaysWiseWildMultiplier(WinLineInfo detail)
        {
            //if (detail.containsWild)
            //{
            //    int multipier = 0;
            //    for (int i = 0; i < detail.Positions.Length; i++)
            //    {
            //        int reelIdx = detail.Positions[i] % numberOfReels;
            //        int reelPosIdx = detail.Positions[i] / numberOfReels;
            //        int symbol = GetSymbolFromReel(reelPosIdx, reelIdx);
            //        multipier += (symbol == 2) ? rnd.Next(2, 6) : 0;
            //    }
            //    return multipier;
            //}
            return 1;
        }
    }
}
