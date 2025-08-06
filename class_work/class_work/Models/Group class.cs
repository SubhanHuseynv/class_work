using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_work.Models
{
    internal class Group_class
    {
        private string _name;
        private int _grouplimit;


        public string Name
        {
            get { return _name; }
            set
            {
                _name = value.Trim();
            }

        }
        public int GroupLimit
        {
            get { return _grouplimit; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    _grouplimit = value;
                }
            }
        }





        public Group_class(string name,int grouplimit)
        {
            Name = name;
            GroupLimit = grouplimit;
        }




    }

}
