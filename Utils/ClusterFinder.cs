using System.Collections.Generic;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */
namespace MathSim23
{
    public class ClusterFinder
    {
        public PayoutDataHelper payoutData;
        protected int reelsNum = 0;
        protected int linesNum = 0;

        protected List<List<bool>> visited;

        public ClusterFinder(int reels, int lines, PayoutDataHelper payoutData)
        {
            this.reelsNum = reels;
            this.linesNum = lines;
            this.payoutData = payoutData;
        }

        protected bool IsSafe(List<List<int>> symbols, int reel, int line, int id, List<List<bool>> visited)
        {
            return (line >= 0) && (line < linesNum) && (reel >= 0) && (reel < reelsNum) && ((symbols[reel][line] == id || symbols[reel][line] == 2) && !visited[reel][line]);
        }

        protected void DFS(List<List<int>> symbols, int reel, int line, int id, List<List<bool>> visited, List<List<int>> groups)
        {
            List<int> reelOffset = new List<int>() { -1, 0, 1, 0 };
            List<int> lineOffset = new List<int>() { 0, -1, 0, 1 };

            visited[reel][line] = true;
            int position = line * reelsNum + reel;
            groups[groups.Count - 1].Add(position);

            for (int k = 0; k < 4; ++k)
                if (IsSafe(symbols, reel + reelOffset[k], line + lineOffset[k], id, visited))
                    DFS(symbols, reel + reelOffset[k], line + lineOffset[k], id, visited, groups);
        }
        /// <summary>
        /// Method used to find island for particular symbol Id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="symbols"></param>
        /// <param name="workingLevel"></param>
        /// <returns></returns>
        public List<List<int>> FindFor(int id, List<List<int>> symbols, int workingLevel)
        {
            List<List<int>> groups = new List<List<int>>();
            groups.Add(new List<int>());

            List<List<bool>> visited = new List<List<bool>>();

            int reel = 0;
            int line = 0;

            for (reel = 0; reel < reelsNum; reel++)
            {
                visited.Add(new List<bool>());
                for (line = 0; line < linesNum; line++)
                {
                    visited[reel].Add(false);
                }
            }

            for (reel = 0; reel < reelsNum; ++reel)
            {
                for (line = 0; line < linesNum; ++line)
                    if (symbols[reel][line] == id && !visited[reel][line])
                    {
                        DFS(symbols, reel, line, id, visited, groups);
                        groups.Add(new List<int>());
                    }
            }

            List<List<int>> result = new List<List<int>>();
            for (reel = 0; reel < groups.Count; reel++)
            {
                if (groups[reel].Count >= payoutData.GetMinSymbolCount(workingLevel))
                {
                    result.Add(groups[reel]);
                }
            }

            return result;
        }
    }
}