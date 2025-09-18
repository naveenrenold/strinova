namespace Strinova.Model
{
    public class Agent
    {
        public required string Name { get; set; }
        public Weapon? Weapon { get; set; }
        public int Armor { get; set; }
        public int ArmorRegen { get; set; }
        public int MovementSpeed { get; set; }
        public int StringifiedMovementSpeed { get; set; }
        public int StringifiedDamageReduction { get; set; }
        public int HP { get; set; }
        public int HPRegenAmount { get; set; }
    }
}