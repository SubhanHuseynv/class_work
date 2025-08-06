
namespace class_work.Models
{
    internal class Student
    {
        private string _name;
        private string _surname;
        private int _age;





        public string Name
        {

            get { return _name; }
            set
            {
                if (IsValidName(value))
                {
                    _name = Capitalize(value);
                }
            }

        }

        public string Surname
        {
            get { return _surname; }
            set
            {
                if (IsValidName(value))
                {
                    _surname =Capitalize(value);
                }
            }
                
                }


        public int Age
        {
            get { return _age; }
            set
            {
                if (value > 10)
                {
                    _age = value;
                }
            }
        }


        public Student(string name,string surname, int age)
        {
            Name = name;
            Surname = surname;
            Age = age;
        }





        public void PrintInfo()
        {
            Console.WriteLine($"Name: {Name}  Surname: {_surname}  Age: {Age}");
        }
        public bool IsValidName(string name)
        {
         
            for (int i = 0; i < name.Length; i++)
            {
              
                if (!char.IsLetter(name[i]))
                {
                    return false;
                }

            }
            return true;
        }

        public string Capitalize(string name)
        {
            //String builderle yazilir
                name=name.ToLower();
                return char.ToUpper(name[0]) + name.Substring(1);
        }


    }

}
