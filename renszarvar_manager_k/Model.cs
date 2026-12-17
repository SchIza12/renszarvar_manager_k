using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace renszarvar_manager_k
{
    internal class Model
    {
        private string _filename = "reindeer.txt";
        public List<string> LoadReindeer()
        {
            return File.ReadAllLines(_filename).ToList();
        }
        public void SaveReindeer(List<string> lista)
        {
            File.WriteAllLines(_filename, lista);
        }
    }
}
