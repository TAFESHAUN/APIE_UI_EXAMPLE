using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace APIE_UI_Example
{
    public class Student : Person
    {
        public Enrolment Enrolment
        {
            get => default;
            set
            {
            }
        }
        
        //MVP first pass - CSV data, hard coded Mix of both
        public Student()
        {
            
        }

        //Polish to my MVP - 2nd pass > Updating it set DB information comming in
        public Student(Enrolment enrolment) // Repo databaseRepo
        {
            Enrolment = enrolment;
        }
    }
}