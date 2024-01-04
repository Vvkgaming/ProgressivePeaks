

using System.Collections.Generic;
using System;
using Excel = Microsoft.Office.Interop.Excel;

namespace MathSim23
{
   
    public class SplittingSymbolsServer : CustomServer
    {
        protected class SplitWinLineInfo : WinLineInfo
        {
            /*zero means single 1 means two symbols at one place*/
            public int[] splitSymbolsLevel;
            public int splitCount;
        }
        private CustomServerDI dep;
        protected List<List<List<int>>> splitIndexesReelSets = null;
        protected List<List<int>> currentSplitIndexes = null;
        protected List<List<int>> currentSplitValues = new List<List<int>>();
        public SplittingSymbolsServer(CustomServerDI dep) : base(dep)
        {
            this.dep = dep;
        }

        protected override void ParseReelSets(Excel.Application xlApp)
        {
            Excel.Range range;
            object[,] values;
            //Parsing Reel Set here all
            for (int p = 0; p < dep.REELSETS_POSTFIX.Length; p++)
            {
                reelSetsList.Add(new List<List<int>>());
                splitIndexesReelSets.Add(new List<List<int>>());
                reelStats.Add(new ReelWiseStats(dep.REELSETS_POSTFIX[p]));
                for (int i = 0; i < numberOfReels; i++)
                {
                    reelSetsList[p].Add(new List<int>());
                    splitIndexesReelSets[p].Add(new List<int>());
                    range = xlApp.get_Range("Reel" + (i + 1) + "_" + dep.REELSETS_POSTFIX[p]);
                    values = (object[,])range.Value2;
                    for (int j = 0; j < values.GetLength(0); j++)
                    {
                        string symbolTemp = (string)values[(1 + j), 1];
                        if (symbolTemp == "FG")
                        {
                            reelSetsList[p][i].Add(Array.IndexOf(symbolsNames, symbolTemp));
                            splitIndexesReelSets[p][i].Add(0);
                        }
                        else
                        {
                            reelSetsList[p][i].Add(Array.IndexOf(symbolsNames, symbolTemp.Substring(0, symbolTemp.Length - 1).ToString()));
                            splitIndexesReelSets[p][i].Add(int.Parse(symbolTemp[symbolTemp.Length - 1].ToString()));
                        }
                    }
                }
            }
            UpdateReelSymbols(reelSetsList[currentReelSet]);
            UpdateSplitIndexes(splitIndexesReelSets[currentReelSet]);
        }

        protected virtual void UpdateSplitIndexes(List<List<int>> updatedSymbols)
        {
            currentSplitIndexes = new List<List<int>>();
            for (int i = 0; i < updatedSymbols.Count; i++)
                currentSplitIndexes.Add(updatedSymbols[i]);
        }

        protected override void ChangeReelSet(int reelSetIdx)
        {
            base.ChangeReelSet(reelSetIdx);
            UpdateSplitIndexes(splitIndexesReelSets[reelSetIdx]);
        }


        public override void ParseXLSX()
        {
            base.ParseXLSX();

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
                    dep.ON_NEW_SESSION();
            }
            WeightLog log;
            ChangeReelSet(0);
            if (randomLogRequired)
                dep.PUSH_REEL_SETS(new WeightLog(currentReelSet, 0));
            GenerateStopPositions();
            screenSymbols = ComputeScreenSymbols(currentReelSymbols);
            currentSplitValues = ComputeScreenSplitIndexes(currentSplitIndexes);
            if (randomLogRequired)
                dep.ADD_DETAILS(screenSymbols, IsFreeSpins());
            totalWinWoCap = 0;

            ComputeWins();
            totalWinWoCap = totalWin;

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
            if (isCapHit)
            {
                //If cap hit then it is not required to run free game further so stop free game
                currentFreeSpin = maxFreeSpins;
            }

            if (IsFreeSpins())
            {
                singleFSWins += totalWin;
                singleFSWinsWoCap += totalWinWoCap;
            }
            reelStats[currentReelSet].AddReelData(totalWin);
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
                    freeSpinTotalWin += totalWin;
                    freeSpinCurrentWinMultiplied += totalWin;
                    totalFsWins += totalWin;
                    TotalPays_FGLines.Push(totalWin, true);
                }

                if (IsLastFreeSpin())
                {
                    TotalPays_Freespin.Push(freeSpinTotalWin, true);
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

        protected virtual List<List<int>> ComputeScreenSplitIndexes(List<List<int>> reelSymbolsList)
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


        protected virtual List<SplitWinLineInfo> ComputeSplitScreenWins(int[][] lDef)
        {
            var betLines = new SplitWinLineInfo[lDef.Length];

            for (int i = 0; i < lDef.Length; i++)
            {
                betLines[i] = new SplitWinLineInfo();
                betLines[i].Id = i + 1;
                betLines[i].splitCount = 0;
                betLines[i].Positions = new int[lDef[i].Length];
                betLines[i].splitSymbolsLevel = new int[lDef[i].Length];
                betLines[i].containsWild = false;

                for (int j = 0; j < lDef[i].Length; j++)
                {
                    betLines[i].Positions[j] = lDef[i][j];
                    betLines[i].splitSymbolsLevel[j] = 0;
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
                    betLines[betLinesIdx].splitSymbolsLevel[i] = currentSplitValues[reelIdx][reelPosIdx];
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
                            int[] newSplits = new int[newLength];
                            for (int j = 0; j < newLength; j++)
                            {
                                newPos[j] = betLines[betLinesIdx].Positions[j];
                                newSplits[j] = betLines[betLinesIdx].splitSymbolsLevel[j];
                            }
                            betLines[betLinesIdx].Positions = newPos;
                            betLines[betLinesIdx].splitSymbolsLevel = newSplits;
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
                //TODO splitting symbols code in case of comment split symbols mechanics will be removed.
                for (int i = 0; i < betLines[betLinesIdx].splitSymbolsLevel.Length; i++)
                    betLines[betLinesIdx].splitCount += betLines[betLinesIdx].splitSymbolsLevel[i] > 1 ? 1 : 0;

            }

            List<SplitWinLineInfo> lineWins = new List<SplitWinLineInfo>();
            foreach (SplitWinLineInfo wli in betLines)
            {
                if (wli.Positions.Length >= 2 && payoutData[wli.dominatingSymbol][wli.Positions.Length - 1 + wli.splitCount] > 0)
                {
                    lineWins.Add(wli);
                }
            }
            //  return lineWins;

            List<SplitWinLineInfo> winLines = lineWins;
            // Calculation for High Pay SYmbols
            // /*
            betLines = new SplitWinLineInfo[lDef.Length];
            for (int i = 0; i < lDef.Length; i++)
            {
                betLines[i] = new SplitWinLineInfo();
                betLines[i].Id = i + 1;
                betLines[i].Positions = new int[lDef[i].Length];
                betLines[i].splitSymbolsLevel = new int[lDef[i].Length];
                betLines[i].containsWild = false;

                for (int j = 0; j < lDef[i].Length; j++)
                {
                    betLines[i].Positions[j] = lDef[i][j];
                    betLines[i].splitSymbolsLevel[j] = 0;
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
                    betLines[betLinesIdx].splitSymbolsLevel[i] = currentSplitValues[reelIdx][reelPosIdx];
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
                int[] newSplits = new int[newLength];
                for (int j = 0; j < newLength; j++)
                {
                    newPos[j] = betLines[betLinesIdx].Positions[j];
                    betLines[betLinesIdx].splitCount += betLines[betLinesIdx].splitSymbolsLevel[j] > 1 ? 1 : 0;
                    newSplits[j] = betLines[betLinesIdx].splitSymbolsLevel[j];
                }
                betLines[betLinesIdx].Positions = newPos;
                betLines[betLinesIdx].splitSymbolsLevel = newSplits;
            }

            List<SplitWinLineInfo> removedWinLines = new List<SplitWinLineInfo>();

            // Remove extra line and include only Highest pay Line
            for (int i = 0; i < betLines.Length; i++)
            {
                if ((betLines[i].Positions.Length + betLines[i].splitCount) > 2 && SymbolIsWild(betLines[i].dominatingSymbol))
                {
                    foreach (SplitWinLineInfo wli in winLines)
                    {
                        if (wli.Id == betLines[i].Id)
                        {
                            if (payoutData[betLines[i].dominatingSymbol][betLines[i].Positions.Length - 1 + betLines[i].splitCount] > payoutData[wli.dominatingSymbol][wli.Positions.Length - 1 + wli.splitCount])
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
                foreach (SplitWinLineInfo wli in removedWinLines)
                {
                    // duplicateRemove++;
                    winLines.Remove(wli);
                }
            }
            for (int i = 0; i < betLines.Length; i++)
            {
                if (((betLines[i].Positions.Length + betLines[i].splitCount) > 2 && betLines[i].dominatingSymbol == 2) && payoutData[betLines[i].dominatingSymbol][betLines[i].Positions.Length - 1 + betLines[i].splitCount] > 0)
                {
                    winLines.Add(betLines[i]);
                }
            }

            return winLines;
        }

        protected virtual List<SplitWinLineInfo> ComputeSplitScreenLineWins()
        {
            return ComputeSplitScreenWins(linesDef);
        }

        protected override void ComputeWins()
        {
            windowWiseWildMultiplier = 1;
            List<int> winSplitPosition = new List<int>();
            List<SplitWinLineInfo> screenWinList = ComputeSplitScreenLineWins();
            totalWin = 0;
            for (int screenWinIdx = 0; screenWinIdx < screenWinList.Count; screenWinIdx++)
            {
                double lineWin = payoutData[screenWinList[screenWinIdx].dominatingSymbol][screenWinList[screenWinIdx].Positions.Length - 1 + screenWinList[screenWinIdx].splitCount];// 
                for (int p = 0; p < screenWinList[screenWinIdx].Positions.Length; p++)
                {
                    //TODO Add logic for it
                    int pos = screenWinList[screenWinIdx].Positions[p];
                    int reelIdx = pos % numberOfReels;
                    int reelPosIdx = pos / numberOfReels;
                    if (currentSplitValues[reelIdx][reelPosIdx] > 1 && !winSplitPosition.Contains(pos))
                    {
                        winSplitPosition.Add(pos);
                    }
                }
                lineWin *= ApplyLineOrWaysWiseWildMultiplier(screenWinList[screenWinIdx]);//TODO for lineorWayWise Multiplier update logic in method
                totalWin += lineWin;
                if (!IsFreeSpins())
                {
                    baseDistribution.PushData(screenWinList[screenWinIdx].dominatingSymbol, (screenWinList[screenWinIdx].Positions.Length - 1 + screenWinList[screenWinIdx].splitCount), lineWin);
                }
                else
                {
                    freeDistribution.PushData(screenWinList[screenWinIdx].dominatingSymbol, (screenWinList[screenWinIdx].Positions.Length - 1 + screenWinList[screenWinIdx].splitCount), lineWin);
                }
            }


            totalWin *= windowWiseWildMultiplier;
        }
    }
}
