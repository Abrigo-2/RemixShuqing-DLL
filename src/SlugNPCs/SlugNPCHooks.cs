using BepInEx.Logging;
using JollyCoop;
using MonoMod.RuntimeDetour;
using MoreSlugcats;
using RWCustom;
using Shuqing.ShuqingPlayer;
using SlugBase.DataTypes;
using SlugBase.SaveData;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;
using Color = UnityEngine.Color;


namespace ShuqingRemix.SlugNPCs;


public class SlugNPCHooks
{
    public static void Hook()
    {
        On.RoomSpecificScript.AddRoomSpecificScript += StrangerNPC_AddRoomSpecificScript;

        On.Player.ctor += StrangerNPC_ctor;
        On.PlayerGraphics.InitiateSprites += StrangerNPC_PlayerGraphics_InitiateSprites;
        On.PlayerGraphics.ApplyPalette += StrangerNPC_PlayerGraphics_ApplyPalette;
        On.PlayerGraphics.DrawSprites += PlayerGraphics_DrawSprites;
        On.PlayerGraphics.Update += StrangerNPC_PlayerGraphics_Update;
    }
    public static void Unhook()
    {
        On.RoomSpecificScript.AddRoomSpecificScript -= StrangerNPC_AddRoomSpecificScript;

        On.Player.ctor -= StrangerNPC_ctor;
        On.PlayerGraphics.InitiateSprites -= StrangerNPC_PlayerGraphics_InitiateSprites;
        On.PlayerGraphics.ApplyPalette -= StrangerNPC_PlayerGraphics_ApplyPalette;
        On.PlayerGraphics.DrawSprites -= PlayerGraphics_DrawSprites;
        On.PlayerGraphics.Update -= StrangerNPC_PlayerGraphics_Update;
    }


    private static void StrangerNPC_AddRoomSpecificScript(On.RoomSpecificScript.orig_AddRoomSpecificScript orig, Room room) 
    {
        string name = room.abstractRoom.name.ToUpper();
        if (name == "RWS_SHUQEND" && room.game.IsStorySession && room.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name)
        {
            ShuqingRemixFeatures.Logger.LogMessage("Stranger ending script instanced!");
            room.AddObject( new  StrangerEnding(room) );
        }
    }


    // Player / PlayerGraphics
    private static void StrangerNPC_ctor(On.Player.orig_ctor orig, Player self, AbstractCreature abstractCreature, World world)
    {
        orig(self, abstractCreature, world);

        bool isStranger = (abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
        if (isStranger)
        {
            ShuqingRemixFeatures.Logger.LogMessage("THIS PUP IS THE STRANGER.");
            self.npcStats.Dark = false;
            self.npcStats.EyeColor = 0.3066f;
        }
    }

    private static int StrangerSpritesLength;
    private static int StrangerREMTick = 0;
    private static float StrangerREMShift = 0f;
    private static void StrangerNPC_PlayerGraphics_InitiateSprites(On.PlayerGraphics.orig_InitiateSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        orig(self, sLeaser, rCam);

        bool isStranger = (self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
        if (isStranger)
        {
            self.markBaseAlpha = 1f;
            
            // Body (neck fluff)
            sLeaser.sprites[0].element = Futile.atlasManager.GetElementWithName("TheStrangerBodyA");
            sLeaser.sprites[0].scaleY *= logproperty_chestHeight;

            // Eye pupils...
            StrangerSpritesLength = sLeaser.sprites.Length;
            Array.Resize<FSprite>(ref sLeaser.sprites, StrangerSpritesLength + 1);
            sLeaser.sprites[StrangerSpritesLength] = new FSprite("FaceA0", true);

            TriangleMesh.Triangle[] tris =
            [
                new TriangleMesh.Triangle(0, 1, 2),
                new TriangleMesh.Triangle(1, 2, 3),
                new TriangleMesh.Triangle(4, 5, 6),
                new TriangleMesh.Triangle(5, 6, 7),
                new TriangleMesh.Triangle(8, 9, 10),
                new TriangleMesh.Triangle(9, 10, 11),
                new TriangleMesh.Triangle(12, 13, 14),
                new TriangleMesh.Triangle(2, 3, 4),
                new TriangleMesh.Triangle(3, 4, 5),
                new TriangleMesh.Triangle(6, 7, 8),
                new TriangleMesh.Triangle(7, 8, 9),
                new TriangleMesh.Triangle(10, 11, 12),
                new TriangleMesh.Triangle(11, 12, 13)
            ];
            TriangleMesh triangleMesh = new TriangleMesh("Futile_White", tris, true, false);
            sLeaser.sprites[2] = triangleMesh;

            self.AddToContainer(sLeaser, rCam, null);
        }
    }

    private static void StrangerNPC_PlayerGraphics_Update(On.PlayerGraphics.orig_Update orig, PlayerGraphics self)
    {
        orig(self);

        bool isStranger = (self.player.isNPC && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);

        if (isStranger)
        {
            float nextAlpha = 1f - 0.22f * Mathf.Pow(UnityEngine.Random.value, 4f);
            if (self.player.dead)
                nextAlpha = 0f;

            // Trying to use lerp here just doesn't work apparently.
            self.markAlpha = nextAlpha;
        }
    }

    private static void StrangerNPC_PlayerGraphics_ApplyPalette(On.PlayerGraphics.orig_ApplyPalette orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        orig(self, sLeaser, rCam, palette);

        bool isStranger = ((self.player.isNPC || self.player.isSlugpup) && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
        if (isStranger)
        {
            // Color tail!
            TriangleMesh triangleMesh = (sLeaser.sprites[2] as TriangleMesh);
            int tailLength = triangleMesh.verticeColors.Length;
            for (int j = 0; j < tailLength; j++)
            {
                float nearnessToTailTip = (float)(j / 2) * 2f / (float)(tailLength - 1);

                float tailColorationStart = logproperty_tailColorationStart;
                triangleMesh.verticeColors[j] = StrangerNPC_GradientTailColor(tailColorationStart, Mathf.Lerp(0f, 1f, nearnessToTailTip), sLeaser.sprites[0].color);
            }
            triangleMesh.Init(FFacetType.Triangle, triangleMesh.element, tailLength);
        }

    }

    private static void PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);

        if (rCam.room.game.DEBUGMODE)
            return;

        bool isStranger = ((self.player.isNPC || self.player.isSlugpup) && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
        if (!isStranger)
            return;

        // Head!
        sLeaser.sprites[3].element = Futile.atlasManager.GetElementWithName("TheStranger" + sLeaser.sprites[3].element.name);
        sLeaser.sprites[3].y += logproperty_headpos;

        if (sLeaser.sprites.Length >= StrangerSpritesLength)
        {
            // Eye Pupils!
            int startSprite = StrangerSpritesLength;
            sLeaser.sprites[startSprite].element = Futile.atlasManager.GetElementWithName("TheStranger" + sLeaser.sprites[9].element.name);
            sLeaser.sprites[startSprite].color = new Color(1f, 1f, 1f, 2f) - rCam.currentPalette.blackColor;
            sLeaser.sprites[startSprite].isVisible = self.player.Consious;
            sLeaser.sprites[startSprite].alpha = sLeaser.sprites[9].alpha;

            sLeaser.sprites[startSprite].x = Mathf.Lerp(sLeaser.sprites[9].x, sLeaser.sprites[3].x, 0.55f);
            sLeaser.sprites[startSprite].y = Mathf.Lerp(sLeaser.sprites[9].y, sLeaser.sprites[3].y, 0.55f);
            sLeaser.sprites[startSprite].y -= 1f;

            StrangerREMTick++;
            if (StrangerREMTick % 4 == 0)
            {
                float randomEyeshift = Mathf.Pow(UnityEngine.Random.value, 0.8f);
                float randomEyeside = Mathf.Abs(-0.5f + UnityEngine.Random.value);
                StrangerREMShift = 3.0f * randomEyeside * randomEyeshift;
            }
            sLeaser.sprites[startSprite].x += StrangerREMShift;

            sLeaser.sprites[startSprite].rotation = sLeaser.sprites[9].rotation;
        }

        // Eyes, acting as eye sockets.
        sLeaser.sprites[9].element = Futile.atlasManager.GetElementWithName("TheStrangerEyeSockets" + sLeaser.sprites[9].element.name);
        sLeaser.sprites[9].color = Color.Lerp(rCam.currentPalette.blackColor, new Color(1f, 1f, 1f, 2f) - rCam.currentPalette.blackColor, self.player.npcStats.EyeColor);

        // Eye position.
        sLeaser.sprites[9].x = Mathf.Lerp(sLeaser.sprites[9].x, sLeaser.sprites[3].x, 0.8f);
        sLeaser.sprites[9].y = Mathf.Lerp(sLeaser.sprites[9].y, sLeaser.sprites[3].y, 0.8f);
        sLeaser.sprites[9].y -= 3f;


        // Legs!
        sLeaser.sprites[4].element = Futile.atlasManager.GetElementWithName("TheStranger" + sLeaser.sprites[4].element.name);

        // Body!
        sLeaser.sprites[0].y += logproperty_chestHeight;
        sLeaser.sprites[0].scaleY = logproperty_chestScaleHeight;

    }
    static float logproperty_tailColorationStart = 0.6f;
    static float logproperty_tailColorationPatternStart = 0.54f;
    static float logproperty_chestScaleHeight = 1.456f;
    
    // I would substract these by 1, but Stranger looks taller like this and you never see them crouch so.
    static float logproperty_chestHeight = 7f;
    static float logproperty_headpos = 6f;

    public static Color StrangerNPC_GradientTailColor(float tailColorationStart, float nearnessToTailTip, Color bodyColor)
    {
        if (nearnessToTailTip < tailColorationStart)
            return bodyColor;

        // I can use any bodypart's color, so... this should be fine?
        float gradientPatternsGradient = nearnessToTailTip / (1f - logproperty_tailColorationPatternStart) ;
        Color gradColor = Color.Lerp( StrangerNPC_TailA, StrangerNPC_TailB, StrangerNPC_GradientTailColorationFormula(1f - gradientPatternsGradient) );
        return Color.Lerp(bodyColor, gradColor, nearnessToTailTip);
    }

    static Color StrangerNPC_TailA = new Color(0.4f, 0.38f, 0.43f);
    static Color StrangerNPC_TailB = new Color(0.88f, 0.84f, 0.48f);
    // Returns between 0 and 1.
    public static float StrangerNPC_GradientTailColorationFormula(float x)
    {
        // Made this formula with Desmos!
        float a = Mathf.PI * ( -6f - (2.5f * 8f * x) );
        float b = 59f;
        float c = 8f * x;
        float formula = Mathf.Sin( (a/b) * c );
        return Mathf.Max(0, formula);
    }

}

public class SlugNPCControl : UpdatableAndDeletable
{
    public SlugNPCControl(Room room)
    {
        this.room = room;
        this.entryPipes = new List<int>();
        this.npcID = this.room.game.GetNewID();
    }
    public EntityID npcID;
    public bool npcIsPup = false;
    public List<int> entryPipes;
    public Vector2 targetPos;
    public Vector2 spawnPos;
    public int waitTillWalk;
    public int waitTimer;
    public AbstractCreature npc;
    public bool npcSpawned;
    public float xTarget;
    public Player foundPlayer;
    public bool playerZoneTriggered;
    public int foundPlayerEntryNode;
    public bool useController;


    public override void Update(bool eu)
    {
        if (this.room == null)
        {
            return;
        }
        base.Update(eu);
        if (!this.room.game.IsStorySession || !this.MetStartConditions())
        {
            ShuqingRemixFeatures.Logger.LogMessage("Destroying NPC script: Cutscene quit conditions met.");
            
            this.Destroy();
            return;
        }
        if (!this.room.readyForAI)
        {
            return;
        }
        if (this.foundPlayer == null)
        {
            this.foundPlayerEntryNode = -1;
        }
        Player player = null;
        float num = 0f;
        for (int i = 0; i < this.room.game.Players.Count; i++)
        {
            Player player2 = null;
            if (this.room.game.Players[i].realizedCreature != null && !this.room.game.Players[i].realizedCreature.dead)
            {
                player2 = (this.room.game.Players[i].realizedCreature as Player);
            }
            if (player2 != null)
            {
                float num2 = 99999f;
                if (player2.room == this.room)
                {
                    if (this.npcSpawned && this.npc != null && this.npc.realizedCreature != null)
                    {
                        num2 = Vector2.Distance(player2.mainBodyChunk.pos, this.npc.realizedCreature.mainBodyChunk.pos);
                    }
                    else
                    {
                        num2 = Vector2.Distance(player2.mainBodyChunk.pos, this.spawnPos);
                    }
                }
                if (player == null || num2 < num)
                {
                    player = player2;
                    num = num2;
                }
            }
        }
        if (player != null)
        {
            this.foundPlayer = player;
        }
        if (this.foundPlayer != null && this.foundPlayer.room != null && this.foundPlayer.room.abstractRoom.index != this.room.abstractRoom.index)
        {
            this.foundPlayerEntryNode = -1;
        }
        if (this.foundPlayer != null && this.foundPlayerEntryNode == -1)
        {
            for (int j = 0; j < this.room.game.shortcuts.transportVessels.Count; j++)
            {
                ShortcutHandler.ShortCutVessel shortCutVessel = this.room.game.shortcuts.transportVessels[j];
                if (shortCutVessel.room.index == this.room.abstractRoom.index && shortCutVessel.creature == this.foundPlayer)
                {
                    int num3 = -1;
                    float num4 = -1f;
                    for (int k = 0; k < shortCutVessel.room.nodes.Length; k++)
                    {
                        if (shortCutVessel.room.nodes[k].type == AbstractRoomNode.Type.Exit)
                        {
                            float num5 = shortCutVessel.room.realizedRoom.ShortcutLeadingToNode(k).StartTile.FloatDist(shortCutVessel.pos);
                            if (num4 == -1f || num5 < num4)
                            {
                                num3 = k;
                                num4 = num5;
                            }
                        }
                    }
                    this.foundPlayerEntryNode = num3;
                }
            }
        }
        if (!this.entryPipes.Contains(this.foundPlayerEntryNode))
        {
            return;
        }
        if (!this.npcSpawned)
        {
            this.npc = new AbstractCreature(this.room.world, StaticWorld.GetCreatureTemplate(MoreSlugcatsEnums.CreatureTemplateType.SlugNPC), null, this.room.ToWorldCoordinate(this.spawnPos), this.npcID);

            (this.npc.state as PlayerState).forceFullGrown = !this.npcIsPup;


            this.room.abstractRoom.AddEntity(this.npc);
            this.npc.RealizeInRoom();
            this.npcSpawned = true;
            this.npc.saveCreature = false;
            this.npc.destroyOnAbstraction = true;

            //this.room.game.GetStorySession.saveState.LogOEEncounter(this.room.abstractRoom.name);
        }
        if (this.npcSpawned && this.npc != null)
        {
            if (this.npc.state.dead)
            {
                this.npc.destroyOnAbstraction = false;
                this.npc.saveCreature = true;
            }
            if (this.useController)
            {
                if ((this.npc.realizedCreature as Player).controller == null)
                {
                    (this.npc.realizedCreature as Player).controller = new SlugNPCControl.NPCController(this);
                }
                (this.npc.abstractAI as SlugNPCAbstractAI).toldToStay = null;
            }
            else if ((this.npc.realizedCreature as Player).controller != null)
            {
                (this.npc.realizedCreature as Player).controller = null;
            }
            if (this.xTarget == 0f || (this.foundPlayer.mainBodyChunk.pos.x <= this.xTarget && this.foundPlayer.room == this.room))
            {
                this.playerZoneTriggered = true;
            }
            if (this.playerZoneTriggered)
            {
                this.waitTimer++;
                if (this.isWalking())
                {
                    if (!this.useController && (this.npc.abstractAI as SlugNPCAbstractAI).toldToStay == null)
                    {
                        (this.npc.abstractAI as SlugNPCAbstractAI).toldToStay = new WorldCoordinate?(this.room.ToWorldCoordinate(this.targetPos));
                    }
                    this.WhileWalking();
                }
                else
                {
                    this.WhileWaiting();
                }
                if (this.npc.Room != this.room.abstractRoom && (this.npc.realizedCreature == null || !this.npc.realizedCreature.inShortcut))
                {
                    Custom.Log(new string[]
                    {
                                "Removed NPC and cleaned event"
                    });
                    this.npc.realizedCreature.room.RemoveObject(this.npc.realizedCreature);
                    this.npc.Room.RemoveEntity(this.npc);
                    this.npc.Destroy();
                    this.npc = null;
                    this.Destroy();
                }
            }
        }
    }

    public virtual bool MetStartConditions()
    {
        return true;
    }


    public virtual void WhileWaiting()
    {
        Player player = this.npc.realizedCreature as Player;
        if (!player.standing)
        {
            player.animation = Player.AnimationIndex.StandUp;
            player.standing = true;
        }
    }

    public virtual void WhileWalking() {}

    public virtual Player.InputPackage ControllerInput() => default(Player.InputPackage);
    public bool isWalking() => this.waitTimer >= this.waitTillWalk;


    public class NPCController : Player.PlayerController
    {
        public override Player.InputPackage GetInput()
        {
            return this.owner.ControllerInput();
        }
        public NPCController(SlugNPCControl owner)
        {
            this.owner = owner;
        }
        public SlugNPCControl owner;
    }
}

public class StrangerEnding : SlugNPCControl
{
    public StrangerEnding(Room room) : base(room)
    {
        //this.spawnPos = new Vector2(80f, 175f);
        //this.targetPos = new Vector2(50f, 90f);
        this.spawnPos = new Vector2(648f, 190f);
        this.waitTillWalk = 12000;
        this.useController = true;
        this.entryPipes.Add(1);
        this.entryPipes.Add(0);
        this.npcID.setAltSeed(ShuqingRemixFeatures.TheStrangerID.number);
    }

    public override bool MetStartConditions()
    {
        if (this.room.game == null)
            return true;
        if (this.room.game.GetStorySession == null)
            return true;
        if (this.room.game.GetStorySession.saveState == null)
            return true;

        return (this.room.game.GetStorySession.saveState.deathPersistentSaveData.altEnding != true);
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
    }

    public override Player.InputPackage ControllerInput()
    {
        return base.ControllerInput();
    }

    public override void WhileWalking()
    {
        base.WhileWalking();
    }

    public bool WarpCondition()
    {
        return false;
    }
}

