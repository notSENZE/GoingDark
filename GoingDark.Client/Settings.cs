using BepInEx.Configuration;

namespace GoingDark.Client
{
    internal enum BlackoutMode
    {
        Permanent,
        RaidStartEvent,
        MidRaidEvent
    }

    internal static class Settings
    {
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<BlackoutMode> Mode;
        internal static ConfigEntry<int> EventChance;
        internal static ConfigEntry<float> EarliestEventMinute;
        internal static ConfigEntry<float> LatestEventMinute;
        internal static ConfigEntry<float> EventSoundVolume;
        internal static ConfigEntry<bool> StreetsEnabled;
        internal static ConfigEntry<bool> GroundZeroEnabled;
        internal static ConfigEntry<bool> InterchangeEnabled;
        internal static ConfigEntry<bool> ReserveEnabled;
        internal static ConfigEntry<bool> FactoryEnabled;
        internal static ConfigEntry<bool> CustomsEnabled;
        internal static ConfigEntry<bool> LighthouseEnabled;
        internal static ConfigEntry<bool> BotReactionsEnabled;
        internal static ConfigEntry<bool> BotEquipmentResponseEnabled;
        internal static ConfigEntry<int> UnaidedBotVisionPercent;
        internal static ConfigEntry<int> UnaidedBotRecognitionPercent;

        internal static void Bind(ConfigFile config)
        {
            Enabled = config.Bind(
                "1. General",
                "Enabled",
                true,
                "Enable Going Dark in supported raids.");

            Mode = config.Bind(
                "2. Events",
                "Blackout Mode",
                BlackoutMode.MidRaidEvent,
                "Blackouts can start between 20:00 and 06:00. Permanent always applies. RaidStartEvent rolls at a night raid start. MidRaidEvent rolls for a delayed blackout.");

            EventChance = config.Bind(
                "2. Events",
                "Event Chance Percent",
                30,
                new ConfigDescription(
                    "Chance for a blackout in either event mode. Permanent mode ignores this setting.",
                    new AcceptableValueRange<int>(0, 100)));

            EarliestEventMinute = config.Bind(
                "2. Events",
                "Earliest Mid-Raid Minute",
                7f,
                new ConfigDescription(
                    "Minimum delay in real minutes. The countdown starts at raid start or when night begins, whichever comes later.",
                    new AcceptableValueRange<float>(0f, 60f)));

            LatestEventMinute = config.Bind(
                "2. Events",
                "Latest Mid-Raid Minute",
                15f,
                new ConfigDescription(
                    "Maximum delay in real minutes. The countdown starts at raid start or when night begins, whichever comes later.",
                    new AcceptableValueRange<float>(0f, 60f)));

            EventSoundVolume = config.Bind(
                "2. Events",
                "Mid-Raid Sound Volume",
                0.1f,
                new ConfigDescription(
                    "Volume of the Hideout generator shutdown sound. Set to 0 to mute it.",
                    new AcceptableValueRange<float>(0f, 1f)));

            StreetsEnabled = config.Bind(
                "2. Maps",
                "Streets of Tarkov",
                true,
                "Apply the blackout on Streets of Tarkov.");

            GroundZeroEnabled = config.Bind(
                "2. Maps",
                "Ground Zero",
                true,
                "Apply the blackout on both Ground Zero level variants.");

            InterchangeEnabled = config.Bind(
                "2. Maps",
                "Interchange",
                true,
                "Apply the blackout on Interchange.");

            ReserveEnabled = config.Bind(
                "2. Maps",
                "Reserve",
                true,
                "Apply the blackout on Reserve without disabling extraction mechanics.");

            FactoryEnabled = config.Bind(
                "2. Maps",
                "Factory",
                true,
                "Apply the blackout on the night version of Factory.");

            CustomsEnabled = config.Bind(
                "2. Maps",
                "Customs",
                true,
                "Apply the blackout on Customs.");

            LighthouseEnabled = config.Bind(
                "2. Maps",
                "Lighthouse",
                true,
                "Apply the blackout on Lighthouse.");

            BotReactionsEnabled = config.Bind(
                "3. Bot Reactions",
                "Bots React to Blackout",
                true,
                "Reduce unaided bot vision and recognition in dark areas while a blackout is active.");

            BotEquipmentResponseEnabled = config.Bind(
                "3. Bot Reactions",
                "Bots Use Night Vision and Lights",
                true,
                "Let bots use equipped night vision or weapon lights when the blackout leaves them in darkness.");

            UnaidedBotVisionPercent = config.Bind(
                "3. Bot Reactions",
                "Unaided Vision Distance Percent",
                55,
                new ConfigDescription(
                    "Maximum bot vision distance without active night vision during a blackout.",
                    new AcceptableValueRange<int>(10, 100)));

            UnaidedBotRecognitionPercent = config.Bind(
                "3. Bot Reactions",
                "Unaided Recognition Speed Percent",
                55,
                new ConfigDescription(
                    "Bot recognition speed without active night vision during a blackout.",
                    new AcceptableValueRange<int>(10, 100)));
        }
    }
}
