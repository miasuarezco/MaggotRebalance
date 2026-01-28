using LabApi.Features.Wrappers;
using LabApi.Features.Extensions;
using PlayerRoles;

namespace MaggotRebalance
{
    public class ItemGivingService
    {
        public void GiveMaggotItems(Player player)
        {
            if (player == null) return;

            if (player.Role.GetTeam() == Team.ClassD)
            {
                player.AddItem(ItemType.KeycardJanitor);
                player.AddItem(ItemType.SCP2176);
                player.AddItem(ItemType.Adrenaline);
            }
            else if (player.Role.GetTeam() == Team.Scientists)
            {
                player.AddItem(ItemType.GunSCP127);
                player.AddItem(ItemType.SCP1853);
            }
            else if (player.Role.GetTeam() == Team.FoundationForces && !player.Role.IsMilitary())
            {
                player.AddItem(ItemType.Coin);
                player.GiveRandomCandy();
            }
        }

        public void HandleSpecialPlayers(Player player)
        {
            if (player.Nickname.Contains("Tibu") || player.Nickname.Contains("Tetra"))
            {
                if (!player.IsInventoryFull)
                    player.GiveRandomCandy();
            }
        }

        public void GiveFlaggot(Player player)
        {
            if (player == null) return;

            Item stape = player.AddItem(ItemType.SCP1507Tape) ?? player.AddItem(ItemType.SCP1509);
            LabApi.Features.Console.Logger.Warn($"[MaggotBalance]{player.Nickname} got lucky!");
            player.SendBroadcast($"<color=red>You found the {stape.GameObject.name}! You are a Flaggot!", 1);
        }
    }
}