namespace pacman_IvanovNI_2_41.buffs
{
    public class ExtraLifeBuff : Buff
    {
        public ExtraLifeBuff() : base("неуязвимость на 10 секунд", "Добавляет 1 жизнь и неуязвимость на 10 секунд") { }

        public override void Apply(MainWindow game)
        {
            game.ActivateInvincibility();
            game.ShowBuffText(Name);
        }

        public override void Revert(MainWindow game) { }
    }
}