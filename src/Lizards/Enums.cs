global using static ShuqingRemix.Lizards.LizardEnums;
namespace ShuqingRemix.Lizards;

public class LizardEnums
{
    public static void Register()
    {
        CreatureTemplateType.RegisterValues();
        SandboxUnlockID.RegisterValues();
    }
    public static void Unregister()
    {
        CreatureTemplateType.UnregisterValues();
        SandboxUnlockID.UnregisterValues();
    }


    public class CreatureTemplateType
    {
        // change TestLizard to your lizard's name
        public static CreatureTemplate.Type TheDevLizard = new(nameof(TheDevLizard), true);

        public static void RegisterValues()
        {
            TheDevLizard = new CreatureTemplate.Type("TheDevLizard", true);
        }
        public static void UnregisterValues()
        {
            if (TheDevLizard != null)
            {
                TheDevLizard.Unregister();
                TheDevLizard = null;
            }
        }
    }

    public class SandboxUnlockID
    {
        // same as above
        public static MultiplayerUnlocks.SandboxUnlockID TheDevLizard = new(nameof(TheDevLizard), true);

        public static void RegisterValues()
        {
            TheDevLizard = new MultiplayerUnlocks.SandboxUnlockID("TheDevLizard", true);
        }
        public static void UnregisterValues()
        {
            if (TheDevLizard != null)
            {
                TheDevLizard.Unregister();
                TheDevLizard = null;
            }
        }
    }
}
