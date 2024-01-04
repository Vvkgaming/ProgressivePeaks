

namespace MathSim23
{
    public class ClusterAdditionalWildsRandomLogs : RandomLogManager
    {
        private ClusterAdditionalWildsDI dep;
        public ClusterAdditionalWildsRandomLogs(ClusterAdditionalWildsDI dep) : base(dep)
        {
            this.dep = dep;
        }


        protected override SessionLogDetails PrintSingleSession(int sNo, GameSession session)
        {
            SessionLogDetails details = new SessionLogDetails();
            string dataLog = "", screenLog = "";
            if (session.rounds.Count == 0)
                return details;
            int spinNumberWoTumble = 0;
            for (int i = 0; i < session.rounds.Count; i++)
            {
                GameRound round = session.rounds[i];
                dataLog += MappingKey[M_Keys.ReelSet] + seperators[0] + round.reelSetWeight + seperators[3];
                for (int j = 0; j < round.baseStopPositions.Count; j++)
                    dataLog += MappingKey[M_Keys.BaseStopPosition] + seperators[0] + round.baseStopPositions[j] + (j < (round.baseStopPositions.Count - 1) ? "," : "");
                for (int k = 0; k < round.freeStopPositions.Count; k++)
                    dataLog += MappingKey[M_Keys.FreeStopPosition] + seperators[0] + round.freeStopPositions[k] + (k < (round.freeStopPositions.Count - 1) ? "," : "");
                dataLog += seperators[1] + (round.win * coinValue).ToString("N2") + seperators[2];
                screenLog += round.screenSymbols;
                if (!session.rounds[i].isTumble)
                {
                    screenLog += ((i == (session.rounds.Count - 1)) ? ("\n============ end round:" + sNo) : ("\nend spin:" + spinNumberWoTumble + "-------------------"));
                    spinNumberWoTumble++;
                }
                screenLog += "\n";
            }
            dataLog += seperators[1] + (session.totalWin * coinValue).ToString("N2");
            details.rLog = dataLog;
            details.screen = screenLog;
            return details;
        }
    }
}
