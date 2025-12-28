using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace pacman_IvanovNI_2_41.buffs
{
    public class DoubleScoreBuff : Buff
    {
        private int scoreBuff = 1;
        public DoubleScoreBuff() : base("2X получение очков на 7 сек.", "Добавляет 2Х получение очков на 7 секунд") { }
        public override void Apply(MainWindow game)
        {
            scoreBuff = game.GetScoreMultiplier() * 2;
            game.SetScoreMultiplier(scoreBuff);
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
            public override void Revert(MainWindow game) { game.SetScoreMultiplier(scoreBuff / 2); }
    }
}
