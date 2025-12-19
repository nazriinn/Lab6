using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    public static class ExamHelper
    {
        public static string CheckResult(double? score)
        {
            if (!score.HasValue) return "No exam";
            if (score.Value > 51) return "Failed exam";
            if (score <= 70) return "Kafi";
            if (score <= 90) return "Good";
            if (score < 100) return "Perfect";

            return "Invalid score";


        }

    }
}
