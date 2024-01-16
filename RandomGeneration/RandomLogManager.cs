using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */

namespace MathSim23
{
    public class RandomLogManager
    {
        #region Variables
        protected List<GameSession> sessions;
        protected GameSession gameSession;
        protected GameRound gameRound;
        protected string[] seperators = new string[] { ":", "#", ";", "," };
        protected string[] sNames;
        protected Dictionary<M_Keys, string> MappingKey = new Dictionary<M_Keys, string>();
        protected string gameName = "";
        protected double coinValue = 0.01;

        public RandomLogManager(CustomServerDI dep)
        {
            sNames = dep.symbols;
            gameName = dep.GAME_NAME;
            sessions = new List<GameSession>();
            dep.PUSH_STOP_POSITIONS += AddStopPosition;
            dep.PUSH_REEL_SETS += AddReelWeight;
            dep.PUSH_CURRENT_WIN += AddRoundWin;
            dep.ON_NEW_SESSION += StartNewSession;
            dep.ON_NEW_ROUND += OnNewRound;
            dep.ADD_DETAILS += AddScreenDetails;
        }
        #endregion
        #region Public Methods
        public virtual void Initialization()
        {
            MappingKey.Add(M_Keys.ReelSet, "R");
            MappingKey.Add(M_Keys.BaseStopPosition, "B");
            MappingKey.Add(M_Keys.FreeStopPosition, "F");
            MappingKey.Add(M_Keys.GD_Screen, "S");
            MappingKey.Add(M_Keys.GD_Type, "T");
        }

        public virtual void PrintAllSessions()
        {
            sessions.Add(gameSession);
            StreamWriter outFile = new StreamWriter("randomLogs.txt");
            StreamWriter detailsOutFile = new StreamWriter("gameDetails.txt");
            for (int i = 0; i < sessions.Count; i++)
            {
                SessionLogDetails temp = PrintSingleSession(i, sessions[i]);
                outFile.WriteLine(temp.rLog);
                detailsOutFile.WriteLine(temp.screen);
            }
            outFile.Close();
            detailsOutFile.Close();
        }

        #endregion

        #region Private Methods
        private void AddStopPosition(bool isBase, int pos, int reelLength)
        {
            if (isBase)
            {
                gameRound.baseStopPositions.Add(pos + seperators[0] + reelLength);
                return;
            }
            gameRound.freeStopPositions.Add(pos + seperators[0] + reelLength);
        }

        private void AddReelWeight(WeightLog log)
        {
            gameRound.reelSetWeight = log.total > 0 ? (log.picked + seperators[0] + log.total) : log.picked.ToString();
        }
        /// <summary>
        /// Added format according to Game
        /// </summary>
        /// <param name="screenSymbols"></param>
        protected virtual void AddScreenDetails(List<List<int>> screenSymbols, bool isFreeSpin)
        {
            gameRound.screenSymbols.Append("{\n");
            ScreenSymbolsDetails(screenSymbols);
            AddTypeDetails(isFreeSpin);
        }
        protected void AddSeperator()
        {
            gameRound.screenSymbols.Append(",\n");
        }

        protected void AddTypeDetails(bool isFreeSpin)
        {
            AddSeperator();
            gameRound.screenSymbols.Append('"');
            gameRound.screenSymbols.Append(MappingKey[M_Keys.GD_Type]);
            gameRound.screenSymbols.Append('"');
            gameRound.screenSymbols.Append(":");
            gameRound.screenSymbols.Append('"');
            gameRound.screenSymbols.Append(isFreeSpin ? "F" : "B");
            gameRound.screenSymbols.Append('"');
        }

        protected void ScreenSymbolsDetails(List<List<int>> screenSymbols)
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
                    if (screenSymbols[j][i] > 11)
                    {
                        Console.WriteLine("Ruki");
                    }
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

        private void AddRoundWin(double win)
        {
            gameRound.win = win;
            gameSession.totalWin += win;
            gameRound.screenSymbols.Append("\n}");
        }
        private void StartNewSession()
        {
            if (gameSession != null)
            {
                sessions.Add(gameSession);
            }
            gameSession = new GameSession();
            gameSession.totalWin = 0;
            gameSession.finalGlobalMultiplierValue = 1;
            gameSession.rounds = new List<GameRound>();
            StartNewRound();
        }

        private void OnNewRound(bool isTumble)
        {
            if (gameSession == null)
            {
                return;
            }
            gameRound.isTumble = isTumble;
            gameSession.rounds.Add(gameRound);
            StartNewRound();
        }
        protected virtual void StartNewRound()
        {
            gameRound = new GameRound();
            gameRound.baseStopPositions = new List<string>();
            gameRound.freeStopPositions = new List<string>();
            gameRound.screenSymbols = new StringBuilder("");
            gameRound.reelSetWeight = "";
            gameRound.win = 0;
            gameRound.isTumble = false;
        }

        #endregion

        protected virtual SessionLogDetails PrintSingleSession(int sNo, GameSession session)
        {
            SessionLogDetails details = new SessionLogDetails();
            string dataLog = "", screenLog = "";
            if (session.rounds.Count == 0)
                return details;
            for (int i = 0; i < session.rounds.Count; i++)
            {
                GameRound round = session.rounds[i];
                dataLog += MappingKey[M_Keys.ReelSet] + seperators[0] + round.reelSetWeight + seperators[3];
                for (int j = 0; j < round.baseStopPositions.Count; j++)
                    dataLog += MappingKey[M_Keys.BaseStopPosition] + seperators[0] + round.baseStopPositions[j] + (j < (round.baseStopPositions.Count - 1) ? "," : "");
                for (int k = 0; k < round.freeStopPositions.Count; k++)
                    dataLog += MappingKey[M_Keys.FreeStopPosition] + seperators[0] + round.freeStopPositions[k] + (k < (round.freeStopPositions.Count - 1) ? "," : "");
                dataLog += seperators[1] + (round.win * coinValue).ToString("N2") + seperators[2];
                screenLog += round.screenSymbols + ((i == (session.rounds.Count - 1)) ? ("\n============ end round:" + sNo) : ("\nend spin:" + i + "-------------------")) + "\n";
            }
            dataLog += seperators[1] + (session.totalWin * coinValue).ToString("N2");
            details.rLog = dataLog;
            details.screen = screenLog;
            return details;
        }
    }
}
