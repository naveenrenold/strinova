namespace Strinova.Model
{
    public class DPS(Damage damage, int ROF, double stringifiedMultiplier = 1)
    {
        public int DPSatHead10 { get; set; } = CalcDPS(damage.DamageatHead10, ROF, stringifiedMultiplier);
        public int DPSatBody10 { get; set; } = CalcDPS(damage.DamageatBody10, ROF, stringifiedMultiplier);
        public int DPSatLeg10 { get; set; } = CalcDPS(damage.DamageatLeg10, ROF, stringifiedMultiplier);
        public int DPSatHead30 { get; set; } = CalcDPS(damage.DamageatHead30, ROF, stringifiedMultiplier);
        public int DPSatBody30 { get; set; } = CalcDPS(damage.DamageatBody30, ROF, stringifiedMultiplier);
        public int DPSatLeg30 { get; set; } = CalcDPS(damage.DamageatLeg30, ROF, stringifiedMultiplier);
        public int DPSatHead50 { get; set; } = CalcDPS(damage.DamageatHead50, ROF, stringifiedMultiplier);
        public int DPSatBody50 { get; set; } = CalcDPS(damage.DamageatBody50, ROF, stringifiedMultiplier);
        public int DPSatLeg50 { get; set; } = CalcDPS(damage.DamageatLeg50, ROF, stringifiedMultiplier);
        private static int CalcDPS(int damageAtRange, int ROF, double stringifiedMultiplier = 1)
        {
            return (int)(damageAtRange * ROF / 600 * stringifiedMultiplier);
        }
        public override string ToString()
        {
            return $"Time to Kill at 10 range Head is {DPSatHead10} \n" +
            $"Time to Kill at 30 range Head is {DPSatHead30} \n" +
            $"Time to Kill at 50 range Head is {DPSatHead50} \n" +
            $"Time to Kill at 10 range Body is {DPSatBody10} \n" +
            $"Time to Kill at 30 range Body is {DPSatBody30} \n" +
            $"Time to Kill at 50 range Body is {DPSatBody50} \n" +
            $"Time to Kill at 10 range Leg is {DPSatLeg10} \n" +
            $"Time to Kill at 30 range Leg is {DPSatLeg30} \n" +
            $"Time to Kill at 50 range Leg is {DPSatLeg50}\n";
        }
    }
}