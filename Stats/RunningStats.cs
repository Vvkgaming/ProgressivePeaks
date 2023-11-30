using System;
using System.Collections.Generic;
using System.Linq;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */

namespace MathSim23
{
    public class RunningStats
    {
        public double[] bounds_xBet;
        public double[] bounds;
        private long m_n;
        private long m_notZero;
        private double m_oldM;
        private double m_newM;
        private double m_oldS;
        private double m_newS;
        private double m_sum;
        private double m_max;
        private double[] m_hitsHist = new double[36];
        private double[] m_paysHist = new double[36];
        public RunningStats(double bet, CustomServerDI dep)
        {
            bounds_xBet = dep.bounds_xBet;
            this.m_n = 0;
            bounds = new double[bounds_xBet.Length];
            for (int i = 0; i < bounds.Length; i++)
            {
                bounds[i] = bet * bounds_xBet[i];
            }
        }
        public void Clear()
        {
            m_n = 0;
            m_sum = 0;
            m_notZero = 0;
        }
        public void Push(double x, Dictionary<double, double> Payhistdata, double hits)
        {
            m_n++;
            m_sum += x;

            // See Knuth TAOCP vol 2, 3rd edition, page 232
            if (m_n == 1)
            {
                m_oldM = m_newM = x;
                m_oldS = 0.0;
                m_max = x;
            }
            else
            {
                m_newM = m_oldM + (x - m_oldM) / m_n;
                m_newS = m_oldS + (x - m_oldM) * (x - m_newM);

                // set up for next iteration
                m_oldM = m_newM;
                m_oldS = m_newS;
                if (x > m_max) { m_max = x; }
            }

            if (x > 0)
                m_notZero++;

            //save histogram data


            if (!Payhistdata.ContainsKey(x))
            {
                Payhistdata.Add(x, hits);
            }
            else
            {
                Payhistdata[x] += hits;

            }


        }
        public void Push(double x, bool useBounds)
        {
            m_n++;
            m_sum += x;

            // See Knuth TAOCP vol 2, 3rd edition, page 232
            if (m_n == 1)
            {
                m_oldM = m_newM = x;
                m_oldS = 0.0;
                m_max = x;
            }
            else
            {
                m_newM = m_oldM + (x - m_oldM) / m_n;
                m_newS = m_oldS + (x - m_oldM) * (x - m_newM);

                // set up for next iteration
                m_oldM = m_newM;
                m_oldS = m_newS;
                if (x > m_max) { m_max = x; }
            }

            if (x > 0)
                m_notZero++;

            //save histogram data
            for (int i = 0; i < bounds.Count() - 1; i++)
            {
                if (x >= bounds[i] && x < bounds[i + 1])
                {
                    m_hitsHist[i]++;
                    m_paysHist[i] += (int)x;
                }
            }
        }

        public void Push(double x)
        {
            m_n++;
            m_sum += x;

            // See Knuth TAOCP vol 2, 3rd edition, page 232
            if (m_n == 1)
            {
                m_oldM = m_newM = x;
                m_oldS = 0.0;
                m_max = x;
            }
            else
            {
                m_newM = m_oldM + (x - m_oldM) / m_n;
                m_newS = m_oldS + (x - m_oldM) * (x - m_newM);

                // set up for next iteration
                m_oldM = m_newM;
                m_oldS = m_newS;
                if (x > m_max) { m_max = x; }
            }

            if (x > 0)
                m_notZero++;
        }

        public long Count()
        {
            return m_n;
        }

        public long HitFreq()
        {
            return m_notZero;
        }

        public double Max()
        {
            return (m_n > 0) ? m_max : 0.0;
        }

        public double Sum()
        {
            return (m_n > 0) ? m_sum : 0.0;
        }

        public double Mean()
        {
            return (m_n > 0) ? m_newM : 0.0;
        }

        public double Variance()
        {
            return ((m_n > 1) ? m_newS / (m_n - 1) : 0.0);
        }

        public double StandardDeviation()
        {
            return Math.Sqrt(Variance());
        }

        public double[] HitsHistogram()
        {
            return m_hitsHist;
        }

        public double[] PaysHistogram()
        {
            return m_paysHist;
        }


    }

}
