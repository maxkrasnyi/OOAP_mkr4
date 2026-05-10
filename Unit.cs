using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP_mkr4
{
    public class Unit
    {
        private IScenarioStrategy _currentStrategy;

        public Unit(){}

        public void SetScenario(IScenarioStrategy strategy)
        {
            this._currentStrategy = strategy;
        }

        public bool TrySurvive(string artifact1, string artifact2)
        {
            if (this._currentStrategy != null)
            {
                return this._currentStrategy.ValidateArtifacts(artifact1, artifact2);
            }
            return false;
        }
    }
}
