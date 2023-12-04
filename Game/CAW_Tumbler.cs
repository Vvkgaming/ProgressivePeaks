

using System.Collections.Generic;

namespace MathSim23
{
    public class CAW_Tumbler : Tumbler
    {
        public CAW_Tumbler(int numberOfReels, int slotHeight, int emptyId, List<string> symbolsNames, CustomServer server) : base(numberOfReels, slotHeight, emptyId, symbolsNames, server)
        {
            this.numberOfReels = numberOfReels;
            this.slotHeight = slotHeight;
            this.EMTPY_ID = emptyId;
            this.server = server;
        }
    }
}
