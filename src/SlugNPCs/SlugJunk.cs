using BepInEx.Logging;
using MonoMod.RuntimeDetour;
using MoreSlugcats;
using RWCustom;
using SlugBase.SaveData;
using Shuqing.ShuqingPlayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;

namespace ShuqingRemix.SlugNPCs
{
    public class SlugNPCHooksJunk
    {
        public static bool IsSpawningPlayer { get; set; }
        public static readonly Dictionary<Player, SlugcatStats> ExtraPlayerStats = new Dictionary<Player, SlugcatStats>();
        public static Vector2 RealizingStrangerNPCPos;

        public static void Hook()
        {
            /*
            try
            {
                MethodInfo getStatsMethod = typeof(Player).GetProperty(nameof(Player.slugcatStats)).GetGetMethod();
                if (getStatsMethod != null)
                {
                    //_ = new Hook(getStatsMethod, OnGetSlugcatStats);
                }
                On.Player.GetInitialSlugcatClass += PlayerOnGetInitialSlugcatClass;
                On.Player.checkInput += PlayerOncheckInput;
            }
            catch (Exception ex)
            {
                ShuqingRemixFeatures.Logger.LogError(string.Format("Error applying PlayerHooks: {0}", ex));
            }
            */
        }
        public static void Unhook()
        {
            /*
            On.Player.GetInitialSlugcatClass -= PlayerOnGetInitialSlugcatClass;
            On.Player.checkInput -= PlayerOncheckInput;
            */
        }


        private static void Room_Loaded(On.Room.orig_Loaded orig, Room room)
        {
            orig(room);

            if (room.game != null)
            {
                for (int i = 0; i < room.roomSettings.placedObjects.Count; i++)
                {
                    /*
                    if (room.roomSettings.placedObjects[i].type == DevtoolsType.StrangerNPCSpot)
                    {
                        
                        SlugBaseSaveData slugbaseDeathData = SlugBase.SaveData.SaveDataExtension.GetSlugBaseData(room.game.GetStorySession.saveState.deathPersistentSaveData);
                        if (slugbaseDeathData.TryGet("met_Stranger", out bool t) == true)
                            return;
                        slugbaseDeathData.Set("met_Stranger", true);
                        
                        SlugcatStats.Name slugName = SlugcatStats.Name.White;

                        Vector2 pos = (room.roomSettings.placedObjects[i] as PlacedObject).pos;
                        RealizingStrangerNPCPos = pos;

                        AbstractCreature abstractCreature = new AbstractCreature(room.world, StaticWorld.GetCreatureTemplate(MoreSlugcatsEnums.CreatureTemplateType.SlugNPC), null, room.GetWorldCoordinate(pos), ShuqingRemixFeatures.TheStrangerID);
                        abstractCreature.state = new PlayerNPCState(abstractCreature, 0);

                        (abstractCreature.state as PlayerNPCState).foodInStomach = 1;

                        room.abstractRoom.AddEntity(abstractCreature);
                        abstractCreature.pos.abstractNode = 0;
                        abstractCreature.placedObjectOrigin = room.SetAbstractRoomAndPlacedObjectNumber(room.abstractRoom.name, i);

                        ShuqingRemixFeatures.IsSpawningPlayer = true;
                        Player player = new Player(abstractCreature, room.game.world);
                        ShuqingRemixFeatures.IsSpawningPlayer = false;
                        ShuqingRemixFeatures.ExtraPlayerStats[player] = new SlugcatStats(slugName, false);
                        ApplySlugcatProperties(player, slugName);
                        abstractCreature.abstractAI = new SlugNPCAbstractAI(room.game.world, player.abstractCreature)
                        {
                            RealAI = new SlugNPCAI(player.abstractCreature, room.game.world)
                        };
                        
                    }
                    */
                }
            }
        }
        private static SlugcatStats OnGetSlugcatStats(Func<Player, SlugcatStats> orig, Player self)
        {
            SlugcatStats extraStats;
            bool flag = ExtraPlayerStats.TryGetValue(self, out extraStats);
            SlugcatStats result;
            if (flag)
            {
                result = extraStats;
            }
            else
            {
                result = orig(self);
            }
            return result;
        }
        private static void ApplySlugcatProperties(Player player, SlugcatStats.Name slugName)
        {
            player.SlugCatClass = slugName;
            if (player.playerState != null)
            {
                player.playerState.slugcatCharacter = slugName;
                player.playerState.forceFullGrown = true;
            }
            player.setPupStatus(false);

            if (player.slugcatStats != null)
            {
                player.slugcatStats.name = slugName;
                IntVector2 foodNeeded = SlugcatStats.SlugcatFoodMeter(slugName);
                player.slugcatStats.maxFood = foodNeeded.x;
                player.slugcatStats.foodToHibernate = foodNeeded.y;
            }

            if (player.playerState != null && player.slugcatStats != null)
                player.playerState.foodInStomach = player.slugcatStats.maxFood;
        }
        private static void PlayerOncheckInput(On.Player.orig_checkInput orig, Player self)
        {
            try
            {
                if (ModManager.MSC && self.abstractCreature.creatureTemplate.type == MoreSlugcatsEnums.CreatureTemplateType.SlugNPC)
                {
                    if (self.input != null && self.input.Length != 0)
                    {
                        for (int i = self.input.Length - 1; i > 0; i--)
                        {
                            self.input[i] = self.input[i - 1];
                        }
                    }
                    if (self.stun == 0 && !self.dead && self.AI != null)
                    {
                        self.AI.Update();
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                ShuqingRemixFeatures.Logger.LogError(string.Format("Error in PlayerOncheckInput custom handling: {0}", ex));
            }
            orig(self);
        }



    }
}
