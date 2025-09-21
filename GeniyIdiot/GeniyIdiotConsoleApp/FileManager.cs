using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeniyIdiotConsoleApp
{
    public class FileManager
    {
        public void SaveFile(string filename, List<string> strings)
        {
            var writer = new StreamWriter (filename, true, Encoding.UTF8);
            strings.ForEach (writer.WriteLine);
            writer.Close();
        }
        public void GetDataFile(string filename)
        {
            var reader = new StreamReader(filename, Encoding.UTF8);
            while(!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                Console.WriteLine(line);
            }
            reader.Close();
        }
    }
}
