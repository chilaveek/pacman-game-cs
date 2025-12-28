using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace pacman_IvanovNI_2_41.buffs
{
    public class SpeedBuff : Buff
    {
        private float newSpeed = 0;
        public SpeedBuff() : base("2X скорость на 7 сек.", "Добавляет 2Х скорость на 7 секунд") { }
        public override void Apply(MainWindow game)
        {
            newSpeed = game.GetPacmanSpeed() * 2;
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
        public override void Revert(MainWindow game) { game.SetPacmanSpeed(newSpeed / 2); }
    }
}
