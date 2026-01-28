using System.Collections.Generic;
using System.ComponentModel;
using PlayerRoles;

namespace MaggotRebalance
{
    public class Config
    {
        public bool IsEnabled { get; set; } = true;

        [Description("Settings for Human roles (Class-D, Scientist, MTF, Chaos).")]
        public int HumanHealth { get; set; } = 166;
        public float HumanStaminaRegenRate { get; set; } = 2.0f;
        public float HumanStaminaDrainRate { get; set; } = 0.5f;

        [Description("Settings for SCP roles. Roles not in this list will use their game defaults. HP,SRate,Shield,SCD")]
        public Dictionary<RoleTypeId, int> ScpHealthValues { get; set; } = new Dictionary<RoleTypeId, int>
        {
            { RoleTypeId.Scp173, 1000 },
            { RoleTypeId.Scp049, 1500 },
            { RoleTypeId.Scp096, 2000 },
            { RoleTypeId.Scp106, 1666},
            { RoleTypeId.Scp939, 1666},
            { RoleTypeId.Scp3114, 1000 },
        };
        public Dictionary<RoleTypeId, float> ScpRateValues { get; set; } = new Dictionary<RoleTypeId, float>
            {
            { RoleTypeId.Scp173, 0.5f },
            { RoleTypeId.Scp049, 0.5f },
            { RoleTypeId.Scp096, 0.5f },
            { RoleTypeId.Scp106, 0.5f },
            { RoleTypeId.Scp939, 0.5f },
            { RoleTypeId.Scp3114, 0.5f },
        };
        public Dictionary<RoleTypeId, int> ScpShieldValues { get; set; } = new Dictionary<RoleTypeId, int>
            {
            { RoleTypeId.Scp173, 200 },
            { RoleTypeId.Scp049, 200 },
            { RoleTypeId.Scp096, 200 },
            { RoleTypeId.Scp106, 200 },
            { RoleTypeId.Scp939, 200 },
            { RoleTypeId.Scp3114, 200 },
        };
        public Dictionary<RoleTypeId, int> ScpCDValues { get; set; } = new Dictionary<RoleTypeId, int>
            {
            { RoleTypeId.Scp173, 8 },
            { RoleTypeId.Scp049, 8 },
            { RoleTypeId.Scp096, 8 },
            { RoleTypeId.Scp106, 8 },
            { RoleTypeId.Scp939, 8 },
            { RoleTypeId.Scp3114, 10 },
        };


        [Description("Stamina multipliers for SCPs that use stamina (like 939 or 173).")]
        public float ScpStaminaRegenRate { get; set; } = 0.5f;
        public float ScpStaminaDrainRate { get; set; } = 1.2f;

    }
}