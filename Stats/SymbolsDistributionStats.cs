

using System;
using System.Collections.Generic;
using System.IO;

namespace MathSim23
{
    public class SymbolsDistributionStats
    {
        private string fileName = "";

        private List<List<double>> symbolsRTP = new List<List<double>>();
        private List<List<double>> symbolsHit = new List<List<double>>();
        private string[] symbolsName;
        private int maxWinOAK = 5;
        private double totalWagers = 0;
        private double sampleSize = 0;
        public SymbolsDistributionStats(string postFix, string[] symbolsName, int maxWinOAK)
        {
            this.symbolsName = symbolsName;
            this.maxWinOAK = maxWinOAK;
            fileName = "Symbol_DistributionData_" + postFix + ".txt";
            for (int i = 0; i < symbolsName.Length; i++)
            {
                List<double> aux = new List<double>();
                List<double> aux1 = new List<double>();
                for (int j = 0; j < maxWinOAK; j++)
                {
                    aux.Add(0);
                    aux1.Add(0);
                }
                symbolsRTP.Add(aux);
                symbolsHit.Add(aux1);
            }
        }

        public void PushData(int symbolId, int oakIndex, double win)
        {
            symbolsRTP[symbolId][oakIndex] += win;
            symbolsHit[symbolId][oakIndex]++;
        }

        private void AddOAK(StreamWriter outFile)
        {
            for (int i = 2; i < maxWinOAK; i++)
                outFile.Write("{0,-15:s}", ((i + 1) + "OAK"));
            outFile.WriteLine();
        }

        public void Print(double sampleSize, double totalWagers)
        {
            this.totalWagers = totalWagers;
            this.sampleSize = sampleSize;
            StreamWriter outFile = new StreamWriter(fileName);
            outFile.WriteLine("{0,60:s}", " Symbols RTP");
            outFile.WriteLine();
            outFile.Write("\t");
            AddOAK(outFile);
            FormatInFile(outFile, symbolsRTP, 1);
            outFile.Write("\n\n\n\n");
            outFile.WriteLine("{0,60:s}", " Symbols Hit Count");
            outFile.WriteLine();
            outFile.Write("\t");
            AddOAK(outFile);
            FormatInFile(outFile, symbolsHit, 2);
            outFile.Write("\n\n\n\n");
            outFile.WriteLine("{0,60:s}", " Symbols Odds");
            outFile.WriteLine();
            outFile.Write("\t");
            AddOAK(outFile);
            FormatInFile(outFile, symbolsHit, 3);
            outFile.Close();
        }

        private void FormatInFile(StreamWriter outFile, List<List<double>> data, int index)
        {
            List<double> sumV = new List<double>();
            for (int i = 1; i < symbolsName.Length; i++)
            {
                double sumH = 0;
                outFile.Write(symbolsName[i] + "\t");
                for (int j = 2; j < maxWinOAK; j++)
                {
                    sumH += data[i][j];
                    if (i == 1)
                        sumV.Add(0);
                    sumV[j - 2] += data[i][j];
                    GetPerformValue(index, data[i][j], outFile);
                }
                GetPerformValue(index, sumH, outFile);
                outFile.WriteLine();
            }
            outFile.Write("\t");
            for (int p = 2; p < maxWinOAK; p++)
                GetPerformValue(index, sumV[p - 2], outFile);

        }

        private void GetPerformValue(int operationIndex, double value, StreamWriter outFile)
        {
            switch (operationIndex)
            {
                case 1:
                    outFile.Write("{0,-15:P3}", (value / totalWagers));
                    break;
                case 2:
                    outFile.Write("{0,-15:D}", (int)Math.Round(value));
                    break;
                case 3:
                    outFile.Write("{0,-15:F2}", value == 0 ? 0 : (sampleSize / value));
                    break;
            }
        }
    }
}
