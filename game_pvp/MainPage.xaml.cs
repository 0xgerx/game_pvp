namespace game_pvp
{
    public partial class MainPage : ContentPage
    {
        private Player player;
        private Monster monster;
        private Random rnd = new Random();

        public MainPage()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void Attack_Clicked(object sender, EventArgs e)
        {
            if (!Alive()) return;
            int dmg = player.GetAttackDamage(rnd);
            monster.TakeDamage(dmg);
            Log("Игрок бьёт на " + dmg);
            if (!monster.IsAlive) { Finish("Победа!"); return; }
            MonsterTurn();
            if (!player.IsAlive) { Finish("Поражение!"); return; }
            RefreshUI();
        }

        private void Heal_Clicked(object sender, EventArgs e)
        {
            if (!Alive()) return;
            player.Heal(player.HealAmount);
            Log("+" + player.HealAmount + " HP игроку");
            MonsterTurn();
            if (!player.IsAlive) { Finish("Поражение!"); return; }
            RefreshUI();
        }

        private void Special_Clicked(object sender, EventArgs e)
        {
            if (!Alive()) return;
            if (player.SpecialUsed) { SpecialBtn.IsEnabled = false; return; }

            int baseDmg = player.GetAttackDamage(rnd);
            int dmg = player.UseSpecial(baseDmg);
            monster.TakeDamage(dmg);
            Log("СПЕЦАТАКА: " + dmg);
            SpecialBtn.IsEnabled = false;

            if (!monster.IsAlive) { Finish("Победа!"); return; }
            MonsterTurn();
            if (!player.IsAlive) { Finish("Поражение!"); return; }
            RefreshUI();
        }

        private void NewGame_Clicked(object sender, EventArgs e) => StartNewGame();

        private void StartNewGame()
        {
            player = new Player("Игрок", 100, 8, 14, healAmount: 15, specialMultiplier: 2);
            monster = new Monster("Монстр", 90, 6, 12);
            LogLabel.Text = "Бой начат...";
            RefreshUI(initial: true);
        }

        private void MonsterTurn()
        {
            int dmg = monster.GetAttackDamage(rnd);
            player.TakeDamage(dmg);
            Log("Монстр бьёт на " + dmg);
        }

        private bool Alive() => player.IsAlive && monster.IsAlive;

        private void Finish(string msg)
        {
            Log(msg);
            AttackBtn.IsEnabled = false;
            HealBtn.IsEnabled = false;
            SpecialBtn.IsEnabled = false;
            RefreshUI();
        }

        private void RefreshUI(bool initial = false)
        {
            PlayerHpText.Text = $"HP: {player.Hp} / {player.MaxHp}";
            MonsterHpText.Text = $"HP: {monster.Hp} / {monster.MaxHp}";
            PlayerHpBar.Progress = (double)player.Hp / Math.Max(1, player.MaxHp);
            MonsterHpBar.Progress = (double)monster.Hp / Math.Max(1, monster.MaxHp);

            bool canAct = Alive();
            AttackBtn.IsEnabled = canAct;
            HealBtn.IsEnabled = canAct;
            SpecialBtn.IsEnabled = canAct && !player.SpecialUsed;

            if (initial)
            {
                AttackBtn.IsEnabled = true;
                HealBtn.IsEnabled = true;
                SpecialBtn.IsEnabled = true;
            }
        }

        private void Log(string text)
        {
            if (string.IsNullOrWhiteSpace(LogLabel.Text)) LogLabel.Text = text;
            else LogLabel.Text += Environment.NewLine + text;
        }
    }
}
