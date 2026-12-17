using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mikulas_pimp_simulator
{
    internal class Model
    {
        private string _filename = "reindeer.txt";
        public List<string> LoadReindeers()
        {
            return File.ReadAllLines(_filename).ToList();
        }
        public void SaveReindeeers(List<string> lista)
        {
            File.WriteAllLines(_filename,lista);
        }
    }
}
