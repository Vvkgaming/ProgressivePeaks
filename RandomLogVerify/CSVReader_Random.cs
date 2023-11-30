
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Xml;
using System.IO;
/*
* Vivek Sharma
* Game Developer
* Dec 2022
*/
public class CSVReader_Random
{
    public List<GameSession> data = new List<GameSession>();
    string[] seperators = new string[] { ";#", ";", "#", ",", ":" };
    public CSVReader_Random()
    {
        double finalWin = 0;
        string txt = File.ReadAllText(@"./CheckRandom/randomLog.txt");
        string[] totalRows = txt.Split('\n');
        for (int i = 449; i < totalRows.Length; i++)//
        {
            GameSession sc = ParseSingleScriptedData(totalRows[i]);
            if (sc != null)
            {
                data.Add(sc);
                finalWin += sc.totalWin;
            }
        }
        Console.WriteLine("data is " + data.Count+" "+ finalWin);
    }

    GameSession ParseSingleScriptedData(string row)
    {
        GameSession temp = new GameSession();
        temp.rounds = new List<Round>();
        string[] columnData = GetSeperatedParts(row, 0);
        columnData[1] = columnData[1].Trim();
        temp.totalWin = double.Parse(columnData[1]);
        string[] roundDatas = GetSeperatedParts(columnData[0], 1);
        if (roundDatas.Length <= 1)
            return null;
        for (int i = 0; i < roundDatas.Length; i++)
        {
            temp.rounds.Add(ParseRoundData(roundDatas[i]));
        }

        return temp;
    }
    /**
     * Method to parse single Round data
     */
    private Round ParseRoundData(string data)
    {
        string[] roundTemp = GetSeperatedParts(data, 2);
        Round rDk = new Round();
        rDk.win = double.Parse(roundTemp[1]);
        string[] internalRoundData = GetSeperatedParts(roundTemp[0], 3);
        rDk.stopPositions = new List<int>();
        rDk.mysteryId = 0;
        for (int j = 0; j < internalRoundData.Length; j++)
        {
            //TODO inside this for loop we willl parse each proterty of one single round either base game or free game or respin
            string[] actualRandos = GetSeperatedParts(internalRoundData[j], 4);
            if (actualRandos[0] == "R")
                rDk.reelSet = int.Parse(actualRandos[1]);
            else if (actualRandos[0] == "B" || actualRandos[0] == "F")
                rDk.stopPositions.Add(int.Parse(actualRandos[1]));
            else if (actualRandos[0] == "M")
                rDk.mysteryId = int.Parse(actualRandos[1]);
        }
        return rDk;
    }

    private string[] GetSeperatedParts(string input, int seperatorIndex)
    {
        input = input.Trim();
        return input.Split(new[] { seperators[seperatorIndex] }, StringSplitOptions.None);
    }


}


