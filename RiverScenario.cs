using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP_mkr4
{
    public class RiverScenario : IScenarioStrategy
    {
        public string GetDescription()
        {
            return "БУРХЛИВА РІЧКА: Сильна течія не дає перепливти. Потрібен магічний поштовх або оберіг.";
        }

        public bool ValidateArtifacts(string artifact1, string artifact2)
        {
            if (artifact1 == "Амулет" || artifact1 == "Посох")
            {
                return true;
            }
            if (artifact2 == "Амулет" || artifact2 == "Посох")
            {
                return true;
            }
            return false;
        }
    }
}
