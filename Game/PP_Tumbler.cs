

using System;
using System.Collections.Generic;

namespace MathSim23
{
    public class PP_Tumbler : Tumbler
    {
        private List<int> unlockingThreshold = new List<int>() { 1, 4, 10, 19, 31, 46 };
        private int unlockReels = 0;
        private List<List<int>> multipliers = new List<List<int>>();
        public PP_Tumbler(int numberOfReels, int slotHeight, int emptyId, List<string> symbolsNames, CustomServer server, CustomServerDI dep) : base(numberOfReels, slotHeight, emptyId, symbolsNames, server, dep)
        {
            for (int reel = 0; reel < numberOfReels; reel++)
            {
                multipliers.Add(new List<int>());
                for (int line = 0; line < slotHeight; line++)
                {
                    multipliers[reel].Add(0);
                }
            }
        }

        public override List<TumbleInfo> Do(bool simulationMode, List<List<int>> reelSet, bool isFreeSpins, int gameType)
        {
            List<TumbleInfo> tumbles = new List<TumbleInfo>();
            int[] tumblesIndex = new int[server.stopPositions.Length];
            for (int i = 0; i < tumblesIndex.Length; i++)
            {
                tumblesIndex[i] = server.stopPositions[i] - server.stopOffset;
            }
            WeightLog log;
            //Reseting Multipliers before eachspin
            for (int reel = 0; reel < numberOfReels; reel++)
            {
                for (int line = 0; line < slotHeight; line++)
                {
                    if (server.screenSymbols[reel][line] == 12)
                    {
                        if (isFreeSpins)
                        {
                            multipliers[reel][line] = server.GenerateWeightedRandomNumber(server.multiplierWeightsFG[0], server.multiplierWeightsFG[server.isBuyFeatureOn ? 2 : 1], out log);
                        }
                        else
                            multipliers[reel][line] = server.GenerateWeightedRandomNumber(server.multiplierWeightsBG[0], server.multiplierWeightsBG[1], out log);
                        if (server.randomLogRequired)
                            dep.ON_MULTIPIER_ADDITION(log);
                    }
                    else
                        multipliers[reel][line] = 0;
                }
            }

            if (!isFreeSpins)
            {
                server.globalMultiplier = 0;
                unlockReels = 0;
            }
            bool tumble = true;
            TumbleInfo tumbleInfo = null;

            PrintScreen("LANDED:", server.screenSymbols, simulationMode);
            totalScatterCount = 0;
            double totalTumbleWin = 0;
            int tumbleNo = 0;
            while (tumble)
            {
                if (server.randomLogRequired)
                {
                    if (tumbleNo > 0)
                        dep.CHECKTUMLBE();
                    dep.ADD_DETAILS(server.screenSymbols, server.IsFreeSpins());
                }
                //Use for AnyWayPays Tumbling
                unlockReels = GetMaxUnlockIndex(tumbleNo);
                List<WinLineInfo> lines = server.ComputeAnyWaysWins(unlockReels);
                server.screenSymbols = RemoveWinningSymbols(server.screenSymbols, lines);//TODO need to add extra tmubles for unlocking
                tumbleInfo = Tumble(simulationMode, reelSet, isFreeSpins, gameType);
                tumbleInfo.lines = lines;
                for (int w = 0; w < lines.Count; w++)
                {
                    tumbleInfo.wins += lines[w].win;
                    totalTumbleWin += lines[w].win;
                }
                server.screenSymbols = Copysymbols(tumbleInfo.merged);
                tumble = tumbleInfo.wins > 0;
                tumbleNo++;
                if (tumble)
                {
                    tumbles.Add(tumbleInfo);
                }

                if (server.randomLogRequired)
                {
                    dep.PUSH_CURRENT_WIN(tumbleInfo.wins);
                    dep.ON_NEW_ROUND(false);
                }
            }
            int mul = 0;
            for (int reel = 0; reel < numberOfReels; reel++)
            {
                for (int line = 0; line < slotHeight; line++)
                {
                    if (line > 0 || (line == 0 && reel < tumbles.Count))
                    {
                        if (server.screenSymbols[reel][line] == 1)//TODO check Here
                        {
                            totalScatterCount++;
                        }
                        if (server.screenSymbols[reel][line] == 12)
                            mul += multipliers[reel][line];
                    }
                }
            }

            server.globalMultiplier += mul;
            if (mul > 0)
            {
                if (isFreeSpins)
                    server.mulFgHit++;
                else
                    server.mulBgHit++;
            }
            if (tumbles.Count > 0 && server.globalMultiplier > 0)
            {
                tumbles[tumbles.Count - 1].wins = (totalTumbleWin * server.globalMultiplier) - totalTumbleWin + tumbles[tumbles.Count - 1].wins;
            }
            return tumbles;
        }

        protected override TumbleInfo Tumble(bool simulationMode, List<List<int>> reelSet, bool isFreeSpins, int gameType)
        {
            TumbleInfo tumbleInfo = new TumbleInfo();

            PrintScreen("HOLES:", server.screenSymbols, simulationMode);
            if (!simulationMode)
                tumbleInfo.withHoles = Copysymbols(server.screenSymbols);

            List<List<MoveInfo>> dropMoves = DropSymbolsInBoard(server.screenSymbols);
            server.screenSymbols = SettleSymbols(server.screenSymbols, dropMoves);
            PrintScreen("SETTLED:", server.screenSymbols, simulationMode);

            tumbleInfo.dropMoves = dropMoves;
            tumbleInfo.settled = Copysymbols(server.screenSymbols);

            List<List<int>> tumbleSymbols = ComputeTumbleScreenSymbols(server.screenSymbols, server.stopPositions, reelSet);


            PrintScreen("TO TUMBLE SPIN:", tumbleSymbols, simulationMode);
            server.screenSymbols = MergeTumbleSymbols(tumbleSymbols, server.screenSymbols);
            PrintScreen("MERGED SYMBOLS:", server.screenSymbols, simulationMode);

            tumbleInfo.merged = Copysymbols(server.screenSymbols);
            List<List<MoveInfo>> tumbleMoves = DropFreshSymbolsInBoard(tumbleSymbols);
            tumbleInfo.tumbleMoves = tumbleMoves;

            return tumbleInfo;
        }

        private int GetMaxUnlockIndex(int tumbleCount)
        {
            ;
            for (int i = unlockingThreshold.Count - 1; i >= 0; i--)
            {
                if (tumbleCount >= unlockingThreshold[i])
                    return i + 1;
            }
            return 0;
        }

        protected override List<List<int>> ComputeTumbleScreenSymbols(List<List<int>> symbols, int[] stopPositions, List<List<int>> reelSet)
        {
            List<int> emptySpaces = new List<int>();

            int reel = 0;
            int line = 0;

            for (reel = 0; reel < symbols.Count; reel++)
            {
                emptySpaces.Add(0);
                for (line = 0; line < symbols[reel].Count; line++)
                    if (symbols[reel][line] == EMTPY_ID)
                        emptySpaces[reel]++;
            }

            List<List<int>> screen = new List<List<int>>();
            WeightLog log;
            int count = 0;
            for (reel = 0; reel < emptySpaces.Count; reel++)
            {
                screen.Add(new List<int>());

                int toAdd = emptySpaces[reel];

                while (toAdd > 0)
                {
                    toAdd--;
                    stopPositions[reel]--;
                    if (stopPositions[reel] < 0)
                        stopPositions[reel] = reelSet[reel].Count - 1;
                    int newSymbol = reelSet[reel][stopPositions[reel]];
                    screen[reel].Add(newSymbol);
                    //if (newSymbol == 1)
                    //{
                    //    totalScatterCount++;
                    //}

                    //if (newSymbol == 2)
                    //{
                    //    server.globalMultiplier++;
                    //}
                }

                screen[reel].Reverse();
            }

            return screen;
        }


        protected override List<List<int>> MergeTumbleSymbols(List<List<int>> symbols, List<List<int>> into)
        {
            WeightLog log;
            int fgType = 0;
            for (int reel = 0; reel < symbols.Count; reel++)
            {
                for (int line = 0; line < symbols[reel].Count; line++)
                {
                    into[reel][line] = symbols[reel][line];
                    if (into[reel][line] == 12)
                    {
                        if (server.IsFreeSpins())
                        {
                            multipliers[reel][line] = server.GenerateWeightedRandomNumber(server.multiplierWeightsFG[fgType], server.multiplierWeightsFG[server.isBuyFeatureOn ? 2 : 1], out log);
                        }
                        else
                            multipliers[reel][line] = server.GenerateWeightedRandomNumber(server.multiplierWeightsBG[0], server.multiplierWeightsBG[1], out log);
                        if (server.randomLogRequired)
                            dep.ONNEXT_MULTIPIER_ADDITION(log);
                    }
                }
            }

            return into;
        }

        protected override List<List<MoveInfo>> DropSymbolsInBoard(List<List<int>> symbols)
        {
            List<List<MoveInfo>> movements = CreateEmptyMovements();

            List<List<int>> copy = Copysymbols(symbols);

            int reelID = 0;
            int lineID = 0;

            for (reelID = 0; reelID < this.numberOfReels; reelID++)
            {
                for (lineID = this.slotHeight - 1; lineID >= 0; lineID--)
                {
                    int currentSymbolID = copy[reelID][lineID];
                    MoveInfo move = movements[reelID][lineID];
                    move.id = currentSymbolID;
                    move.start = move.end = lineID * numberOfReels + reelID;

                    if (currentSymbolID != EMTPY_ID)
                    {
                        //drop until it can't drop no more
                        int startLine = lineID;
                        int endLine = lineID;
                        MoveInfo currentMovement = movements[reelID][lineID];

                        for (int dropLine = startLine + 1; dropLine < slotHeight; dropLine++)
                        {
                            int nextSymbolID = copy[reelID][dropLine];
                            if (nextSymbolID == EMTPY_ID)
                            {
                                copy[reelID][dropLine - 1] = EMTPY_ID;
                                copy[reelID][dropLine] = currentSymbolID;
                                currentMovement.end = dropLine * this.numberOfReels + reelID;
                                if (currentSymbolID == 12)
                                {
                                    multipliers[reelID][dropLine] = multipliers[reelID][dropLine - 1];
                                    multipliers[reelID][dropLine - 1] = 0;
                                }
                            }
                        }
                    }
                }

            }
            return movements;
        }
    }
}
