

using System;
using System.Collections.Generic;

namespace MathSim23
{
    public class CAW_Tumbler : Tumbler
    {
        protected WildsData cawData;
        public CAW_Tumbler(int numberOfReels, int slotHeight, int emptyId, List<string> symbolsNames, CustomServer server, CustomServerDI dep, WildsData cawData) : base(numberOfReels, slotHeight, emptyId, symbolsNames, server, dep)
        {
            this.numberOfReels = numberOfReels;
            this.slotHeight = slotHeight;
            this.EMTPY_ID = emptyId;
            this.server = server;
            this.symbolsNames = symbolsNames;
            this.dep = dep;
            this.cawData = cawData;
        }

        public override List<TumbleInfo> Do(bool simulationMode, List<List<int>> reelSet, bool isFreeSpins, int gameType)
        {
            List<TumbleInfo> tumbles = new List<TumbleInfo>();

            int[] tumblesIndex = new int[server.stopPositions.Length];
            for (int i = 0; i < tumblesIndex.Length; i++)
                tumblesIndex[i] = server.stopPositions[i] - server.stopOffset;

            totalScatterCount = 0;

            int sc = 0;
            for (int reel = 0; reel < numberOfReels; reel++)
            {
                for (int line = 0; line < slotHeight; line++)
                {
                    if (server.screenSymbols[reel][line] == 1)
                    {
                        totalScatterCount++;
                        sc++;
                    }
                }
            }

            bool tumble = true;
            TumbleInfo tumbleInfo = null;
            double tumbleNo = 0;
            PrintScreen("LANDED:", server.screenSymbols, simulationMode);
            server.globalMultiplier = 1;
            bool isWildFeatureActive = false;
            while (tumble)
            {
                //TODO Push Random Wilds Here
                if (PutAdditionalWilds(tumbleNo) && !isWildFeatureActive)
                    isWildFeatureActive = true;

                if (server.randomLogRequired)
                    dep.ADD_DETAILS(server.screenSymbols, server.IsFreeSpins());
                List<WinLineInfo> lines = server.ComputeScreenClusterWins();
                server.screenSymbols = RemoveWinningSymbols(server.screenSymbols, lines);
                tumbleInfo = Tumble(simulationMode, reelSet, isFreeSpins, gameType);
                tumbleInfo.lines = lines;
                for (int w = 0; w < lines.Count; w++)
                    tumbleInfo.wins += lines[w].win;
                server.screenSymbols = Copysymbols(tumbleInfo.merged);
                tumble = tumbleInfo.wins > 0;
                if (tumble)
                {
                    tumbles.Add(tumbleInfo);
                    if (server.IsFreeSpins())
                    {
                        server.globalMultiplier += ((int)Math.Floor(tumbleNo / 2) * 2 + 1);
                        //if (server.randomLogRequired)
                        //    dep.ON_MULTIPIER_ADDITION();
                    }
                }
                tumbleNo++;
                // if (server.IsFreeSpins())
                //tumble = false;//TODO  Testing
                if (server.randomLogRequired)
                {
                    dep.PUSH_CURRENT_WIN(tumbleInfo.wins);
                    dep.ON_NEW_ROUND(tumble);
                }
            }
            if (isWildFeatureActive)
            {
                if (!server.IsFreeSpins())
                    baseSpinWildFeature++;
                else
                    freeSpinWildFeature++;
            }
            return tumbles;
        }


        protected bool PutAdditionalWilds(double tumbleNumber)
        {
            if (tumbleNumber > 6)
                tumbleNumber = 6;//To Adjust according to Weight Table
            WeightLog log;
            //Here 4 number till then we are providing length
            int wildCount = server.GenerateWeightedRandomNumber(cawData.wildCountValues, tumbleNumber > 0 ? cawData.tumbleWildsWeights[server.currentReelSet * 6 + ((int)tumbleNumber - 1)] : cawData.wildWeights[server.currentReelSet], out log);
            if (wildCount == 0)
                return false;
            server.reelStats[server.currentReelSet].AdditionaWildData(Math.Min(6, (int)tumbleNumber), wildCount);
            int totalSymbols = slotHeight * numberOfReels;
            // using positions without regular wilds/Scatters positions so that they didnot get overlap by additional Wilds
            List<int> possiblePositions = new List<int>();
            int newPos = 0;
            for (int i = 0; i < totalSymbols; i++)
            {
                int reel = i % numberOfReels;
                int row = i / numberOfReels;
                if (!(server.screenSymbols[reel][row] == 1 || server.screenSymbols[reel][row] == 2))
                {
                    possiblePositions.Add(i);
                    newPos++;
                }
            }

            for (int i = 0; i < wildCount; i++)
            {
                try
                {
                    int index = server.rnd.Next(0, possiblePositions.Count);
                    int pos = possiblePositions[index];
                    int reel = pos % numberOfReels;
                    int row = pos / numberOfReels;
                    server.screenSymbols[reel][row] = 2;
                    possiblePositions.RemoveAt(index);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Possible Wild Position not found");
                }
            }
            return true;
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
            for (reel = 0; reel < emptySpaces.Count; reel++)
            {
                screen.Add(new List<int>());

                int toAdd = emptySpaces[reel];

                while (toAdd > 0)
                {
                    toAdd--;
                    //TODO need to pick symbp
                    int newSymbol = server.GenerateWeightedRandomNumber(null, reelSet[reel], out log) + 1;
                    screen[reel].Add(newSymbol);
                    if (newSymbol == 1)
                    {
                        totalScatterCount++;
                    }
                }

                screen[reel].Reverse();
            }

            return screen;
        }
    }
}
