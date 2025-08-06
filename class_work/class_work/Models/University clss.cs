using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_work.Models
{
    internal class University_clss
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value.Trim(); }
        }
        public University_clss(string name)
        {
            Name = name;
        }
    }
}
