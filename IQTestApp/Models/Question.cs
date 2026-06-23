using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQTestApp.Models
{
    public class Question
    {
        public int ID { get; set; }
        public string Text { get; set; }
        public string Type { get; set; } // 'MCQ' or 'FQ' or 'TF'
        public string Options { get; set; } // MCQ options (A,B,C,D)
        public string CorrectAnswer { get; set; }
    }
}
