using LabAPI.Core.Plugins;
using System.ComponentModel;

namespace MaggotRebalance
{
    public class Config2
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;

        [Description("Multiplier for Human Stamina Usage (0.5 = half drain/run longer, 2.0 = double drain/run shorter).")]
        public float HumanUsageMultiplier { get; set; } = 0.5f;

        [Description("Multiplier for Human Stamina Regeneration (2.0 = recovers twice as fast).")]
        public float HumanRegenMultiplier { get; set; } = 1.5f;

        [Description("Multiplier for SCP Stamina Usage.")]
        public float ScpUsageMultiplier { get; set; } = 1.0f;

        [Description("Multiplier for SCP Stamina Regeneration.")]
        public float ScpRegenMultiplier { get; set; } = 1.0f;
    }
}