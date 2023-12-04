using System;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */

namespace MathSim23
{
    class Program
    {
        static string sampleSizeStringParser = "1m";

        static void Main(string[] args)
        {
            Console.Write("Enter number of simulation to run - ");
            sampleSizeStringParser = Console.ReadLine();
            SimulationSingle();
        }

        private static void SimulationSingle()
        {
            try
            {
                #region Game Specific Changes
                //TODO need to change Classes name from Game related Classes
                bool randomLogRequired = false;
                ClusterAdditionalWildsDI dep = new ClusterAdditionalWildsDI();
                ClusterAdditionalWildsRandomLogs rndManager = null;
                if (randomLogRequired)
                {
                    rndManager = new ClusterAdditionalWildsRandomLogs(dep);
                    rndManager.Initialization();
                }
                ClusterAdditionalWilds server = new ClusterAdditionalWilds(dep);

                #endregion
                long sampleSize = server.Validate(sampleSizeStringParser);
                server.InitGame(randomLogRequired, sampleSize);// TODO true means RandomLogRequired 
                server.ParseXLSX();
                long spinCounter = 0;
                //Do Simulation
                DateTime start = DateTime.Now;
                string data = "StartTime :" + start.ToString("h:mm:ss tt") + "\n";
                using (var progress = new ProgressBar())
                {
                    for (long i = 0; i < sampleSize; i++)
                    {
                        spinCounter++;
                        server.CalculateSpinResponse();
                        if (server.IsFreeSpins())
                        {
                            i--;
                            continue;
                        }

                        if ((sampleSize < 100) || (i % (sampleSize / 100)) == 0)
                        {
                            progress.Report(((double)i / sampleSize));
                        }
                        if (i > 10 && i % (sampleSize / 10) == 0)
                            server.PrintPartialRTP(i, sampleSize);
                    }
                }
                data += "EndTime :" + DateTime.Now.ToString("h:mm:ss tt") + "\n";
                var diff = DateTime.Now.Subtract(start);
                data += "Time taken in Sim in minutes " + diff.TotalMinutes + "\n";
                server.DebugLogSheet(sampleSize, data);
                server.PrintHistrogram(sampleSize);
                if (randomLogRequired)
                    rndManager.PrintAllSessions();
                Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                Console.ReadLine();
            }
        }
    }
}
