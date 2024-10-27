

using System;
using System.Collections.Generic;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;

namespace MathSim23
{
    public class ProgressivePeaksServer : TumblingScatterServer
    {
        private ProgressivePeaksServerDI dep;
        private List<int> bgSelectionWeights = new List<int>();
        public ProgressivePeaksServer(ProgressivePeaksServerDI dep) : base(dep)
        {
            this.dep = dep;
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

            range = xlApp.get_Range("BG_Reel_Selection");
            values = (object[,])range.Value2;
            for (int i = 0; i < values.GetLength(0); i++)
            {
                bgSelectionWeights.Add(Convert.ToInt32(values[i + 1, 1]));
            }
            range = xlApp.get_Range("MultiplierValues");
            values = (object[,])range.Value2;
            for (int i = 0; i < values.GetLength(0); i++)
            {
                multiplierValues.Add(Convert.ToInt32(values[i + 1, 1]));
            }
            range = xlApp.get_Range("MultiplierActivationWeights");
            values = (object[,])range.Value2;
            int hLength = values.GetLength(1);
            int VLength = values.GetLength(0);
            for (int i = 0; i < hLength; i++)
            {
                reelWiseMulActiveWeights.Add(new List<int>());
                for (int j = 0; j < VLength; j++)
                {
                    reelWiseMulActiveWeights[i].Add(Convert.ToInt32(values[j + 1, i + 1]));
                }
            }
            range = xlApp.get_Range("BG_MultiplierWeights");
            values = (object[,])range.Value2;
            hLength = values.GetLength(1);
            VLength = values.GetLength(0);
            for (int i = 0; i < hLength; i++)
            {
                bgFGMulWeights.Add(new List<int>());
                for (int j = 0; j < VLength; j++)
                {
                    bgFGMulWeights[i].Add(Convert.ToInt32(values[j + 1, i + 1]));
                }
            }
            range = xlApp.get_Range("FG_MultiplierWeights");
            hLength = values.GetLength(1);
            VLength = values.GetLength(0);
            int offset = bgFGMulWeights.Count;
            for (int i = 0; i < hLength; i++)
            {
                bgFGMulWeights.Add(new List<int>());
                for (int j = 0; j < VLength; j++)
                {
                    bgFGMulWeights[i + offset].Add(Convert.ToInt32(values[j + 1, i + 1]));
                }
            }

        }

        public override List<WinLineInfo> ComputeAnyWaysWins()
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
            ChangeReelSet(GenerateWeightedRandomNumber(null, bgSelectionWeights, out log));
            if (randomLogRequired)
                dep.PUSH_REEL_SETS(new WeightLog(currentReelSet, 0));//0 means no weight
            GenerateStopPositions();
            screenSymbols = ComputeScreenSymbols(currentReelSymbols);
            if (randomLogRequired)
                dep.ADD_DETAILS(screenSymbols, IsFreeSpins());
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
            reelStats[currentReelSet].AddReelData(totalWin);
            int scattersOnScreen = tumbler.totalScatterCount;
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
            //if (scattersOnScreen > 2)
            //    if (!IsFreeSpins())
            //        InitFreeSpins(scattersOnScreen);
            //    else
            //        AwardAdditionalFreeSpins(scattersOnScreen);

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
    }
}
