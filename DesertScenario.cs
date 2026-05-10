using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP_mkr4
{
    public class DesertScenario : IScenarioStrategy
    {
        public string GetDescription()
        {
            return "ПЕКЕЛЬНА ПУСТЕЛЯ: Спека забирає сили. Треба швидко бігти або мати запас води.";
        }

        public bool ValidateArtifacts(string artifact1, string artifact2)
        {
            if (artifact1 == "Пляшка" || artifact1 == "Чоботи")
            {
                return true;
            }
            if (artifact2 == "Пляшка" || artifact2 == "Чоботи")
            {
                return true;
            }
            return false;
        }
    }
}
