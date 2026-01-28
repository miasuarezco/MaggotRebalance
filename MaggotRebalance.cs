using LabApi.Events.Handlers;
using LabApi.Loader.Features.Plugins;
using System;
using LabApi.Features.Console;
namespace MaggotRebalance
{
    public class MaggotRebalance : Plugin<Config>
    {
        public override string Name => "MaggotRebalance";
        public override string Author => "InfernoStax";
        public override string Description => "Balance the maggots";
        public override Version Version => new Version(0, 2, 0);
        public override Version RequiredApiVersion => new Version(1, 1, 5);


        private EventHandlers _handlers;

        public override void Enable()
        {
            _handlers = new EventHandlers(Config);

            // Hook into Spawned to catch every role change
            PlayerEvents.ChangedRole += _handlers.OnPlayerRoleChanged;
            //PlayerEvents.UsedItem += _handlers.OnPlayerSpawning;
            PlayerEvents.RoomChanged += _handlers.OnRoomChanged;
            PlayerEvents.ZoneChanged += _handlers.OnZoneEntered;
            ServerEvents.RoundStarting += _handlers.OnRoundStarting;
            PlayerEvents.FlippedCoin += _handlers.OnCoinFlipped;
            //scp skele soon

            //maggot event
            MaggotEvents.OnTitanRoundStarted += _handlers.OnTitanRoundStart;
            MaggotEvents.OnPagesRoundStarted += _handlers.OnPagesRoundStart;

            Logger.Info("MaggotBalance plugin enabled. Stats will apply upon player spawn.");
        }

        public override void Disable()
        {
            //PlayerEvents.Spawning -= _handlers.OnPlayerSpawning;
            //PlayerEvents.UsedItem -= _handlers.OnPlayerSpawning;
            PlayerEvents.RoomChanged -= _handlers.OnRoomChanged;
            PlayerEvents.ChangedRole -= _handlers.OnPlayerRoleChanged;
            PlayerEvents.ZoneChanged -= _handlers.OnZoneEntered;
            ServerEvents.RoundStarting -= _handlers.OnRoundStarting;
            PlayerEvents.FlippedCoin -= _handlers.OnCoinFlipped;
            MaggotEvents.OnTitanRoundStarted -= _handlers.OnTitanRoundStart;
            MaggotEvents.OnPagesRoundStarted -= _handlers.OnPagesRoundStart;
            _handlers = null;
        }
    }
}