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
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using UnityEngine;
using Color = UnityEngine.Color;


namespace ShuqingRemix.SlugNPCs
{ 
    public class SlugNPCHooks
    {
        public static void Hook()
        {
            On.RoomSpecificScript.AddRoomSpecificScript += StrangerNPC_AddRoomSpecificScript;
            
            On.Player.ctor += StrangerNPC_ctor;
            TheStrangerGraphicsHooks.Hook();
        }
        public static void Unhook()
        {
            On.RoomSpecificScript.AddRoomSpecificScript -= StrangerNPC_AddRoomSpecificScript;

            On.Player.ctor -= StrangerNPC_ctor;
            TheStrangerGraphicsHooks.Unhook();
        }


        private static void StrangerNPC_AddRoomSpecificScript(On.RoomSpecificScript.orig_AddRoomSpecificScript orig, Room room) 
        {
            orig(room);
            
            string name = room.abstractRoom.name.ToUpper();
            if (name == "RWS_SHUQEND" && room.game.IsStorySession && room.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name)
            {
                ShuqingRemixFeatures.Logger.LogMessage("Stranger ending script instanced!");
                room.AddObject( new StrangerEnding(room) );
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

            TheStrangerModuleManager.PlayerModules.Add(self, new TheStrangerModuleManager.TheStrangerModule(self));
        }
    }

    internal class TheStrangerModuleManager
    {
        public static readonly ConditionalWeakTable<Player, TheStrangerModuleManager.TheStrangerModule> PlayerModules = new ConditionalWeakTable<Player, TheStrangerModuleManager.TheStrangerModule>();

        internal class TheStrangerModule
        {
            public TheStrangerModule(Player player)
            {
                this.playerRef = new WeakReference<Player>(player);
            }
            private WeakReference<Player> playerRef;

            public int StrangerSpritesLength;
            public int StrangerREMTick = 0;
            public float StrangerREMShift = 0f;
        }
    }
}