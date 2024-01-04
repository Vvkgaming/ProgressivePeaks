
using System;
using System.Collections.Generic;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */
namespace MathSim23
{
    public class PayoutDataHelper
    {
        protected List<List<int>> payoutData = null;

        public PayoutDataHelper(List<List<int>> payoutData)
        {
            this.payoutData = payoutData;
        }

        protected int NormalizeSymbolCountPayIndex(int count, int workingLevel)
        {
            if (count < 5)
                return 0;

            switch (workingLevel)
            {
                case 1:
                    if (count >= 5)
                        return count - 1;
                    break;
            }

            return 0;
        }

        public int GetMinSymbolCount(int workingLevel)
        {

            if (workingLevel == 1)
            {
                return 5;
            }
            else
            {
                return 5;
            }
        }

        public double GetPay(int id, int count, int workingLevel)
        {
            int normCount = NormalizeSymbolCountPayIndex(Math.Min(count,20), workingLevel);
            return payoutData[id][normCount];
        }
    }
}
