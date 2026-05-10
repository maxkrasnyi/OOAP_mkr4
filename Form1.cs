namespace OOAP_mkr4
{
    public partial class Form1 : Form
    {
        private Unit _playerUnit;
        private int _currentStage;
        private IScenarioStrategy _firstStageScenario;
        private IScenarioStrategy _currentScenario;
        private Random _randomizer;

        public Form1()
        {
            InitializeComponent();
            this._playerUnit = new Unit();
            this._randomizer = new Random();
            this._currentStage = 0;

            lblStatus.Text = "Вітаємо у грі! Натисніть 'Почати гру'.";
            btnAction.Text = "Почати гру";
        }

        private IScenarioStrategy GetRandomScenario(IScenarioStrategy excludeScenario)
        {
            IScenarioStrategy picked = null;
            bool isDifferent = false;

            while (isDifferent == false)
            {
                int index = this._randomizer.Next(0, 4);

                if (index == 0)
                {
                    picked = new ForestScenario();
                }
                else if (index == 1)
                {
                    picked = new RiverScenario();
                }
                else if (index == 2)
                {
                    picked = new MountainScenario();
                }
                else if (index == 3)
                {
                    picked = new DesertScenario();
                }

                if (excludeScenario == null)
                {
                    isDifferent = true;
                }
                else if (picked.GetType() != excludeScenario.GetType())
                {
                    isDifferent = true;
                }
            }

            return picked;
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (this._currentStage == 0)
            {
                this._currentStage = 1;
                this._firstStageScenario = GetRandomScenario(null);
                this._currentScenario = this._firstStageScenario;

                this._playerUnit.SetScenario(this._currentScenario);

                lblStatus.Text = "ЕТАП 1\r\n" + this._currentScenario.GetDescription() + "\r\nОберіть 2 артефакти та натисніть 'Далі'.";
                btnAction.Text = "Далі";
                return;
            }

            string art1 = "";
            if (cmbArtifact1.SelectedItem != null)
            {
                art1 = cmbArtifact1.SelectedItem.ToString();
            }

            string art2 = "";
            if (cmbArtifact2.SelectedItem != null)
            {
                art2 = cmbArtifact2.SelectedItem.ToString();
            }

            bool isSuccess = this._playerUnit.TrySurvive(art1, art2);

            if (isSuccess == false)
            {
                lblStatus.Text = "ПОРАЗКА!\r\nВаші артефакти не підходять для цієї локації. Юніт загинув.\r\nНатисніть кнопку, щоб спробувати ще раз.";
                this._currentStage = 0;
                btnAction.Text = "Почати заново";
                return;
            }

            if (this._currentStage == 1)
            {
                this._currentStage = 2;
                this._currentScenario = GetRandomScenario(this._firstStageScenario);
                this._playerUnit.SetScenario(this._currentScenario);

                lblStatus.Text = "УСПІХ! Ви пройшли першу локацію.\r\nЕТАП 2\r\n" + this._currentScenario.GetDescription() + "\r\nОберіть 2 артефакти та натисніть 'Далі'.";
                btnAction.Text = "Далі";
            }
            else if (this._currentStage == 2)
            {
                lblStatus.Text = "ПЕРЕМОГА!\r\nВи успішно пройшли всі випробування та вибралися живим!";
                this._currentStage = 0;
                btnAction.Text = "Грати знову";
            }
        }
    }
}
