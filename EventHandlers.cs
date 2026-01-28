using CustomPlayerEffects;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Wrappers;
using PlayerRoles;

namespace MaggotRebalance
{
    public class EventHandlers
    {
        private readonly Config _config;
        private readonly PlayerStatService _playerStatService;
        private readonly ItemGivingService _itemGivingService;
        private readonly SpecialRoundService _specialRoundService;
        private readonly CoinFlipService _coinFlipService;
        private readonly LuckyRoomService _luckyRoomService;

        public EventHandlers(Config config)
        {
            _config = config;
            _playerStatService = new PlayerStatService(config);
            _itemGivingService = new ItemGivingService();
            _specialRoundService = new SpecialRoundService();
            _coinFlipService = new CoinFlipService();
            _luckyRoomService = new LuckyRoomService();
        }

        public void OnRoundStarting(RoundStartingEventArgs _)
        {
            _specialRoundService.TryStartSpecialRound();
            Server.SendBroadcast("<color=yellow>MaggotRebalance Mod Active!</color>\n" +
                "Enjoy the new changes to SCPs and Humans alike!", 3);
        }

        public void OnPlayerRoleChanged(PlayerChangedRoleEventArgs ev)
        {
            if (ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                return;

            if (_specialRoundService.IsSpecialRoundActive)
                return;

            _playerStatService.ApplyRoleStats(ev.Player);
            _itemGivingService.GiveMaggotItems(ev.Player);
            _itemGivingService.HandleSpecialPlayers(ev.Player);
        }

        public void OnRoomChanged(PlayerRoomChangedEventArgs ev)
        {
            if (_specialRoundService.IsSpecialRoundActive || ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                return;

            if (ev.Player.Role.GetTeam() == Team.SCPs)
                return;

            _luckyRoomService.TryGiveLuckyReward(ev.Player);
        }

        public void OnZoneEntered(PlayerZoneChangedEventArgs ev)
        {
            if (_specialRoundService.IsSpecialRoundActive || ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                return;

            _luckyRoomService.TryGiveFlaggot(ev.Player, ev.OldZone, ev.NewZone);
        }

        public void OnCoinFlipped(PlayerFlippedCoinEventArgs ev)
        {
            if (_specialRoundService.IsSpecialRoundActive || ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                return;

            _coinFlipService.HandleCoinFlip(ev.Player, ev.IsTails);
        }

        public void OnTitanRoundStart(TitanRoundEventArgs ev) => _specialRoundService.SetupTitanRound(ev.Titan);

        public void OnPagesRoundStart(PagesRoundEventArgs ev) => _specialRoundService.SetupPagesRound(ev.Slendy, ev.Eyes);
    }
}