using LabApi.Features.Wrappers;
using LabApi.Features.Extensions;
using PlayerRoles;

namespace MaggotRebalance
{
    public class PlayerStatService
    {
        private readonly Config _config;

        public PlayerStatService(Config config) => _config = config;

        public void ApplyRoleStats(Player player)
        {
            if (player.Role.GetTeam() == Team.SCPs)
                ApplyScpStats(player);
            else if (player.Role.GetTeam() != Team.Dead && player.Role.GetTeam() != Team.OtherAlive)
                ApplyHumanStats(player);
        }

        private void ApplyScpStats(Player player)
        {
            if (_config.ScpHealthValues.TryGetValue(player.Role, out int hp))
            {
                player.MaxHealth = hp;
                player.Health = hp;
                if (player.Nickname.Contains("Tibu") || player.Nickname.Contains("Tetra"))
                    player.GiveRandomCandy();
            }

            if (_config.ScpShieldValues.TryGetValue(player.Role, out int shld))
            {
                player.HumeShield = shld;
                player.MaxHumeShield = shld * 2;
            }

            if (_config.ScpCDValues.TryGetValue(player.Role, out int cooldown))
                player.HumeShieldRegenCooldown = cooldown;

            if (_config.ScpRateValues.TryGetValue(player.Role, out float srate))
                player.HumeShieldRegenRate = srate;

            LabApi.Features.Console.Logger.Info($"[SCP] {player.Nickname} initialized with {player.Health} HP, {player.HumeShield} Shield, {player.HumeShieldRegenCooldown} SCD, and {player.HumeShieldRegenRate} SRate.");
        }

        private void ApplyHumanStats(Player player)
        {
            player.MaxHealth = _config.HumanHealth;
            player.Health = _config.HumanHealth;

            if (!player.Role.IsMilitary())
            {
                player.MaxArtificialHealth = 100;
                player.ArtificialHealth = 100;
            }

            LabApi.Features.Console.Logger.Info($"[Human] {player.Nickname} initialized with {player.Health} HP.");
        }
    }
}