using BepInEx.Logging;
using MonoMod.RuntimeDetour;
using MoreSlugcats;
using RWCustom;
using Shuqing.ShuqingPlayer;
using SlugBase.DataTypes;
using SlugBase.SaveData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;

namespace ShuqingRemix.SlugNPCs;


public class SlugNPCHooks
{
    public static void Hook()
    {
        On.RoomSpecificScript.AddRoomSpecificScript += StrangerNPC_AddRoomSpecificScript;

        /*
        On.Player.GetInitialSlugcatClass += StrangerNPC_GetInitialSlugcatClass;
        On.PlayerGraphics.ctor += StrangerNPC_PlayerGraphics;
        */
        On.Player.ctor += StrangerNPC_ctor;
        On.PlayerGraphics.Update += StrangerNPC_PlayerGraphics_Update;
    }
    public static void Unhook()
    {
        On.RoomSpecificScript.AddRoomSpecificScript -= StrangerNPC_AddRoomSpecificScript;

        /*
        On.Player.GetInitialSlugcatClass -= StrangerNPC_GetInitialSlugcatClass;
        On.PlayerGraphics.ctor -= StrangerNPC_PlayerGraphics;
        */
        On.Player.ctor -= StrangerNPC_ctor;
        On.PlayerGraphics.Update -= StrangerNPC_PlayerGraphics_Update;
    }


    private static void StrangerNPC_AddRoomSpecificScript(On.RoomSpecificScript.orig_AddRoomSpecificScript orig, Room room) 
    {
        string name = room.abstractRoom.name.ToUpper();
        if (name == "GATE_RWS_LF" && room.game.IsStorySession && room.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name)
        {
            ShuqingRemixFeatures.Logger.LogMessage("Stranger ending script instanced!");
            room.AddObject( new  StrangerEnding(room) );
        }
    }

    private static void StrangerNPC_ctor(On.Player.orig_ctor orig, Player self, AbstractCreature abstractCreature, World world)
    {
        orig(self, abstractCreature, world);

        bool isStranger = (abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
        if (isStranger)
        {
            ShuqingRemixFeatures.Logger.LogMessage("THIS PUP IS THE STRANGER.");
            self.npcStats.Dark = false;
            self.npcStats.EyeColor = Mathf.Pow(UnityEngine.Random.Range(0f, 1f), 2f - 0.9f * 1.5f);
        }
    }

    private static void StrangerNPC_PlayerGraphics_Update(On.PlayerGraphics.orig_Update orig, PlayerGraphics self)
    {
        orig(self);

        bool isStranger = (self.player.isNPC && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);

        if (isStranger)
        {
            self.markBaseAlpha = 1f;

            self.markAlpha = Custom.LerpAndTick(self.markAlpha, 1f + Mathf.Pow(UnityEngine.Random.value, 4f), 0.1f, 0.033333335f);
            //Custom.LerpAndTick(self.markAlpha, Mathf.Clamp(Mathf.InverseLerp(30f, 80f, (float)self.player.touchedNoInputCounter) - UnityEngine.Random.value * Mathf.InverseLerp(80f, 30f, (float)self.player.touchedNoInputCounter), 0f, 1f) * self.markBaseAlpha, 0.1f, 0.033333335f);
        }
    }

    private static void PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);

        bool isStranger = (self.player.isNPC && self.player.abstractCreature.ID.RandomSeed == ShuqingRemixFeatures.TheStrangerID.RandomSeed);
        if (!isStranger)
            return;

        bool flag = sLeaser.sprites.Length > 9 && sLeaser.sprites[9] != null;
        if (!flag)
            return;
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
        if (!this.room.game.IsStorySession )// || this.room.game.GetStorySession.saveState.deathPersistentSaveData.altEnding)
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
        this.spawnPos = new Vector2(80f, 175f);
        this.targetPos = new Vector2(50f, 90f);
        this.waitTillWalk = 12000;
        this.useController = true;
        this.entryPipes.Add(1);
        this.entryPipes.Add(0);
        this.npcID.setAltSeed(ShuqingRemixFeatures.TheStrangerID.number);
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

