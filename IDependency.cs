using MathSim23;
using System;
using System.Collections.Generic;

namespace MathSim23
{
   public interface IDependency
    {
        string GAME_NAME { get; }
        string TXTFILE { get; }
        int TOTAL_LINES { get; }
        bool PAYOUT_HELPER_REQUIRED { get; }
        int ANYWAYS_MIN_SYMBOLSTOWIN { get; }
        LINES_EVALUATION_TYPE LINE_TYPE { get; }
        int TOTAL_REELS { get; }
        string[] REELSETS_POSTFIX { get; }
        int REEL_HEIGHT { get; }
        int BET { get; }
        string PAYTABLE_KEY { get; }
        string PAYLINES { get; }
        string T_GameRTP { get; }
        string B_GameRTP { get; }
        string F_GameRTP { get; }
        string[] symbols { get; }
        //Action<bool, int, int> PUSH_STOP_POSITIONS { get; }
        //Action<WeightLog> PUSH_REEL_SETS { get; }
        //Action<double> PUSH_CURRENT_WIN { get; }
        //Action ON_NEW_SESSION { get; }
        //Action ON_NEW_ROUND { get; }
        //Action<List<List<int>>, bool> ADD_DETAILS { get; }
        //Action<int, WeightLog> ADD_MYSTERY_DETAILS { get; }
    }
}
