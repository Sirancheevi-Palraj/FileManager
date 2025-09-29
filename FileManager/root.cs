using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileManager
{
    internal class root
    {
    }
    public class Rule
    {
        public string TargetFolder { get; set; }
        public string[] Patterns { get; set; }
    }

    public class Config
    {
        public string BaseFolder { get; set; }
        public List<Rule> Rules { get; set; }
    }

}
