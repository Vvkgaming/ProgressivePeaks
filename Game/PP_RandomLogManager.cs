

using System;
using System.Collections.Generic;

namespace MathSim23
{
    public class PP_RandomLogManager : RandomLogManager
    {
        private ProgressivePeaksServerDI dep;
        private List<string> nexTtumbleMul = new List<string>();
        public PP_RandomLogManager(ProgressivePeaksServerDI dep) : base(dep)
        {
            this.dep = dep;
        }

        public override void Initialization()
        {
            base.Initialization();
            MappingKey.Add(M_Keys.Multiplier, "M");
            dep.ON_MULTIPIER_ADDITION += AddMultipliers;
            dep.ONNEXT_MULTIPIER_ADDITION += NextTumbleMul;
            dep.CHECKTUMLBE += AddTumbleCheck;
        }

        private void AddTumbleCheck()
        {
            gameRound.isTumble = true;
        }

        private void NextTumbleMul(WeightLog log)
        {
            nexTtumbleMul.Add((log.picked + seperators[0] + log.total));
        }
        private void AddMultipliers(WeightLog log)
        {
            gameRound.multipliers.Add((log.picked + seperators[0] + log.total));
        }

        protected override void AddScreenDetails(List<List<int>> screenSymbols, bool isFreeSpin)
        {
            // gameRound.screenSymbols.Append("{\n");
            ScreenSymbolsDetails(screenSymbols);
            if (!gameRound.isTumble)
                AddTypeDetails(isFreeSpin);
        }

        protected void multipliersDetails(List<List<int>> screenSymbols)
        {
            gameRound.screenSymbols.Append('"');
            gameRound.screenSymbols.Append(MappingKey[M_Keys.GD_Screen]);
            gameRound.screenSymbols.Append('"');
            gameRound.screenSymbols.Append(":[\n");
            for (int i = 0; i < screenSymbols[0].Count; i++)
            {
                gameRound.screenSymbols.Append("[");
                for (int j = 0; j < screenSymbols.Count; j++)
                {
                    gameRound.screenSymbols.Append('"');
                    gameRound.screenSymbols.Append(sNames[screenSymbols[j][i]]);
                    gameRound.screenSymbols.Append('"');
                    gameRound.screenSymbols.Append(j < (screenSymbols.Count - 1) ? "," : "");
                }
                gameRound.screenSymbols.Append("]");
                gameRound.screenSymbols.Append(i < screenSymbols[0].Count - 1 ? "," : "");
                gameRound.screenSymbols.Append("\n");
            }
            gameRound.screenSymbols.Append("]");
        }


        protected override void StartNewRound()
        {
            base.StartNewRound();
            gameRound.multipliers = new List<string>();
            for (int i = 0; i < nexTtumbleMul.Count; i++)
                gameRound.multipliers.Add(nexTtumbleMul[i]);
            nexTtumbleMul.Clear();
        }

        protected override SessionLogDetails PrintSingleSession(int sNo, GameSession session)
        {
            SessionLogDetails details = new SessionLogDetails();
            string dataLog = "", screenLog = "{\n";
            if (session.rounds.Count == 0)
                return details;
            for (int i = 0; i < session.rounds.Count; i++)
            {
                screenLog += "spin_" + i + ":{\n";
                GameRound round = session.rounds[i];
                int poCount = Math.Max(round.baseStopPositions.Count, round.freeStopPositions.Count);
                if (round.reelSetWeight != "")
                    dataLog += MappingKey[M_Keys.ReelSet] + seperators[0] + round.reelSetWeight + seperators[3];
                for (int k = 0; k < round.multipliers.Count; k++)
                    dataLog += MappingKey[M_Keys.Multiplier] + seperators[0] + round.multipliers[k] + (k < (round.multipliers.Count - 1) ? "," : poCount > 0 ? "," : "");
                for (int j = 0; j < round.baseStopPositions.Count; j++)
                    dataLog += MappingKey[M_Keys.BaseStopPosition] + seperators[0] + round.baseStopPositions[j] + (j < (round.baseStopPositions.Count - 1) ? "," : "");
                for (int k = 0; k < round.freeStopPositions.Count; k++)
                    dataLog += MappingKey[M_Keys.FreeStopPosition] + seperators[0] + round.freeStopPositions[k] + (k < (round.freeStopPositions.Count - 1) ? "," : "");
                dataLog += seperators[1] + (round.win * coinValue).ToString("N2") + seperators[2];
                screenLog += round.screenSymbols + "\n";
                screenLog += "}" + ((i == (session.rounds.Count - 1)) ? "" : ",") + "\n";
            }
            screenLog += "}\n";
            screenLog += ("========== end round:" + sNo + "==========");
            dataLog += seperators[1] + (session.totalWin * coinValue).ToString("N2");
            details.rLog = dataLog;
            details.screen = screenLog;
            return details;
        }

    }
}
