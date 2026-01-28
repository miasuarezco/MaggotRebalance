using System.Runtime.CompilerServices;
using LabApi.Features.Wrappers;

namespace MaggotRebalance
{
    public static class PlayerData
    {
        // This acts as a hidden dictionary that cleans itself up when players leave
        private static readonly ConditionalWeakTable<Player, PlayerStats> Table = new ConditionalWeakTable<Player, PlayerStats>();

        public static PlayerStats GetCustomStats(this Player player)
        {
            return Table.GetOrCreateValue(player);
        }
    }

    public class PlayerStats
    {
        public float CustomScale { get; set; } = 1.0f;
        public int KillStreak { get; set; } = 0;
        public int ConsecutiveHead { get; set; } = 0;
        public bool HasFlippedCoin { get; set; } = false;
    }
}