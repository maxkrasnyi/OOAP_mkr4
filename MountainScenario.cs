using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP_mkr4
{
    public class MountainScenario : IScenarioStrategy
    {
        public string GetDescription()
        {
            return "ВИСОКІ ГОРИ: Стрімкі скелі. Без спеціального спорядження тут не пройти.";
        }

        public bool ValidateArtifacts(string artifact1, string artifact2)
        {
            if (artifact1 == "Мотузка" || artifact1 == "Крюк")
            {
                return true;
            }
            if (artifact2 == "Мотузка" || artifact2 == "Крюк")
            {
                return true;
            }
            return false;
        }
    }
}
