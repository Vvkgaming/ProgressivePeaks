

namespace MathSim23
{
    public class ClusterAdditionalWildsDI : CustomServerDI
    {
        public override string XLFILENAME
        {
            get
            {
                return "ClusterAdditionalWilds_V1.9.1.xlsx";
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

        public override bool NON_PAYLINES_GAME
        {
            get
            {
                return true;
            }
        }

        public override string[] symbols
        {
            get
            {
                return new string[] { "Bonus", "FG", "WD", "H1", "H2", "H3", "H4", "H5", "L1", "L2", "L3" };
            }
        }

        public override int MIN_WIN_OAK
        {
            get
            {
                return 5;
            }
        }


        public override int MAX_WIN_OAK
        {
            get
            {
                return 15;
            }
        }

        public override string GAME_NAME
        {
            get
            {
                return "ClusterAdditionalWilds";
            }
        }

        public override string[] REELSETS_POSTFIX
        {
            get
            {
                return new string[] { "BG1", "BG2", "FG1", "FG2", "FG3", "BGT1", "BGT2", "FGT1", "FGT2", "FGT3" };
            }
        }

    }
}
