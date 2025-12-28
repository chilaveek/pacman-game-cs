using pacman_IvanovNI_2_41;
using pacman_IvanovNI_2_41.buffs;

public static class BuffGenerator
{
    private static readonly List<Buff> buffs = new()
    {
        //new ExtraLifeBuff(),
        //new SpeedBuff(),
        //new SpeedDebuff(),
        new DoubleScoreBuff()
    };

    public static Buff GetRandomBuff()
    {
        var rnd = new Random();
        return buffs[rnd.Next(buffs.Count)];
    }
}
