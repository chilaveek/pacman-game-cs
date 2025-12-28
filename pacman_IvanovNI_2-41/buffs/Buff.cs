namespace pacman_IvanovNI_2_41.buffs
{
    public abstract class Buff
    {
        public string Name { get; }
        public string Description { get; }

        protected Buff(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public abstract void Apply(MainWindow game);
        public abstract void Revert(MainWindow game);
    }
}