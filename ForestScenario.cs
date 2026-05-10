using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP_mkr4
{
    public class ForestScenario : IScenarioStrategy
    {
        public string GetDescription()
        {
            return "ТЕМНИЙ ЛІС: Густі хащі та непроглядна темрява. Потрібно якось прорубати шлях або пройти непомітно.";
        }

        public bool ValidateArtifacts(string artifact1, string artifact2)
        {
            if (artifact1 == "Сокира" || artifact1 == "Накидка")
            {
                return true;
            }
            if (artifact2 == "Сокира" || artifact2 == "Накидка")
            {
                return true;
            }
            return false;
        }
    }
}
