namespace Strinova.Model
{
    public class Weapon
    {
        public required string WeaponName { get; set; }
        public string? Agent { get; set; }
        public Damage? Damage { get; set; }
        public int RateOfFire { get; set; }
        public int ADSSpeed { get; set; }
        public int Accuracy { get; set; }
        public int Handling { get; set; }
        public int MagazineCapacity { get; set; }
        public int ReloadSpeed { get; set; }
        public int ChargingSpeed { get; set; }
        public int StringifiedDamage { get; set; }

    }
}