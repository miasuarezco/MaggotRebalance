using LabApi.Features.Wrappers;

namespace MaggotRebalance
{
    public static class FacilityUtilities
    {
        public static void SetFacilityBlackout(float duration = 9999f)
        {
            foreach (Room room in Room.List)
            {
                room.LightController.LightsEnabled = false;
                room.LightController.FlickerLights(duration);
            }
        }
    }

    public static class WarheadUtilities
    {
        public static void SetDeadManSwitch(float remaining = 9999f)
        {
            Warhead.DeadManSwitchMaxTime = remaining;
            Warhead.DeadManSwitchRemaining = remaining;
        }
    }
}