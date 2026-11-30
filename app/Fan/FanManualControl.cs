namespace GHelper.Fan
{
    // Fixed fan speed override. When enabled, the CPU and GPU fan curves are replaced
    // with flat curves, so each fan holds the chosen speed at every temperature.
    public static class FanManualControl
    {
        public const int DEFAULT_STEP = 200;
        public const int MAX_STEP = 10000;

        static readonly byte[] curveTemps = { 30, 40, 50, 60, 70, 80, 90, 100 };

        public static bool IsEnabled() => AppConfig.Is("fan_manual");
        public static void SetEnabled(bool enabled) => AppConfig.Set("fan_manual", enabled ? 1 : 0);

        public static bool IsLinked() => AppConfig.Is("fan_manual_link");
        public static void SetLinked(bool linked) => AppConfig.Set("fan_manual_link", linked ? 1 : 0);

        public static int GetStep()
        {
            int step = AppConfig.Get("fan_manual_step", DEFAULT_STEP);
            return (step >= 1 && step <= MAX_STEP) ? step : DEFAULT_STEP;
        }

        public static void SetStep(int step) => AppConfig.Set("fan_manual_step", step);

        public static int GetMinRpm(AsusFan device) => FanSensorControl.GetFanMin(device) * 100;
        public static int GetMaxRpm(AsusFan device) => FanSensorControl.GetFanMax(device) * 100;

        static string ConfigName(AsusFan device) => "fan_manual_" + (device == AsusFan.GPU ? "gpu" : "cpu");

        public static int GetRpm(AsusFan device)
        {
            int min = GetMinRpm(device);
            int max = GetMaxRpm(device);
            int rpm = AppConfig.Get(ConfigName(device), (min + max) / 2);
            return Math.Clamp(rpm, min, Math.Max(min, max));
        }

        public static void SetRpm(AsusFan device, int rpm) => AppConfig.Set(ConfigName(device), rpm);

        // Same RPM model as the fan curve chart axis: 1% is the lowest spinning speed, 100% is max speed
        public static int RpmToPercent(AsusFan device, int rpm)
        {
            int min = GetMinRpm(device);
            int max = GetMaxRpm(device);
            if (max <= min) return 100;

            double percent = (double)(rpm - min) / (max - min) * 100;
            return Math.Clamp((int)Math.Round(percent), 1, 100);
        }

        public static byte[] GetCurve(AsusFan device)
        {
            byte percent = (byte)RpmToPercent(device, GetRpm(device));

            byte[] curve = new byte[16];
            for (int i = 0; i < 8; i++)
            {
                curve[i] = curveTemps[i];
                curve[i + 8] = percent;
            }
            return curve;
        }
    }
}
