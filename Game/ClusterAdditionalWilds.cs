

using System.Collections.Generic;

namespace MathSim23
{
    public class ClusterAdditionalWilds : TumblingClusterServer
    {
        private ClusterAdditionalWildsDI dep;
        public ClusterAdditionalWilds(ClusterAdditionalWildsDI dep) : base(dep)
        {
            this.dep = dep;
        }

        protected override void InitializeTumbler()
        {
            tumbler = new CAW_Tumbler(this.numberOfReels, this.slotHeight, this.EMPTY_ID, new List<string>(), this,this.dep);
        }

        protected override void GenerateStopPositions()
        {

            //TODO Testing going on 
            stopPositions[0] = 288;
            stopPositions[1] = 70;
            stopPositions[2] = 62;
            stopPositions[3] = 23;
            stopPositions[4] = 414;
            stopPositions[5] = 368;
            for (int i = 0; i < numberOfReels; i++)
            {
                if (randomLogRequired)
                    dep.PUSH_STOP_POSITIONS(!IsFreeSpins(), stopPositions[i], currentReelSymbols[i].Count);
            }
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
            ChangeReelSet(0);
            if (randomLogRequired)
                dep.PUSH_REEL_SETS(new WeightLog(currentReelSet, 0));//0 means no weight
            GenerateStopPositions();
            screenSymbols = ComputeScreenSymbols(currentReelSymbols);
            //if (randomLogRequired)
            //    dep.ADD_DETAILS(screenSymbols, IsFreeSpins());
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
            int scattersOnScreen = 0;
            //for (int i = 0; i < slotHeight; i++)
            //{
            //    for (int j = 0; j < numberOfReels; j++)
            //    {
            //        if (screenSymbols[j][i] == 1)
            //            scattersOnScreen++;
            //    }
            //}
            //TODO total scatters during spin need to calculate in Tumbler
            //ComputeScatterWins(scattersOnScreen);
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
            //if (randomLogRequired)
            //{
            //    dep.PUSH_CURRENT_WIN(totalWin);
            //    dep.ON_NEW_ROUND();
            //}

        }
    }
}
