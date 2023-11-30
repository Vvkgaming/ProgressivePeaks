using System.Collections.Generic;
using System.IO;
using System.Linq;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */

namespace MathSim23
{
    public class PayHitsStats
    {
        public double[] bounds_xBet;
        private Dictionary<double, double> data = new Dictionary<double, double>();
        private string fileName = "";
        private int bet;
        private CustomServerDI dep;
        public PayHitsStats(string postFix, CustomServerDI dep)
        {
            this.bet = dep.BET;
            this.dep = dep;
            fileName = "Histo_" + postFix + ".txt";
            this.bounds_xBet = dep.bounds_xBet;
        }
        public void PushPay(double pay, double hits)
        {
            if (!data.ContainsKey(pay))
            {
                data.Add(pay, hits);
            }
            else
            {
                data[pay] += hits;
            }
        }

        public void Print(double totalWagers, long sampleSize, double VI)
        {
            List<double> winData = new List<double>();//RTP Range Wise
            List<double> hitData = new List<double>();//Hit Range Wise
            var paylist1 = data.Keys.ToList();
            paylist1.Sort();

            double[] bounds = new double[bounds_xBet.Length];
            for (int i = 0; i < bounds.Length; i++)
            {
                bounds[i] = this.bet * bounds_xBet[i];//TODO
                winData.Add(0);
                hitData.Add(0);
            }


            for (int i = 0; i < bounds.Length; i++)
            {
                double limit = bounds[i];
                for (int j = 0; j < paylist1.Count; j++)
                {
                    if (paylist1[j] <= limit)
                    {
                        hitData[i] += data[paylist1[j]];
                        winData[i] += data[paylist1[j]] * paylist1[j];
                    }
                }
            }
            double hit1000x = 0, hit5000x = 0, hit10000x = 0, hitMaxx = 0;
            for (int p = 0; p < paylist1.Count; p++)
            {
                double temp = data[paylist1[p]];
                if (paylist1[p] >= (1000 * bet))
                    hit1000x += temp;
                if (paylist1[p] >= (5000 * bet))
                    hit5000x += temp;
                if (paylist1[p] >= (10000 * bet))
                    hit10000x += temp;
                if (paylist1[p] >= (dep.CAP_LIMIT * bet))
                    hitMaxx += temp;
            }


            StreamWriter outFile = new StreamWriter(fileName);
            outFile.WriteLine();
            outFile.WriteLine("{0,-35:s}{1,-35:n0}", "Bet Per Sim.", bet);
            outFile.WriteLine("{0,-35:s}{1,-35:n0}", "Number Of Sim.", sampleSize);
            double hf = (hitData[hitData.Count - 1] - hitData[0]) / hitData[hitData.Count - 1];
            outFile.WriteLine("{0,-35:s}{1,-35:p2}{2,-35:F3}", "HF", hf, 1 / hf);
            outFile.WriteLine("{0,-35:s}{1,-35:F3}{2,-35:F3}", "VI", VI, (VI / 1.96));
            outFile.WriteLine("{0,-35:s}{1,-35:p3}", "RTP", winData[winData.Count - 1] / totalWagers);
            if (paylist1.Count > 0)
                outFile.WriteLine("{0,-35:s}{1,-35:F1}", dep.CAP_LIMIT + "x Maxwin", paylist1[paylist1.Count - 1] / bet);
            outFile.WriteLine("{0,-35:s}{1,-35:F1}", dep.CAP_LIMIT + "x Max win Odds", sampleSize / hitMaxx);
            outFile.WriteLine("{0,-35:s}{1,-35:n0}", "Wins over 1000x Bet Odds", sampleSize / hit1000x);
            outFile.WriteLine("{0,-35:s}{1,-35:n0}", "Wins over 5000x Bet Odds", sampleSize / hit5000x);
            outFile.WriteLine("{0,-35:s}{1,-35:n0}", "Wins over 10000x Bet Odds", sampleSize / hit10000x);
            outFile.WriteLine();
            outFile.WriteLine();
            outFile.WriteLine("{0,-15:s}{1,-25:s}{2,-25:s}{3,-25:s}{4,-25:s}{5,-25:s}", "Range", "RTP", "Hit Rate", "Win", "Hits", "Cumulative Win");
            outFile.WriteLine("{0,-15:s}{1,-25:P3}{2,-25:P2}{3,-25:n0}{4,-25:n0}{5,-25:n0}", (bounds_xBet[0] + "x"), ((winData[0]) / totalWagers), ((hitData[0]) / sampleSize), (winData[0]), hitData[0], winData[0]);

            double winTill = 0, hitTill = hitData[0];
            for (int i = 0; i < bounds_xBet.Length - 1; i++)
            {
                outFile.WriteLine("{0,-15:s}{1,-25:P3}{2,-25:P2}{3,-25:n0}{4,-25:n0}{5,-25:n0}", (bounds_xBet[i] + "x-" + bounds_xBet[i + 1] + "x"), ((winData[i + 1] - winData[i]) / totalWagers), ((hitData[i + 1] - hitData[i]) / sampleSize), (winData[i + 1] - winData[i]), hitData[i + 1] - hitData[i], (winData[i + 1]));
                winTill += winData[i + 1];
                hitTill += hitData[i + 1];
            }
            outFile.WriteLine();
            outFile.WriteLine();
            outFile.WriteLine("{0,-15:s}{1,-25:s}", "PayID", "Hits");
            outFile.WriteLine();

            foreach (var Key in paylist1)
            {
                outFile.WriteLine("{0,-15}{1,-25:n0} ", Key, data[Key]);
            }
            outFile.Close();
        }

    }
}
