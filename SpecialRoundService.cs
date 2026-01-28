using CustomPlayerEffects;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using MapGeneration;
using PlayerRoles;
using System;
using System.Linq;

namespace MaggotRebalance
{
    public class SpecialRoundService
    {
        private readonly Random _random = new Random();
        public bool IsSpecialRoundActive { get; private set; } = false;

        public void TryStartSpecialRound()
        {
            IsSpecialRoundActive = false;
            ushort funnyRound = (ushort)_random.Next(0, 99);

            if (funnyRound <= 20)
            {
                IsSpecialRoundActive = true;
                LabApi.Features.Console.Logger.Info($"Special Round triggered");

                if (funnyRound < 9)
                    StartTitanRound();
                else
                    StartPagesRound();
            }
        }

        private void StartTitanRound()
        {
            Player titan = Player.List
                .Where(p => p.Role.GetTeam() != Team.SCPs && p.Role != RoleTypeId.Spectator)
                .OrderBy(x => Guid.NewGuid())
                .FirstOrDefault();

            if (titan != null)
            {
                MEC.Timing.CallDelayed(5f, () => MaggotEvents.InvokeTitanRound(titan));
            }
        }

        private void StartPagesRound()
        {
            Player eyes = Player.List
                .Where(p => p.Role.GetTeam() != Team.SCPs && p.Role != RoleTypeId.Spectator)
                .OrderBy(x => Guid.NewGuid())
                .FirstOrDefault();

            Player slendy = Player.List
                .Where(p => p.Role.GetTeam() == Team.SCPs)
                .OrderBy(x => Guid.NewGuid())
                .FirstOrDefault();

            if (eyes != null && slendy != null)
            {
                MEC.Timing.CallDelayed(5f, () => MaggotEvents.InvokePagesRoundStart(slendy, eyes));
            }
        }

        public void SetupTitanRound(Player titan)
        {
            // Basic Setup
            titan.Role = RoleTypeId.NtfCaptain;
            titan.ClearInventory();

            // Titan Stats
            titan.MaxHealth = 5000f;
            titan.Health = 5000f;
            titan.MaxArtificialHealth = 1000f;
            titan.ArtificialHealth = 1000f;

            // Scale and Effects
            float tScale = 2.0f;
            titan.Scale = new UnityEngine.Vector3(tScale, tScale, tScale);
            titan.EnableEffect<Slowness>(duration: 0, intensity: 3);
            titan.EnableEffect<Lightweight>(duration: 0, intensity: 10);

            // Loadout
            titan.AddItem(ItemType.GunE11SR);
            titan.AddItem(ItemType.ArmorHeavy);
            for (int i = 0; i < 4; i++)
                titan.AddItem(ItemType.GrenadeHE);

            titan.SetAmmo(ItemType.Ammo556x45, ushort.MaxValue);

            SetupTitanEnemies(titan);
            Server.SendBroadcast($"<color=blue>GORDO ROUND!</color>\n{titan.Nickname} is the GORDO!", 5);
        }

        private void SetupTitanEnemies(Player titan)
        {
            float pScale = 0.8f;

            foreach (Player ply in Player.List.Where(p => p != titan))
            {
                ply.ClearInventory();
                ply.ArtificialHealth = 0.0f;

                int rnum = _random.Next(0, 99);

                if (rnum <= 50)
                {
                    ply.Role = RoleTypeId.ChaosRifleman;
                    ply.EnableEffect<Fade>(duration: 0, intensity: 225);
                    ply.EnableEffect<MovementBoost>(duration: 0, intensity: 100);
                    ply.EnableEffect<Lightweight>(duration: 0, intensity: 5);
                    ply.Scale = new UnityEngine.Vector3(pScale, pScale, pScale);
                    ply.AddItem(ItemType.ArmorCombat);
                    ply.AddItem(ItemType.Jailbird);
                    ply.AddItem(ItemType.GunSCP127);
                }
                else if (rnum > 50 && rnum < 70)
                {
                    ply.Role = RoleTypeId.Scp939;
                    ply.Scale = new UnityEngine.Vector3(pScale, pScale, pScale);
                }
                else
                {
                    ply.Role = RoleTypeId.Scp096;
                    ply.Scale = new UnityEngine.Vector3(pScale, pScale, pScale);
                }

                ply.SendBroadcast("<color=red> KILL THE GORDO!</color>", 3);
            }
        }

        public void SetupPagesRound(Player slendy, Player eyes)
        {
            FacilityUtilities.SetFacilityBlackout();
            WarheadUtilities.SetDeadManSwitch();

            // Setup Slendy
            slendy.Role = RoleTypeId.Scp939;
            slendy.EnableEffect<Deafened>(intensity: 50, duration: 0);
            slendy.EnableEffect<Exhausted>(intensity: 1, duration: 0);
            slendy.EnableEffect<Blurred>(intensity: 100, duration: 0);
            slendy.EnableEffect<Disabled>(intensity: 1, duration: 0);

            // Setup Eyes
            eyes.Role = RoleTypeId.Scientist;
            eyes.EnableEffect<Fade>(intensity: 126, duration: 0);
            eyes.EnableEffect<Scp1853>(intensity: 10, duration: 0);
            eyes.EnableEffect<Invigorated>(intensity: 1, duration: 0);
            eyes.AddItem(ItemType.Flashlight);

            // Setup Other Players
            foreach (Player ply in Player.List.Where(p => p != slendy && p != eyes))
            {
                ply.Role = RoleTypeId.ClassD;
                ply.EnableEffect<AmnesiaVision>(intensity: 101, duration: 0);
                ply.EnableEffect<Deafened>(intensity: 5, duration: 0);
                ply.EnableEffect<Concussed>(intensity: 5, duration: 0);
                ply.EnableEffect<TraumatizedByEvil>(intensity: 1, duration: 0);
                ply.EnableEffect<Blindness>(intensity: 75, duration: 0);
                ply.AddItem(ItemType.KeycardO5);
            }

            Server.SendBroadcast($"<color=blue>CALVO ROUND!</color>\n{slendy.Nickname} is the CALVO!", 5);
        }
    }
}