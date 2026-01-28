using CommandSystem;
using LabApi.Features.Wrappers;
using System;
using System.Linq;
using PlayerRoles;

namespace MaggotRebalance.Commands
{
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    public class TitanCommand : ICommand
    {
        public string Command => "titan";
        public string[] Aliases => new[] { "maggottitan" };
        public string Description => "Forcefully turns a player into a Titan.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            // 1. Permission Check (Optional but recommended)
            if (!sender.CheckPermission(PlayerPermissions.PlayersManagement))
            {
                response = "You don't have permission to use this!";
                return false;
            }

            // 2. Argument Check (Need a Player ID)
            if (arguments.Count < 1)
            {
                response = "Launching random titan";
                Player titan = Player.List.Where(p => p.Role.GetTeam() != Team.SCPs && p.Role != RoleTypeId.Spectator).OrderBy(x => Guid.NewGuid()).FirstOrDefault();
                MaggotEvents.InvokeTitanRound(titan);
            }

            // 3. Find the Player
            Player target = Player.Get(arguments.At(0));
            if (target == null)
            {
                response = $"Player not found: {arguments.At(0)}";
                return false;
            }

            // 4. Trigger the Maggot Event!
            // This fires the event you already set up, so all the HP/Speed logic runs automatically.
            MaggotEvents.InvokeTitanRound(target);

            response = $"Successfully transformed {target.Nickname} into a Titan!";
            return true;
        }
    }
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    public class PagesCommand : ICommand
    {
        public string Command => "pages";
        public string[] Aliases => new[] { "maggottitans" };
        public string Description => "Forcefully turns the pages event.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            // 1. Permission Check (Optional but recommended)
            if (!sender.CheckPermission(PlayerPermissions.PlayersManagement))
            {
                response = "You don't have permission to use this!";
                return false;
            }

            // 2. Argument Check (Need a Player ID)
            /*
            if (arguments.Count < 1)
            {
                response = "Usage: titan <PlayerID>";
                return false;
            }
            */
            // 3. Find the Player
            Player target = Player.Get(arguments.At(0));
            if (target == null)
            {
                response = $"Player not found: {arguments.At(0)}";
                return false;
            }
            
            // 4. Trigger the Maggot Event!
            // This fires the event you already set up, so all the HP/Speed logic runs automatically.
            Player slendy = Player.List.Where(p => p.Role.GetTeam() != Team.SCPs && p.Role != RoleTypeId.Spectator).OrderBy(x => Guid.NewGuid()).FirstOrDefault();
            Player eyes = Player.List.Where(p => p.Role.GetTeam() == Team.SCPs).OrderBy(x => Guid.NewGuid()).FirstOrDefault();
            if (target != null) slendy = target;
            if (eyes == null || slendy == null)
                MaggotEvents.InvokePagesRoundStart(slendy,eyes);
            else
            {
                response = "Not enough players to perform the transformation.";
                MaggotEvents.InvokePagesRoundStart(slendy, eyes);
                return false;
            }
            response = $"Successfully transformed {slendy.Nickname} into a SCP and {eyes.Nickname} into Scientist!";
            return true;
        }
    }
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    public class BlackoutCommand : ICommand
    {
        public string Command => "blackout";
        public string[] Aliases => new[] { "lightsout" };
        public string Description => "Turns off all facility lights.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            //EventHandlers.SetFacilityBlackout(300f); // 5 minutes
            FacilityUtilities.SetFacilityBlackout(300f);
            response = "Facility lights have been disabled.";
            return true;
        }
    }
}