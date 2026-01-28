using LabApi.Features.Wrappers;
using LabApi.Features.Extensions;
using MapGeneration;
using PlayerRoles;
using System;

namespace MaggotRebalance
{
    public class LuckyRoomService
    {
        private readonly Random _random = new Random();
        private readonly ItemGivingService _itemGivingService = new ItemGivingService();

        public void TryGiveLuckyReward(Player player)
        {
            if (player.Role.GetTeam() == Team.SCPs || player.Role.IsMilitary())
                return;

            if (player.Role.GetTeam() == Team.Dead || player.Role.GetTeam() == Team.OtherAlive)
                return;

            int randomCandy = _random.Next(0, 20);
            if (randomCandy == 2)
            {
                if (!player.IsInventoryFull)
                {
                    player.GiveRandomCandy();
                    LabApi.Features.Console.Logger.Info($"[MaggotBalance]{player.Nickname} got lucky!");
                    player.SendBroadcast("<color=green>Lucky!", 2);
                }

                if (player.ArtificialHealth > 0)
                    player.ArtificialHealth += 7;
            }
        }

        public void TryGiveFlaggot(Player player, FacilityZone oldZone, FacilityZone newZone)
        {
            if (player.Role.GetTeam() == Team.SCPs || player.Role.IsMilitary())
                return;

            if (player.Role.GetTeam() == Team.Dead || player.Role.GetTeam() == Team.OtherAlive)
                return;

            if (newZone == FacilityZone.HeavyContainment && oldZone == FacilityZone.LightContainment)
            {
                int randomChance = _random.Next(0, 22);
                if (randomChance == 0)
                    _itemGivingService.GiveFlaggot(player);
            }
        }
    }
}