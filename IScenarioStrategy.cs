using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP_mkr4
{
    public interface IScenarioStrategy
    {
        string GetDescription();
        bool ValidateArtifacts(string artifact1, string artifact2);
    }
}
