using System.IO;

namespace MathSim23
{
    public class CumulativeBalanceStats
    {
        double cumBalance = 0;
        StreamWriter outFile;
        public void Initialization(string gameName)
        {
            outFile = new StreamWriter("CumulativeBalance_" + gameName + ".txt");
            outFile.WriteLine("{0,-15:s}{1,-25:s}{2,-35:s}", "BET", "WIN", "CUMULATIVE_BAL");
            outFile.WriteLine();
        }
        /// <summary>
        /// used to add Cumulative balance in the file
        /// </summary>
        /// <param name="bet"></param>
        /// <param name="win"></param>
        public void AddSpinBalance(double bet, double win)
        {
            cumBalance += win - bet;
            outFile.WriteLine("{0,-15}{1,-25:n0}{2,-35:n0}", bet,win, cumBalance);
        }

        public void CloseFile()
        {
            outFile.Close();
        }
    }
}
