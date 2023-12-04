

using System.Collections.Generic;
using System.Security.Cryptography;

namespace MathSim23
{
    public class CAW_Tumbler : Tumbler
    {
        public CAW_Tumbler(int numberOfReels, int slotHeight, int emptyId, List<string> symbolsNames, CustomServer server, CustomServerDI dep) : base(numberOfReels, slotHeight, emptyId, symbolsNames, server,dep)
        {
            this.numberOfReels = numberOfReels;
            this.slotHeight = slotHeight;
            this.EMTPY_ID = emptyId;
            this.server = server;
            this.symbolsNames = symbolsNames;
            this.dep = dep;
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

            PrintScreen("LANDED:", server.screenSymbols, simulationMode);

            while (tumble)
            {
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
                    tumbles.Add(tumbleInfo);
                if (server.randomLogRequired)
                {
                    dep.PUSH_CURRENT_WIN(tumbleInfo.wins);
                    dep.ON_NEW_ROUND();
                }
            }
            return tumbles;
        }
    }
}
