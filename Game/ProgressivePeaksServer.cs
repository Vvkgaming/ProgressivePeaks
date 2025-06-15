
using System;
using System.Collections.Generic;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;

namespace MathSim23
{
    public class ProgressivePeaksServer : TumblingScatterPayServer
    {
        private ProgressivePeaksServerDI dep;
        private List<List<int>> buyData = new List<List<int>>();
        private List<int> buyWeights = new List<int>();
        public ProgressivePeaksServer(ProgressivePeaksServerDI dep) : base(dep)
        {
            this.dep = dep;
            fsThreshold = new List<double>() { };// 10, 140
        }

        protected override void InitializeTumbler()
        {
            tumbler = new PP_Tumbler(this.numberOfReels, this.slotHeight, this.EMPTY_ID, new List<string>(), this, this.dep);
        }

        public override void ParseXLSX()
        {
            base.ParseXLSX();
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

            xlApp.Calculation = Excel.XlCalculation.xlCalculationManual;
            xlFile.Activate();
            Excel.Range range;
            object[,] values;
            range = xlApp.get_Range("MultiplierWeights_BG");
            values = (object[,])range.Value2;
            for (int i = 0; i < values.GetLength(1); i++)
            {
                multiplierWeightsBG.Add(new List<int>());
                for (int j = 0; j < values.GetLength(0); j++)
                {
                    multiplierWeightsBG[i].Add(Convert.ToInt32(values[j + 1, i + 1]));
                }
            }

            range = xlApp.get_Range("MultiplierWeights_FG");
            values = (object[,])range.Value2;
            for (int i = 0; i < values.GetLength(1); i++)
            {
                multiplierWeightsFG.Add(new List<int>());
                for (int j = 0; j < values.GetLength(0); j++)
                {
                    multiplierWeightsFG[i].Add(Convert.ToInt32(values[j + 1, i + 1]));
                }
            }

            range = xlApp.get_Range("BuyWeights");
            values = (object[,])range.Value2;
            for (int i = 0; i < values.GetLength(0); i++)
            {
                buyWeights.Add(Convert.ToInt32(values[i + 1, 1]));
            }


            range = xlApp.get_Range("BuyPatterns");
            values = (object[,])range.Value2;
            int vertical = values.GetLength(0);
            int horizontal = values.GetLength(1);
            for (int i = 0; i < vertical; i++)
            {
                buyData.Add(new List<int>());
                for (int j = 0; j < horizontal; j++)
                    buyData[buyData.Count - 1].Add(Convert.ToInt32(values[i + 1, j + 1]));
            }
        }

        public override void DebugLogSheet(long sampleSize, string diffs)
        {
            base.DebugLogSheet(sampleSize, diffs);
            StreamWriter outFile = new StreamWriter(dep.TXTFILE + dep.GAME_NAME + ".txt");
            AddBasicStats(outFile, sampleSize);
            outFile.WriteLine();
            DebugAndWriteStats("Retrigger Odds " + (totalfsSpins / additionalFS), outFile);
            AddReelWiseStats(outFile, true, sampleSize);
            outFile.WriteLine();
            DebugAndWriteStats("Avg. Tumbling in BG " + (baseTumblingCount / baseTumblingTriggerCount).ToString("0.00"), outFile);
            DebugAndWriteStats("Multiplier Odds in BG " + (sampleSize / mulBgHit).ToString("0.00"), outFile);
            outFile.WriteLine();
            outFile.WriteLine();
            DebugAndWriteStats("Avg. Tumbling in FG " + (freeTumblingCount / freeTumblingTriggerCount).ToString("0.00"), outFile);
            DebugAndWriteStats("Multiplier Odds in FG " + (totalfsSpins / mulFgHit).ToString("0.00"), outFile);
            PrintCapLimits(outFile, sampleSize);
            outFile.WriteLine();
            AddHistrogram(outFile, sampleSize);
        }

        private void DebugAndWriteStats(string msg, StreamWriter outFile)
        {
            outFile.WriteLine(msg);
            Console.WriteLine(msg);
        }

        public override void InitGame(bool onRandomLog, long sampleSize)
        {
            base.InitGame(onRandomLog, sampleSize);
            tumbler = new PP_Tumbler(this.numberOfReels, this.slotHeight, this.EMPTY_ID, new List<string>(), this, dep);
            payoutDataHelper = new PayoutDataHelper(payoutData);
        }

        public override List<WinLineInfo> ComputeAnyWaysWins(int unBlockedReels = 0)
        {
            //TODO need to manage this for blocking and unblcking effect
            int unBlockedReel = unBlockedReels;//starting from  
            int totalPayableSymbols = 9;//Except Wild and Scatter
            List<WinLineInfo> betLines = new List<WinLineInfo>();
            List<List<int>> winningPositions = new List<List<int>>();
            for (int i = 0; i < totalPayableSymbols; i++)
            {
                betLines.Add(new WinLineInfo());
                betLines[i].Id = i + 1;
                betLines[i].containsWild = false;
                betLines[i].dominatingSymbol = i + 3;
                winningPositions.Add(new List<int>());
            }

            for (int i = 0; i < (this.slotHeight * this.numberOfReels); i++)
            {
                int pos = i;
                int reelIdx = pos % numberOfReels;
                int reelPosIdx = pos / numberOfReels;
                int symbol = GetSymbolFromReel(reelPosIdx, reelIdx);
                if (symbol >= 3 && symbol < 12 && (reelPosIdx >= 1 || (reelPosIdx == 0 && reelIdx < unBlockedReel)))
                    winningPositions[symbol - 3].Add(pos);
            }

            for (int i = 0; i < totalPayableSymbols; i++)
                betLines[i].Positions = winningPositions[i].ToArray();
            List<WinLineInfo> lineWins = new List<WinLineInfo>();
            foreach (WinLineInfo wli in betLines)
            {
                double temp = payoutDataHelper.GetPay(wli.dominatingSymbol, wli.Positions.Length, 1);
                if (wli.Positions.Length >= 8 && temp > 0)
                {
                    wli.win = temp;
                    if (!IsFreeSpins())
                    {
                        baseDistribution.PushData(wli.dominatingSymbol, Math.Min(11, (wli.Positions.Length - 1)), wli.win);
                    }
                    else
                    {
                        freeDistribution.PushData(wli.dominatingSymbol, Math.Min(11, (wli.Positions.Length - 1)), wli.win);
                    }
                    lineWins.Add(wli);
                }
            }

            return lineWins;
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
            //isFsMultLimitReached = globalMultiplier >= 15;
            if (isBonusBoostOn)
            {
                isBonusBoostOn = false;
                ChangeReelSet(4);
                GenerateStopPositions();
                screenSymbols = ComputeScreenSymbols(currentReelSymbols);
                List<int> fgPattern = buyData[GenerateWeightedRandomNumber(null, buyWeights, out log)];
                for (int i = 0; i < numberOfReels; i++)
                {
                    if (fgPattern[i] == 1)
                    {
                        int rndHgt = rnd.Next(1, slotHeight);
                        screenSymbols[i][rndHgt] = 1;
                    }
                }
            }
            else
            {
                if (!IsFreeSpins())
                {
                    ChangeReelSet(GenerateWeightedRandomNumber(null, baseReelSelectionWeights, out log));
                    if (randomLogRequired)
                        dep.PUSH_REEL_SETS(log);
                }
                else
                {
                    ChangeReelSet(isBuyFeatureOn ? 5 : 3);
                }
                GenerateStopPositions();
                screenSymbols = ComputeScreenSymbols(currentReelSymbols);
            }

            //if (randomLogRequired)
            //    dep.PUSH_REEL_SETS(log);
            tumbles = tumbler.Do(true, reelSetsList[currentReelSet], IsFreeSpins(), 1);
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
            totalWin = tumbler.GetWins(tumbles);
            totalWinWoCap = totalWin;
            int scattersOnScreen = tumbler.totalScatterCount;
            //if (!IsFreeSpins())
            //    scattersOnScreen = GenerateWeightedRandomNumber(null, new List<int>() { 783, 150, 67 }, out log) + 4;
            reelStats[currentReelSet].AddReelData(totalWin, scattersOnScreen);
            double scWin = ComputeScatterWins(scattersOnScreen > 6 ? 6 : scattersOnScreen);
            if (scWin > 0)
            {
                if (!IsFreeSpins())
                {
                    baseDistribution.PushData(1, Math.Min(scattersOnScreen - 1,6), scWin);
                }
                else
                {
                    freeDistribution.PushData(1, Math.Min(scattersOnScreen - 1, 6), scWin);
                }
            }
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
            if (scattersOnScreen > 2)
            {
                if (!IsFreeSpins() && scattersOnScreen > 3)
                {
                    InitFreeSpins(scattersOnScreen);
                    singleFSWins += scWin;
                    singleFSWinsWoCap += scWin;
                }
                else if (IsFreeSpins())
                    AwardAdditionalFreeSpins(scattersOnScreen);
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
            maxFreeSpins += 5;
            additionalFS++;
        }

        public override void PrintPartialRTP(long roundNo, long sampleSize)
        {
            Console.WriteLine("{0} of 10: {1:p5}  {2:p5} {3:n5} {4:n0}", roundNo / (sampleSize / 10), TotalPays_All.Mean() / (bet), TotalPays_BGLines.Mean() / (bet), TotalPays_Freespin.Mean() / (bet), capHit);
        }

        protected override void InitFreeSpins(int numberOfScatters)
        {
            initFS = true;
            currentFreeSpin = 0;
            maxFreeSpins = 10 + (numberOfScatters - 4) * 2;
            freeSpinsCurrentMultiplier = 1;
            freeSpinsTotalMultiplier = 1;
            freeSpinCurrentWin = 0;
            freeSpinTotalWinMultiplied = 0;
            globalMultiplier = 0;
            freeSpinsSessions++;
            fsInitWin = totalWin;
        }

    }
}
