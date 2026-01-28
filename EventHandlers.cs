using CustomPlayerEffects;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using MapGeneration;
using PlayerRoles;
using System;
using System.Linq;


namespace MaggotRebalance
{
    public class EventHandlers
    {
        private readonly Config _config;

        public EventHandlers(Config config) => _config = config;

        private int coinCount = 0;
        private bool rEvent=false;
        public void OnRoundStarting(RoundStartingEventArgs ev)
        {
            coinCount = 0;
            System.Random initr = new System.Random();
            ushort funnyRound = (ushort)initr.Next(0, 99);
            if (funnyRound <= 20)
            {
                rEvent = true;
                LabApi.Features.Console.Logger.Info($"Special Round triggered");
                if (funnyRound < 9)
                {
                    Player titan = Player.List.Where(p => p.Role.GetTeam() != Team.SCPs && p.Role != RoleTypeId.Spectator).OrderBy(x => Guid.NewGuid()).FirstOrDefault();
                    if (titan != null)
                    {
                        //rEvent = true;

                        MEC.Timing.CallDelayed(5f, () =>
                        {
                            MaggotEvents.InvokeTitanRound(titan);
                        });

                    }
                }
                else
                {
                    Player eyes = Player.List.Where(p => p.Role.GetTeam() != Team.SCPs && p.Role != RoleTypeId.Spectator).OrderBy(x => Guid.NewGuid()).FirstOrDefault();
                    Player slendy = Player.List.Where(p => p.Role.GetTeam() == Team.SCPs).OrderBy(x => Guid.NewGuid()).FirstOrDefault();
                    if (eyes != null && slendy != null)
                    {
                        //rEvent = true;

                        MEC.Timing.CallDelayed(5f, () =>
                        {
                            MaggotEvents.InvokePagesRoundStart(slendy,eyes);
                        });

                    }

                }
            }
            Server.SendBroadcast("<color=yellow>MaggotRebalance Mod Active!</color>\n" +
                "Enjoy the new changes to SCPs and Humans alike!", 3);

        }

        public void OnPlayerRoleChanged(PlayerChangedRoleEventArgs ev)
        {
            if (ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                return;
            if (!rEvent)
            {
                // 1. Apply State change Logic
                if (ev.Player.Role.GetTeam() == Team.SCPs)
                    ApplyScpStats(ev.Player);
                else if (ev.Player.Role.GetTeam() != Team.Dead && ev.Player.Role.GetTeam() != Team.OtherAlive)
                    ApplyHumanStats(ev.Player);
                // 2.Apply Item giving logic
                GiveMaggotItems(ev.Player);
                // 3. Special Cases
                if ((ev.Player.Nickname.Contains("Tibu") || ev.Player.Nickname.Contains("Tetra")) && !ev.Player.IsInventoryFull)
                {
                    ev.Player.GiveRandomCandy();
                    //ev.Player.DisplayName = "Pab10 Suarez";
                }
                if ((ev.Player.Nickname.Contains("Ex") || ev.Player.Nickname.Contains("Yuki")))
                {
                    //if (ev.Player.Nickname.Contains("Yuki")) ev.Player.DisplayName = "ExtraneousEm";
                    //if (ev.Player.Nickname.Contains("Ex")) ev.Player.DisplayName = "Yuki";
                }
            }
        }
        public void OnRoomChanged(PlayerRoomChangedEventArgs ev)
        {
            if (!rEvent)
            {

                if (ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                    return;
                // 1. Apply State change Logic
                if (ev.Player.Role.GetTeam() == Team.SCPs)
                    //add force max shield
                    return;
                else if (ev.Player.Role.GetTeam() != Team.Dead && ev.Player.Role.GetTeam() != Team.OtherAlive && !ev.Player.Role.IsMilitary())
                {
                    System.Random random = new System.Random();
                    int randomCandy = random.Next(0, 20);
                    //ev.Player.SendBroadcast($"<color=yellow>{randomCandy}", 2);
                    if (randomCandy == 2)
                    {
                        if (!ev.Player.IsInventoryFull)
                        {
                            ev.Player.GiveRandomCandy();
                            LabApi.Features.Console.Logger.Info($"[MaggotBalance]{ev.Player.Nickname} got lucky!");
                            ev.Player.SendBroadcast("<color=green>Lucky!", 2);
                        }
                        if (ev.Player.ArtificialHealth > 0) ev.Player.ArtificialHealth += 7;




                    }
                }
            }
        }

        public void OnZoneEntered(PlayerZoneChangedEventArgs ev)
        {
            if (!rEvent)
            {
                if (ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                    return;
                // 1. Apply State change Logic
                if (ev.Player.Role.GetTeam() == Team.SCPs)
                    //add force max shield
                    return;
                else if (ev.Player.Role.GetTeam() != Team.Dead && ev.Player.Role.GetTeam() != Team.OtherAlive && !ev.Player.Role.IsMilitary())
                {
                    if (ev.NewZone == FacilityZone.HeavyContainment && ev.OldZone == FacilityZone.LightContainment)
                    {
                        System.Random random = new System.Random();
                        int randomCandy = random.Next(0, 22);
                        //ev.Player.SendBroadcast($"<color=red>{randomCandy}", 2);
                        if (randomCandy == 0)
                        {
                            Flaggot(ev.Player);
                        }
                    }

                }
            }
        }


        public void OnCoinFlipped(PlayerFlippedCoinEventArgs ev)
        {
            if (!rEvent)
            {
                if (ev.Player == null || ev.Player.Role == RoleTypeId.Spectator)
                    return;
                // 1. Apply State change Logic

                if (ev.Player.Role.GetTeam() == Team.SCPs)
                    return;
                else if (ev.Player.Role.GetTeam() == Team.FoundationForces && !ev.Player.Role.IsMilitary())
                {
                    if (ev.IsTails)
                    {

                        if (!ev.Player.GetCustomStats().HasFlippedCoin)
                        {
                            ev.Player.AddItem(ItemType.GunCom45);
                            ev.Player.AddItem(ItemType.Ammo9x19);
                            ev.Player.SendBroadcast("<color=green>The coin has chosen tails! You received a COM-45!", 4);
                            ev.Player.GetCustomStats().HasFlippedCoin = true;
                        }
                        ev.Player.GetCustomStats().ConsecutiveHead = 0;

                    }

                    else
                    {
                        ev.Player.GetCustomStats().ConsecutiveHead += 1;
                        ev.Player.SendBroadcast($"<color=red> {10 - ev.Player.GetCustomStats().ConsecutiveHead} to go", 2);
                        if (ev.Player.GetCustomStats().ConsecutiveHead == 10)
                        {
                            Server.SendBroadcast($"<color=#78e2ff>10 Heads in a row have been flipped!</color> by <color=green> {ev.Player.Nickname} ! </color> \n" +
                                $" Team <color=yellow> {ev.Player.Role.GetFaction()} Wins!" +
                                $" \n Ending round...", 5);

                            MEC.Timing.CallDelayed(5f, () =>
                            {
                                RoundSummary.singleton.ForceEnd();
                            });
                        }

                    }
                }
                else if (ev.Player.Role.GetTeam() == Team.OtherAlive)
                {
                    if (ev.IsTails) ev.Player.Scale = new UnityEngine.Vector3(0.4f, 0.4f, 0.4f);
                    else ev.Player.Scale = new UnityEngine.Vector3(1.4f, 1.2f, 1.4f);
                }
                //DEBUG: Make D's get maggot on heads for testing
                /*
                else if (ev.Player.Role.GetTeam() == Team.ClassD)
                {
                    if (ev.IsTails)
                    {

                        if (!ev.Player.GetCustomStats().HasFlippedCoin)
                        {
                            ev.Player.AddItem(ItemType.GunCom45);
                            ev.Player.AddItem(ItemType.Ammo9x19);
                            ev.Player.SendBroadcast("<color=green>The coin has chosen tails! You received a COM-45!", 4);
                            ev.Player.GetCustomStats().HasFlippedCoin = true;
                        }
                        ev.Player.GetCustomStats().ConsecutiveHead = 0;

                    }

                    else
                    {
                        ev.Player.GetCustomStats().ConsecutiveHead += 1;
                        ev.Player.SendBroadcast($"<color=red> {10 - ev.Player.GetCustomStats().ConsecutiveHead} to go", 2);
                        if (ev.Player.GetCustomStats().ConsecutiveHead == 10)
                        {
                            Server.SendBroadcast($"<color=#78e2ff>10 Heads in a row have been flipped!</color> by <color=green> {ev.Player.Nickname} ! </color> \n" +
                                $" Team <color=yellow> {ev.Player.Role.GetFaction()} Wins!" +
                                $" \n Ending round...", 5);

                            MEC.Timing.CallDelayed(5f, () =>
                            {
                                RoundSummary.singleton.ForceEnd();
                            });
                        }


                    }
                }*/
                keepCount();
            }
        }

        public void OnTitanRound(TitanRoundEventArgs ev)
        {
            //Server.SendBroadcast("<color=red>Preparing Titan Round...</color>", 3);
            Player titan = ev.Titan;
            // 1. Basic Setup
            titan.Role = RoleTypeId.NtfCaptain;
            titan.ClearInventory();

            // 2. The "Titan" Buffs
            titan.MaxHealth = 5000f;
            titan.Health = 5000f;
            titan.MaxArtificialHealth = 1000f;
            titan.ArtificialHealth = 1000f; // Initial shield
            

            // 3. Speed and Scale
            float tScale=2.0f;
            titan.Scale = new UnityEngine.Vector3(tScale,tScale,tScale);

            // Applying speed via status effect
            //titan.EnableEffect <Invigorated>(duration: 0, intensity: 3)
            titan.EnableEffect<CustomPlayerEffects.Slowness>(duration: 0, intensity: 3); // Infinite duration
            titan.EnableEffect<CustomPlayerEffects.Lightweight>(duration: 0, intensity: 10);

            // 4. Loadout
            titan.AddItem(ItemType.GunE11SR);
            titan.AddItem(ItemType.ArmorHeavy);

            for (int i = 0; i != 4; i++) titan.AddItem(ItemType.GrenadeHE);
            //titan.AddItem(ItemType.Jailbird);//test

            // Give max ammo
            //titan.SetAmmo(ItemType.Ammo556x45, 500);
            //infiniteammo 
            titan.SetAmmo(ItemType.Ammo556x45, ushort.MaxValue);

            //set other players to chaos or scp
            float pScale = 0.8f;
            foreach (Player ply in Player.List)
            {
                if (ply != titan)
                {
                    ply.ClearInventory();
                    ply.ArtificialHealth = 0.0f;
                    System.Random rand = new System.Random();
                    int rnum = rand.Next(0, 99);
                    if (rnum <= 50)
                    {
                        ply.Role = RoleTypeId.ChaosRifleman;

                        ply.EnableEffect<CustomPlayerEffects.Fade>(duration: 0, intensity: 225); // Infinite duration
                        ply.EnableEffect<CustomPlayerEffects.MovementBoost>(duration: 0, intensity: 100);
                        ply.EnableEffect<CustomPlayerEffects.Lightweight>(duration: 0, intensity: 5);

                        ply.Scale = new UnityEngine.Vector3(pScale, pScale, pScale);

                        ply.AddItem(ItemType.ArmorCombat);
                        ply.AddItem(ItemType.Jailbird);
                        ply.AddItem(ItemType.GunSCP127);
                    }
                    else if(rnum > 50 && rnum < 70) //add more checks for min count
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


            Server.SendBroadcast($"<color=blue>GORDO ROUND!</color>\n{titan.Nickname} is the GORDO!", 5);
        }

        public void OnPagesRoundStart(PagesRoundEventArgs ev)
        {
            SetFacilityBlackout();
            SetDeadman();

            ev.Slendy.Role = RoleTypeId.Scp939;
            ev.Slendy.EnableEffect<Deafened>(intensity: 50, duration: 0);
            ev.Slendy.EnableEffect<Exhausted>(intensity: 1, duration: 0);
            ev.Slendy.EnableEffect<CustomPlayerEffects.Blurred>(intensity: 100, duration: 0);
            
            //ev.Slendy.EnableEffect(Flashed,1,0);
            ev.Slendy.EnableEffect<CustomPlayerEffects.Disabled>(intensity: 1, duration: 0);


            ev.Eyes.Role = RoleTypeId.Scientist;
            ev.Eyes.EnableEffect<CustomPlayerEffects.Fade>(intensity: 126, duration: 0);
            ev.Eyes.EnableEffect<CustomPlayerEffects.Scp1853>(intensity: 10, duration: 0);
            ev.Eyes.EnableEffect<CustomPlayerEffects.Invigorated>(intensity: 1, duration: 0);
            ev.Eyes.AddItem(ItemType.Flashlight);

            foreach (Player ply in Player.List)
            {
                if (ply != ev.Slendy || ply != ev.Eyes)
                {
                    ply.Role = RoleTypeId.ClassD;
                    ply.EnableEffect<CustomPlayerEffects.AmnesiaVision>(intensity: 101, duration: 0);
                    ply.EnableEffect<CustomPlayerEffects.Deafened>(intensity: 5, duration: 0);
                    ply.EnableEffect<CustomPlayerEffects.Concussed>(intensity: 5, duration: 0);
                    ply.EnableEffect<CustomPlayerEffects.TraumatizedByEvil>(intensity: 1, duration: 0);
                    ply.EnableEffect<CustomPlayerEffects.Blindness>(intensity: 75, duration: 0);
                    ply.AddItem(ItemType.KeycardO5);
                }

            }
            

            


            Server.SendBroadcast($"<color=blue>CALVO ROUND!</color>\n{ev.Slendy.Nickname} is the CALVO!", 5);



        }

        public static void SetFacilityBlackout(float duration = 9999f)
        {
            foreach (Room room in Room.List)
            {
                // FlickerableLightController is the component that handles room power
                room.LightController.LightsEnabled = false;
                room.LightController.FlickerLights(duration);
            }
        }

        public static void SetDeadman(float remaining=9999f)
        {
            Warhead.DeadManSwitchMaxTime = remaining;
            Warhead.DeadManSwitchRemaining = remaining;
            //Warhead.DetonationTime = 
        }

        private void Flaggot(Player player)
        {
            if (player == null) return;
            Item stape = player.AddItem(ItemType.SCP1507Tape)??player.AddItem(ItemType.SCP1509);
            
            LabApi.Features.Console.Logger.Warn($"[MaggotBalance]{player.Nickname} got lucky!");
            player.SendBroadcast("<color=red>You found it! You are a Flaggot!", 1);
        }

        private void GiveMaggotItems(Player player)
        {
            if (player == null) return;

            if (player.Role.GetTeam() == Team.ClassD) {
                player.AddItem(ItemType.KeycardJanitor);//D
                //player.AddItem(ItemType.GunSCP127); //Sci
                player.AddItem(ItemType.SCP2176); //D
                player.AddItem(ItemType.Adrenaline);
                //player.AddItem(ItemType.Coin);//test
            }
            if (player.Role.GetTeam() == Team.Scientists) {
                //player.AddItem(ItemType.KeycardJanitor);
                player.AddItem(ItemType.GunSCP127);
                //player.AddItem(ItemType.SCP2176);
                //player.AddItem(ItemType.Adrenaline);
                player.AddItem(ItemType.SCP1853);
            }
            if (player.Role.GetTeam() == Team.FoundationForces && !player.Role.IsMilitary()) { //Explicit to guards
                //player.AddItem(ItemType.Snowball);
                player.AddItem(ItemType.Coin);
                player.GiveRandomCandy();
            }
            //player.SendBroadcast($"You have been given your <color=green>{player.Role.GetTeam().ToString()} </color> custom items!", 3);
        }
        /*
        public void OnPlayerLastStand(PlayerDeathEventArgs ev)
        {
            if(ev.Player == null) return;
            if(PlayerList.)

        }

        private void MaggotLastStand(Player player)
        {
            if (player == null) return;
            if (player.Role.GetTeam() == Team.ClassD || player.Role.GetTeam() == Team.Scientists)
            {
                Timing.RunCoroutine(MaggotLastStandCoroutine(player));
            }
        }
        */
        private void ApplyScpStats(Player player)
        {
            // Health
            if (_config.ScpHealthValues.TryGetValue(player.Role, out int hp))
            {
                player.MaxHealth = hp;
                player.Health = hp;
                if (player.Nickname.Contains("Tibu") || player.Nickname.Contains("Tetra")) player.GiveRandomCandy();
            }
            //Shield
            if (_config.ScpShieldValues.TryGetValue(player.Role, out int shld))
            {
                player.HumeShield = shld;
                player.MaxHumeShield = shld*2;
            }
            //Cooldown
            if (_config.ScpCDValues.TryGetValue(player.Role, out int cooldown))
            {
                player.HumeShieldRegenCooldown = cooldown;
            }
            //Shield Rate
            if (_config.ScpRateValues.TryGetValue(player.Role, out float srate))
            {
                player.HumeShieldRegenRate = srate;
            }

            LabApi.Features.Console.Logger.Info($"[SCP] {player.Nickname} initialized with {player.Health} HP, {player.HumeShield} Shield, {player.HumeShieldRegenCooldown} SCD, and {player.HumeShieldRegenRate} SRate.");
        }

        private void ApplyHumanStats(Player player)
        {
            // Health
            player.MaxHealth = _config.HumanHealth;
            player.Health = _config.HumanHealth;
            if (!player.Role.IsMilitary())
            {
                player.MaxArtificialHealth = 100;
                player.ArtificialHealth = 100;
                
            }

            LabApi.Features.Console.Logger.Info($"[Human] {player.Nickname} initialized with {player.Health} HP.");
        }

        private void keepCount()
        {
            coinCount += 1;
            LabApi.Features.Console.Logger.Info($"Coin flipped count: {coinCount}");
        }
    }
}