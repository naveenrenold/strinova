namespace Strinova.Model
{
    public class TimeToKill(Damage damage, int ROF)
    {
        public int TimeToKillatHead10 { get; set; } = CalcTimeToKill(damage.DamageatHead10, ROF);
        public int TimeToKillatBody10 { get; set; } = CalcTimeToKill(damage.DamageatBody10, ROF);
        public int TimeToKillatLeg10 { get; set; } = CalcTimeToKill(damage.DamageatLeg10, ROF);
        public int TimeToKillatHead30 { get; set; } = CalcTimeToKill(damage.DamageatHead30, ROF);
        public int TimeToKillatBody30 { get; set; } = CalcTimeToKill(damage.DamageatBody30, ROF);
        public int TimeToKillatLeg30 { get; set; } = CalcTimeToKill(damage.DamageatLeg30, ROF);
        public int TimeToKillatHead50 { get; set; } = CalcTimeToKill(damage.DamageatHead50, ROF);
        public int TimeToKillatBody50 { get; set; } = CalcTimeToKill(damage.DamageatBody50, ROF);
        public int TimeToKillatLeg50 { get; set; } = CalcTimeToKill(damage.DamageatLeg50, ROF);
        private static int CalcTimeToKill(int damageAtRange, int ROF)
        {
            return damageAtRange * ROF / 600;
        }
        public override string ToString()
        {
            return $"Time to Kill at 10 range Head is {TimeToKillatHead10}" +
            $"Time to Kill at 30 range Head is {TimeToKillatHead30}" +
            $"Time to Kill at 50 range Head is {TimeToKillatHead50}" +
            $"Time to Kill at 10 range Body is {TimeToKillatBody10}" +
            $"Time to Kill at 30 range Body is {TimeToKillatBody30}" +
            $"Time to Kill at 50 range Body is {TimeToKillatBody50}" +
            $"Time to Kill at 10 range Leg is {TimeToKillatLeg10}" +
            $"Time to Kill at 30 range Leg is {TimeToKillatLeg30}" +
            $"Time to Kill at 50 range Leg is {TimeToKillatLeg50}";
        }
    }
}