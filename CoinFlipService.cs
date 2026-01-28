using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using PlayerRoles;

namespace MaggotRebalance
{
    public class CoinFlipService
    {
        private int _coinFlipCount = 0;

        public void HandleCoinFlip(Player player, bool isTails)
        {
            _coinFlipCount++;
            LabApi.Features.Console.Logger.Info($"Coin flipped count: {_coinFlipCount}");

            if (player.Role.GetTeam() == Team.FoundationForces && !player.Role.IsMilitary())
                HandleFoundationCoinFlip(player, isTails);
            else if (player.Role.GetTeam() == Team.OtherAlive)
                HandleTutorialCoinFlip(player, isTails);
        }

        private void HandleFoundationCoinFlip(Player player, bool isTails)
        {
            if (isTails)
            {
                if (!player.GetCustomStats().HasFlippedCoin)
                {
                    player.AddItem(ItemType.GunCom45);
                    player.AddItem(ItemType.Ammo9x19);
                    player.SendBroadcast("<color=green>The coin has chosen tails! You received a COM-45!", 4);
                    player.GetCustomStats().HasFlippedCoin = true;
                }
                player.GetCustomStats().ConsecutiveHead = 0;
            }
            else
            {
                player.GetCustomStats().ConsecutiveHead += 1;
                player.SendBroadcast($"<color=red> {10 - player.GetCustomStats().ConsecutiveHead} to go", 2);

                if (player.GetCustomStats().ConsecutiveHead == 10)
                    TriggerCoinFlipWin(player);
            }
        }

        private void HandleTutorialCoinFlip(Player player, bool isTails)
        {
            if (isTails)
                player.Scale = new UnityEngine.Vector3(0.4f, 0.4f, 0.4f);
            else
                player.Scale = new UnityEngine.Vector3(1.4f, 1.2f, 1.4f);
        }

        private void TriggerCoinFlipWin(Player player)
        {
            Server.SendBroadcast($"<color=#78e2ff>10 Heads in a row have been flipped!</color> by <color=green> {player.Nickname} ! </color> \n" +
                $" Team <color=yellow> {player.Role.GetFaction()} Wins!" +
                $" \n Ending round...", 5);

            MEC.Timing.CallDelayed(5f, () => RoundSummary.singleton.ForceEnd());
        }

        public void ResetCoinCount() => _coinFlipCount = 0;
    }
}