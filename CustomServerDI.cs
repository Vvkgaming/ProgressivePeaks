using System;
using System.Collections.Generic;

namespace MathSim23
{
    public class CustomServerDI : IDependency
    {
        public virtual string XLFILENAME
        {
            get
            {
                return "CustomMathSheetV1.xlsx";
            }
        }

        public virtual bool NON_PAYLINES_GAME
        {
            get
            {
                return false;
            }
        }
        public virtual string GAME_NAME
        {
            get
            {
                return "CustomGame";
            }
        }
        public virtual string TXTFILE
        {
            get
            {
                return "SimData_";
            }
        }
        public virtual int TOTAL_LINES
        {
            get
            {
                return 10;
            }
        }

        public virtual int MAX_WIN_OAK
        {
            get
            {
                return 5;
            }
        }

        public virtual int MIN_WIN_OAK
        {
            get
            {
                return 3;
            }
        }

        public virtual bool HAS_WILD
        {
            get
            {
                return true;
            }
        }
        public virtual int TOTAL_REELS
        {
            get
            {
                return 5;
            }
        }
        public virtual int REEL_HEIGHT
        {
            get
            {
                return 3;
            }
        }
        public virtual int BET
        {
            get
            {
                return 10;
            }
        }
        public virtual int ANYWAYS_MIN_SYMBOLSTOWIN
        {
            get
            {
                return 7;
            }
        }
        public virtual string PAYTABLE_KEY
        {
            get
            {
                return "Pays";
            }
        }
        public virtual string PAYLINES
        {
            get
            {
                return "Lines";
            }
        }
        public virtual string T_GameRTP
        {
            get
            {
                return "tGameRTP";
            }
        }
        public virtual string B_GameRTP
        {
            get
            {
                return "tBaseRTP";
            }
        }
        public virtual string F_GameRTP
        {
            get
            {
                return "tFreeRTP";
            }
        }
        public virtual bool PAYOUT_HELPER_REQUIRED
        {
            get
            {
                return false;
            }
        }
        public virtual bool CUMULATIVE_BALANCE_FILE_REQUIRED
        {
            get
            {
                return false;
            }
        }
        public virtual LINES_EVALUATION_TYPE LINE_TYPE
        {
            get
            {
                return LINES_EVALUATION_TYPE.L2R;
            }
        }

        public virtual string[] REELSETS_POSTFIX
        {
            get
            {
                return new string[] { "BG","FG" };
            }
        }

        public virtual string[] symbols
        {
            get
            {
                return new string[] { "Bonus", "FG", "WD", "S1", "S2", "S3", "S4", "R1", "R2", "R3", "R4", "R5" };
            }
        }

        public virtual int CAP_LIMIT
        {
            get
            {
                return 50000;
            }
        }

        public virtual bool BUY_FEATURE
        {
            get
            {
                return false;
            }
        }
        public virtual bool BONUS_BOOST_FEATURE
        {
            get
            {
                return false;
            }
        }

        public double[] bounds_xBet = { 0, 0.5, 1, 2, 5, 10, 15, 30, 45, 60, 80, 100, 150, 200, 300, 500, 1000, 2000, 3000, 5000, 6000 };
        #region RandomLog Related Events 
        public Action<bool, int, int> PUSH_STOP_POSITIONS;
        public Action<WeightLog> PUSH_REEL_SETS;
        public Action<double> PUSH_CURRENT_WIN;
        public Action ON_NEW_SESSION;
        public Action<bool> ON_NEW_ROUND;
        public Action<List<List<int>>, bool> ADD_DETAILS;
        public Action<int, WeightLog> ADD_MYSTERY_DETAILS;
        public Action<WeightLog> ON_MULTIPIER_ADDITION;
        public Action<WeightLog> ONNEXT_MULTIPIER_ADDITION;
        public Action CHECKTUMLBE;
        //TODO Add game specific Events Here 
        #endregion
    }
}
