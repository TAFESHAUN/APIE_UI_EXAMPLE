using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIE_UI_Example
{
    public class Enrolment
    {
        public string StudentName { get; set; }

        public List<string> Subjects { get; set; }

        public string GetInfo()
        {
            return $"Student: {StudentName}, Subjects: {string.Join(", ", Subjects)}";
        }

        //Less of a return string and make actually find the current drop
        //Selected drop down = an actual subject we have
        public string GetCurrentClass(string selected)
        {
            return $"Drop down selected classs: {selected}";
        }
    }
}
