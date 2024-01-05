
using System.Collections.Generic;
using System;
namespace MathSim23
{
    public class TumbleInfo
    {
        public List<List<int>> landed = null;
        public List<List<int>> withHoles = null;
        public List<List<int>> settled = null;
        public List<List<int>> merged = null;
        public List<WinLineInfo> lines = null;

        public List<List<MoveInfo>> dropMoves = null;
        public List<List<MoveInfo>> tumbleMoves = null;
        public double wins = 0;
        public int multiplier = 0;
        public int cascades = 0;
        public int sSymbol = -1;
    }

    public class MoveInfo
    {
        public int id = 0;
        public int start = -1;
        public int end = -1;
        public int len = -1;

        public MoveInfo(int id)
        {
            this.id = id;
        }

        public bool IsMoving()
        {
            return start != end;
        }
    }

    public class Tumbler
    {
        protected List<string> symbolsNames = new List<string>() { };
        protected int EMTPY_ID = -1;
        protected int numberOfReels = 0;
        protected int slotHeight = 0;
        protected CustomServer server = null;
        public int totalScatterCount = 0;
        public int scNew = 0;
        protected CustomServerDI dep;
        //Stats for CAW Game 
        public int baseSpinWildFeature = 0;
        public int baseTumbleSpinWildFeature = 0;
        public int freeSpinWildFeature = 0;
        public int freeTumbleSpinWildFeature = 0;

        public Tumbler(int numberOfReels, int slotHeight, int emptyId, List<string> symbolsNames, CustomServer server, CustomServerDI dep)
        {
            this.numberOfReels = numberOfReels;
            this.slotHeight = slotHeight;
            this.EMTPY_ID = emptyId;
            this.server = server;
            this.symbolsNames = symbolsNames;
            this.dep = dep;
        }

        public virtual List<TumbleInfo> Do(bool simulationMode, List<List<int>> reelSet, bool isFreeSpins, int gameType)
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

            PrintScreen("LANDED:", server.screenSymbols, simulationMode);

            while (tumble)
            {
                if (server.randomLogRequired)
                    dep.ADD_DETAILS(server.screenSymbols, server.IsFreeSpins());
                List<WinLineInfo> lines = server.ComputeAnyWaysWins();
                server.screenSymbols = RemoveWinningSymbols(server.screenSymbols, lines);
                tumbleInfo = Tumble(simulationMode, reelSet, isFreeSpins, gameType);
                tumbleInfo.lines = lines;
                for (int w = 0; w < lines.Count; w++)
                    tumbleInfo.wins += lines[w].win;
                server.screenSymbols = Copysymbols(tumbleInfo.merged);
                tumble = tumbleInfo.wins > 0;
                if (tumble)
                    tumbles.Add(tumbleInfo);
            }
            return tumbles;
        }

        public double GetWins(List<TumbleInfo> tumbles)
        {
            double wins = 0;
            for (int i = 0; i < tumbles.Count; i++)
                wins += tumbles[i].wins;
            return wins;
        }

        public int GetCascadedSymbolsCount(List<TumbleInfo> tumbles)
        {
            int count = 0;
            for (int i = 0; i < tumbles.Count; i++)
            {
                int sum = 0;
                for (int j = 0; j < tumbles[i].lines.Count; j++)
                    sum += tumbles[i].lines[j].Positions.Length;
                tumbles[i].cascades = sum;
                count += sum;
            }

            return count;
        }

        protected virtual TumbleInfo Tumble(bool simulationMode, List<List<int>> reelSet, bool isFreeSpins, int gameType)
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

        protected virtual List<List<MoveInfo>> CreateEmptyMovements()
        {
            List<List<MoveInfo>> movements = new List<List<MoveInfo>>();

            for (int reel = 0; reel < this.numberOfReels; reel++)
            {
                movements.Add(new List<MoveInfo>());
                for (int line = 0; line < slotHeight; line++)
                {
                    movements[reel].Add(new MoveInfo(-1));
                }
            }
            return movements;
        }

        protected virtual List<List<MoveInfo>> DropSymbolsInBoard(List<List<int>> symbols)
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
                            }
                        }
                    }
                }
            }

            return movements;
        }

        protected virtual List<List<MoveInfo>> DropFreshSymbolsInBoard(List<List<int>> symbols)
        {
            List<List<MoveInfo>> movements = CreateEmptyMovements();

            List<List<int>> copy = Copysymbols(symbols);

            int reelID = 0;
            int lineID = 0;

            int height = 0;

            for (reelID = 0; reelID < symbols.Count; reelID++)
            {
                int currentH = 0;
                for (lineID = 0; lineID < symbols[reelID].Count; lineID++)
                {
                    if (symbols[reelID][lineID] != EMTPY_ID)
                        currentH++;
                }

                height = Math.Max(height, currentH);
            }

            for (reelID = 0; reelID < symbols.Count; reelID++)
            {
                for (lineID = 0; lineID < symbols[reelID].Count; lineID++)
                {
                    int currentSymbolID = copy[reelID][lineID];
                    MoveInfo move = movements[reelID][lineID];
                    move.id = currentSymbolID;
                    move.end = lineID * numberOfReels + reelID;
                    move.len = height;
                }
            }

            return movements;
        }

        protected virtual List<List<int>> SettleSymbols(List<List<int>> symbols, List<List<MoveInfo>> movements)
        {
            List<List<int>> screen = new List<List<int>>();

            int reel = 0;
            int line = 0;

            for (reel = 0; reel < this.numberOfReels; reel++)
            {
                screen.Add(new List<int>());
                for (line = 0; line < symbols[reel].Count; line++)
                {
                    screen[reel].Add(EMTPY_ID);
                }
            }

            List<MoveInfo> moving = new List<MoveInfo>();

            for (reel = 0; reel < movements.Count; reel++)
            {
                for (line = 0; line < movements[reel].Count; line++)
                {
                    MoveInfo move = movements[reel][line];

                    if (!move.IsMoving())
                    {
                        int endPosition = move.end;
                        int endLine = endPosition / numberOfReels;// Convert.ToInt32(Math.Floor())
                        screen[reel][endLine] = move.id;
                    }
                    else
                    {
                        moving.Add(move);
                    }
                }
            }

            for (int i = 0; i < moving.Count; i++)
            {
                MoveInfo move = moving[i];
                int endPosition = move.end;
                int endLine = endPosition / this.numberOfReels;// Mathf.FloorToInt(//TODO check if it is needed
                int endReel = endPosition % this.numberOfReels;
                screen[endReel][endLine] = move.id;
            }

            moving.Clear();
            moving = null;

            return screen;
        }

        protected virtual List<List<int>> RemoveWinningSymbols(List<List<int>> screenSymbols, List<WinLineInfo> lines)
        {
            List<List<int>> screen = Copysymbols(screenSymbols);

            for (int i = 0; i < lines.Count; i++)
            {
                WinLineInfo winLine = lines[i];
                for (int p = 0; p < winLine.Positions.Length; p++)
                {
                    int position = winLine.Positions[p];
                    int reel = position / numberOfReels;
                    int line = position % numberOfReels;
                    screen[line][reel] = EMTPY_ID;
                }
            }

            return screen;
        }

        protected virtual List<List<int>> RemoveSymbols(List<List<int>> screenSymbols, List<int> symbols)
        {
            List<List<int>> screen = Copysymbols(screenSymbols);

            for (int reel = 0; reel < screen.Count; reel++)
            {
                for (int line = 0; line < screen[0].Count; line++)
                {
                    int symbol = screen[reel][line];
                    if (symbols.IndexOf(symbol) >= 0)
                        screen[reel][line] = EMTPY_ID;
                }
            }

            return screen;
        }

        protected List<List<int>> Copysymbols(List<List<int>> symbols)
        {
            List<List<int>> screen = new List<List<int>>();

            for (int reel = 0; reel < symbols.Count; reel++)
            {
                screen.Add(new List<int>());
                for (int line = 0; line < symbols[reel].Count; line++)
                    screen[reel].Add(symbols[reel][line]);
            }

            return screen;
        }

        protected virtual List<List<int>> ComputeTumbleScreenSymbols(List<List<int>> symbols, int[] stopPositions, List<List<int>> reelSet)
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
                    stopPositions[reel]--;
                    if (stopPositions[reel] < 0)
                        stopPositions[reel] = reelSet[reel].Count - 1;
                    int newSymbol = server.GenerateWeightedRandomNumber(null, reelSet[reel], out log) + 1;
                    screen[reel].Add(newSymbol);
                    if (newSymbol == 1)
                    {
                        totalScatterCount++;
                    }

                    if (newSymbol == 2)
                    {
                        server.globalMultiplier++;
                    }
                }

                screen[reel].Reverse();
            }

            return screen;
        }

        protected virtual List<List<int>> MergeTumbleSymbols(List<List<int>> symbols, List<List<int>> into)
        {
            for (int reel = 0; reel < symbols.Count; reel++)
            {
                for (int line = 0; line < symbols[reel].Count; line++)
                {
                    into[reel][line] = symbols[reel][line];
                }
            }

            return into;
        }

        protected void PrintScreen(string title, List<List<int>> symbols, bool simulationMode)
        {
            if (simulationMode)
                return;

            string message = title + "\n";
            int reel = 0;
            int line = 0;

            for (line = 0; line < slotHeight; line++)
            {
                for (reel = 0; reel < numberOfReels; reel++)
                {
                    if (line < symbols[reel].Count)
                    {
                        if (symbols[reel][line] == EMTPY_ID)
                            message += " ";
                        else
                            message += symbolsNames[symbols[reel][line]];

                        message += "\t";
                    }
                }

                reel++;
                message += "\n";
            }

            message += "========================================\n";

            Console.WriteLine(message);
        }
    }
}
