using BepInEx;
using RWCustom;
using System;
using UnityEngine;
using static CosmeticInsectType;

public class CosmeticInsectType
{
    public static CosmeticInsect.Type MyCoolEpicHotAwesomeBugge;
    public static RoomSettings.RoomEffect.Type MyCoolEpicHotAwesomeBuggeRoomEffect;

    public static void RegisterValues()
    {
        MyCoolEpicHotAwesomeBugge = new CosmeticInsect.Type("MyCoolEpicHotAwesomeBugge", true);
        MyCoolEpicHotAwesomeBuggeRoomEffect = new RoomSettings.RoomEffect.Type("MyCoolEpicHotAwesomeBuggeRoomEffect", true);
    }

    public static void UnregisterValues()
    {
        if (MyCoolEpicHotAwesomeBugge != null) { MyCoolEpicHotAwesomeBugge.Unregister(); MyCoolEpicHotAwesomeBugge = null; }
        if (MyCoolEpicHotAwesomeBuggeRoomEffect != null) { MyCoolEpicHotAwesomeBuggeRoomEffect.Unregister(); MyCoolEpicHotAwesomeBuggeRoomEffect = null; }
    }
}


public class MyCoolEpicHotAwesomeBuggeHooks
{
    public static void Hook()
    {
        On.Room.Loaded += Room_Loaded;
        On.InsectCoordinator.RoomEffectToInsectType += InsectCoordinator_RoomEffectToInsectType;
        On.InsectCoordinator.CreateInsect += InsectCoordinator_CreateInsect;
    }


    private static void InsectCoordinator_CreateInsect(On.InsectCoordinator.orig_CreateInsect orig, InsectCoordinator self, CosmeticInsect.Type type, Vector2 pos, InsectCoordinator.Swarm swarm)
    {
        if (type == CosmeticInsectType.MyCoolEpicHotAwesomeBugge) // replace with your CosmeticInsect.Type
        {
            // Checks to make sure it can spawn
            if (!InsectCoordinator.TileLegalForInsect(type, self.room, pos) || self.room.world.rainCycle.TimeUntilRain < UnityEngine.Random.Range(1200, 1600))
            {
                return;
            }

            // Initialize insect
            CosmeticInsect insect = new MyCoolEpicHotAwesomeBugge(self.room, pos);

            // Add insect to swarm (do not change)
            self.allInsects.Add(insect);
            if (swarm != null)
            {
                swarm.members.Add(insect);
                insect.mySwarm = swarm;
            }
            self.room.AddObject(insect);
        }
        else
        {
            orig(self, type, pos, swarm);
        }
    }

    private static CosmeticInsect.Type InsectCoordinator_RoomEffectToInsectType(On.InsectCoordinator.orig_RoomEffectToInsectType orig, RoomSettings.RoomEffect.Type type)
    {
        if (type == CosmeticInsectType.MyCoolEpicHotAwesomeBuggeRoomEffect) // replace with your room effect type
        {
            return CosmeticInsectType.MyCoolEpicHotAwesomeBugge; // replace with your CosmeticInsect.Type
        }
        return orig(type);
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);

        if (self.game != null)
        {
            for (int i = 0; i < self.roomSettings.effects.Count; i++)
            {
                if (self.roomSettings.effects[i].type == CosmeticInsectType.MyCoolEpicHotAwesomeBuggeRoomEffect) // Add your insect(s) here
                {
                    if (self.insectCoordinator == null)
                    {
                        self.insectCoordinator = new InsectCoordinator(self);
                        self.AddObject(self.insectCoordinator);
                    }
                    self.insectCoordinator.AddEffect(self.roomSettings.effects[i]);
                }
            }
        }
    }

    private static float InsectCoordinatorSpeciesDensity(On.InsectCoordinator.orig_SpeciesDensity_Type_1 orig, CosmeticInsect.Type type)
    {
        if (type == CosmeticInsectType.MyCoolEpicHotAwesomeBugge) // replace with your CosmeticInsect.Type
        {
            return 0.85f; // replace with your custom value
        }
        return orig(type);
    }
}

public class MyCoolEpicHotAwesomeBugge : CosmeticInsect
{
    public MyCoolEpicHotAwesomeBugge(Room room, Vector2 pos) : base(room, pos, CosmeticInsectType.MyCoolEpicHotAwesomeBugge)
    {
    }

    public override void Update(bool eu)
    {
        // Here, you will update the position and velocity of the insect generically, whether it is alive or not.
        // This can include applying gravity or air resistance.
        base.Update(eu);

        this.vel.y = this.vel.y + 0.22f*Mathf.Sin(2 * Mathf.PI * UnityEngine.Random.value);
        this.vel *= 0.8f;
        this.vel.x += Custom.RNV().x * (UnityEngine.Random.value * 0.3f);
    }

    public override void Act()
    {
        // Here, you will create the behavior of the insect while it is alive.
        // For many insects, this involves determining a direction to move or attaching to a place to sit.
        base.Act();
    }

    public override void WallCollision(IntVector2 dir, bool first)
    {
        // This gets called when the insect moves inside of geometry so the class can account for it.
        // If your insect can burrow (involves methods not overridden here), this does get called then, and should be ignored in that case.
        base.WallCollision(dir, first);
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        // Here, you will create your sprites for the insect so it can be drawn.
        sLeaser.sprites = new FSprite[1];
        sLeaser.sprites[0] = new FSprite("Circle4");
        AddToContainer(sLeaser, rCam, null);

        seed = UnityEngine.Random.value;
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        // Here, you will update your sprites, using timeStacker to lerp between values in the last update and the current update.
        Vector2 vector = Vector2.Lerp(this.lastPos, this.pos, timeStacker);

        opacityStack += timeStacker;

        sLeaser.sprites[0].SetPosition(vector - camPos);


    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        // Here, you will color your insect. Most of the time, this will be palette.BlackColor.
        // This example sets it to red for easy visibility.
        sLeaser.sprites[0].color = palette.waterShineColor;
        sLeaser.sprites[0].scale = 0.3f + Mathf.Sin(Mathf.PI * -0.025f * (opacityStack/seed) );
    }

    float opacityStack = 0f;
    float seed;
}
