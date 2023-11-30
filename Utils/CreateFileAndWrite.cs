using System;
using System.IO;
/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */
namespace MathSim23
{
    public class TextFileCreation
    {
        public void CreateFileaAndWrite(string data,string txtName)
        {
            string path = @""+txtName + ".txt";

            // This text is added only once to the file.
            if (!File.Exists(path))
            {
                // Create a file to write to.
                File.WriteAllText(path, data);
            }

        }
    }
}