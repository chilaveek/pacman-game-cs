using System.Windows.Threading;

namespace pacman_IvanovNI_2_41.buffs
{
    public class SpeedDebuff : Buff
    {
        private float newSpeed;
        public SpeedDebuff() : base("Гнилой фрукт :( 2/3 скорости на 7 сек.", "-1/3 к скорости на 7 секунд") { }
        public override void Apply(MainWindow game)
        {
            newSpeed = game.GetPacmanSpeed() * 2 / 3;
            game.SetPacmanSpeed(newSpeed);
            game.ShowBuffText(Name);

            DispatcherTimer timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(7)
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                Revert(game);
            };
            timer.Start();
        }
        public override void Revert(MainWindow game) { game.SetPacmanSpeed(newSpeed * 3/2); }
    }
}
