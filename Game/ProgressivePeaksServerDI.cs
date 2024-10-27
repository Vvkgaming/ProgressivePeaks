
namespace MathSim23
{
    public class ProgressivePeaksServerDI : CustomServerDI
    {

        public override string XLFILENAME
        {
            get
            {
                return "ProgressivePeaks.xlsx";
            }
        }

        public override bool NON_PAYLINES_GAME
        {
            get
            {
                return true;
            }
        }
        public override string GAME_NAME
        {
            get
            {
                return "ProgressivePeaks";
            }
        }
        public override int MAX_WIN_OAK
        {
            get
            {
                return 15;
            }
        }

        public override int MIN_WIN_OAK
        {
            get
            {
                return 8;
            }
        }

        public override bool HAS_WILD
        {
            get
            {
                return false;
            }
        }
        public override int TOTAL_REELS
        {
            get
            {
                return 6;
            }
        }
        public override int REEL_HEIGHT
        {
            get
            {
                return 6;
            }
        }
        public override int BET
        {
            get
            {
                return 20;
            }
        }
        public override int ANYWAYS_MIN_SYMBOLSTOWIN
        {
            get
            {
                return 8;
            }
        }

        public override bool PAYOUT_HELPER_REQUIRED
        {
            get
            {
                return true;
            }
        }
        public override string[] REELSETS_POSTFIX
        {
            get
            {
                return new string[] { "BG1", "BG2", "BG3", "FG1" };
            }
        }

        public override string[] symbols
        {
            get
            {
                return new string[] { "Bonus", "FG", "WD", "H1", "H2", "H3", "H4", "L1", "L2", "L3", "L4", "L5" };
            }
        }

        public override int CAP_LIMIT
        {
            get
            {
                return 5000;
            }
        }
    }
}
