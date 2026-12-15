global using static ShuqingRemix.ShuqingRemixEnums;
namespace ShuqingRemix;

public class ShuqingRemixEnums
{
    public static void Register()
    {
        CreatureTemplateType.RegisterValues();
        CosmeticInsectType.RegisterValues();
        DevtoolsType.RegisterValues();
        ConversationID.RegisterValues();
        SandboxUnlockID.RegisterValues();
    }
    public static void Unregister()
    {
        CreatureTemplateType.UnregisterValues();
        CosmeticInsectType.UnregisterValues();
        DevtoolsType.UnregisterValues();
        ConversationID.UnregisterValues();
        SandboxUnlockID.UnregisterValues();
    }


    public class CreatureTemplateType
    {
        // change TestLizard to your lizard's name
        public static CreatureTemplate.Type TheDevLizard = new(nameof(TheDevLizard), true);
        public static CreatureTemplate.Type StrangerNPC = new(nameof(StrangerNPC), true);

        public static void RegisterValues()
        {
            TheDevLizard = new CreatureTemplate.Type("TheDevLizard", true);
            StrangerNPC = new CreatureTemplate.Type("StrangerNPC", true);
        }
        public static void UnregisterValues()
        {
            if (TheDevLizard != null) { TheDevLizard.Unregister();TheDevLizard = null; }
            if (StrangerNPC != null) { StrangerNPC.Unregister(); StrangerNPC = null; }
        }
    }

    public class CosmeticInsectType
    {
        public static CosmeticInsect.Type MyCoolEpicHotAwesomeBugge;

        public static void RegisterValues()
        {
            MyCoolEpicHotAwesomeBugge = new CosmeticInsect.Type("MyCoolEpicHotAwesomeBugge", true);
        }

        public static void UnregisterValues()
        {
            if (MyCoolEpicHotAwesomeBugge != null) { MyCoolEpicHotAwesomeBugge.Unregister(); MyCoolEpicHotAwesomeBugge = null; }
        }
    }

    // used by a non playable scug. otherwise i'd use slugbase.
    public class SlugcatStatsName
    {
        public static SlugcatStats.Name TheStranger;
        public static void RegisterValues() {TheStranger = new SlugcatStats.Name("TheStranger", true);}
        public static void UnregisterValues() {if (TheStranger != null) { TheStranger.Unregister(); TheStranger = null; } }
    }

    public class DevtoolsType
    {
        public static RoomSettings.RoomEffect.Type MyCoolEpicHotAwesomeBuggeRoomEffect;
        public static PlacedObject.Type ConversationSpeaker;

        public static void RegisterValues()
        {
            MyCoolEpicHotAwesomeBuggeRoomEffect = new RoomSettings.RoomEffect.Type("MyCoolEpicHotAwesomeBuggeRoomEffect", true);
            ConversationSpeaker = new PlacedObject.Type("ConversationSpeaker", true);
        }

        public static void UnregisterValues()
        {
            if (MyCoolEpicHotAwesomeBuggeRoomEffect != null) { MyCoolEpicHotAwesomeBuggeRoomEffect.Unregister(); MyCoolEpicHotAwesomeBuggeRoomEffect = null; }
            if (ConversationSpeaker != null) { ConversationSpeaker.Unregister(); ConversationSpeaker = null; }
        }
    }
    public class ConversationID
    {
        public static Conversation.ID Unidentified;

        public static void RegisterValues()
        {
            Unidentified = new Conversation.ID("Unidentified", true);
        }

        public static void UnregisterValues()
        {
            if (Unidentified != null) { Unidentified.Unregister(); Unidentified = null; }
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
            if (TheDevLizard != null) { TheDevLizard.Unregister(); TheDevLizard = null; }
        }
    }

}
