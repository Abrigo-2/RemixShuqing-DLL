using HUD;
using IL;
using MoreSlugcats;
using On;
using ShuqingRemix;
using System;
using System.Text.RegularExpressions;
using UnityEngine;
using Music;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using RWCustom;
using static ShuqingRemixConversationID;
using DevInterface;
using SlugBase.SaveData;
using SlugBase.Assets;

public class ShuqingRemixConversationID
{
    public static Conversation.ID Unidentified;
    public static PlacedObject.Type ConversationSpeaker;

    public static void RegisterValues()
    {
        Unidentified = new Conversation.ID("Unidentified", true);
        ConversationSpeaker = new PlacedObject.Type("ConversationSpeaker", true);
    }

    public static void UnregisterValues()
    {
        if (Unidentified != null) { Unidentified.Unregister(); Unidentified = null; }
        if (ConversationSpeaker != null) { ConversationSpeaker.Unregister(); ConversationSpeaker = null; }
    }
}


namespace ShuqingRemix
{
    internal class ShuqingRemixStoryChanges
    {
        public void Hook()
        {
            On.GhostConversation.AddEvents += this.Ghost_AddEvents;
            ShuqingRemixConversationID.RegisterValues();

            On.Room.Loaded += Room_Loaded;
            On.PlacedObject.GenerateEmptyData += ConversationSpeaker_GenerateEmptyData;
            On.DevInterface.ObjectsPage.CreateObjRep += ConversationSpeaker_CreateObjRep;

            On.Menu.SlugcatSelectMenu.SlugcatPage.AddAltEndingImage += Add_ShuqingBack_AltEndingImage;
        }

        public void Unhook()
        {
            On.GhostConversation.AddEvents -= this.Ghost_AddEvents;
            ShuqingRemixConversationID.UnregisterValues();

        }

        // Overwrite existing echo dialogue.
        private static void Text(GhostConversation conversation, string text)
        {
            conversation.events.Add(new Conversation.TextEvent(conversation, 0, text, 0));
        }

        private void Ghost_AddEvents(On.GhostConversation.orig_AddEvents orig, GhostConversation self)
        {
            if (self.ghost.room.world.game.StoryCharacter == ShuqingRemixFeatures.Shuqing_Name || self.id == Conversation.ID.Ghost_LF)
            {
                Text(self, "Funny... Very funny.");
                Text(self, "A rusting, staleness lingers in the air, as vapid humidity condenses.");
                Text(self, "The weather has become... unbearable. I envy not your pointed snout.");
                Text(self, "Yet the grasses linger the same, gingerly frolicking with the wind.");
                Text(self, "Most... amusing.");
                return;
            }
            else 
            { 
                orig(self); 
            }
            
        }

        // Add the custom phantom speaker.
        private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
        {
            orig(self);

            if (self.game != null)
            {
                for (int i = 0; i < self.roomSettings.placedObjects.Count; i++)
                {
                    if (self.roomSettings.placedObjects[i].type == ShuqingRemixConversationID.ConversationSpeaker)
					{
                        self.AddObject(new PhantomConversationSpeaker(self, self.roomSettings.placedObjects[i]));
                    }
                }
            }
        }

        private static void ConversationSpeaker_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
        {
            if (self.type == ShuqingRemixConversationID.ConversationSpeaker)
            {
                self.data = new PlacedObject.ResizableObjectData(self);
                return;
                
            }
            orig( self);
        }

        private static void ConversationSpeaker_CreateObjRep(On.DevInterface.ObjectsPage.orig_CreateObjRep orig, DevInterface.ObjectsPage self, PlacedObject.Type tp, PlacedObject pObj)
        {
            if (tp == ShuqingRemixConversationID.ConversationSpeaker)
            {
                if (pObj == null)
                {
                    pObj = new PlacedObject(tp, null);
                    pObj.pos = self.owner.room.game.cameras[0].pos + Vector2.Lerp(self.owner.mousePos, new Vector2(-683f, 384f), 0.25f) + Custom.DegToVec(UnityEngine.Random.value * 360f) * 0.2f;
                    self.RoomSettings.placedObjects.Add(pObj);
                }

                PlacedObjectRepresentation placedObjectRepresentation = null;
                placedObjectRepresentation = new ResizeableObjectRepresentation(self.owner, tp.ToString() + "_Rep", self, pObj, tp.ToString(), true);

                if (placedObjectRepresentation != null)
                {
                    self.tempNodes.Add(placedObjectRepresentation);
                    self.subNodes.Add(placedObjectRepresentation);
                }
            }
            else
            {
                orig(self, tp, pObj);
            }
            
        }


        // Add alt ending scene.
        public void Add_ShuqingBack_AltEndingImage(On.Menu.SlugcatSelectMenu.SlugcatPage.orig_AddAltEndingImage orig, Menu.SlugcatSelectMenu.SlugcatPage self)
        {
            if (self.slugcatNumber == ShuqingRemixFeatures.Shuqing_Name)
            {
                Menu.MenuScene.SceneID sceneID = ShuqingRemixFeatures.Shuqing_AltEndScene_ID;

                self.imagePos = new Vector2(683f, 484f);
                self.sceneOffset = default(Vector2);
                self.slugcatDepth = 1f;

                CustomScene AltEndScene;
                if (SlugBase.Assets.CustomScene.Registry.TryGet(sceneID, out AltEndScene))
                {
                    self.sceneOffset = (Vector2)AltEndScene.SelectMenuOffset;
                    self.sceneOffset.x = self.sceneOffset.x - 
                        (1366f - self.menu.manager.rainWorld.options.ScreenSize.x) / 2f;
                    self.slugcatDepth = (float)AltEndScene.SlugcatDepth;
                }

                // Enable flatmode if not the higgest quality setting. Should check it out with slugbase...
                //this.flatMode = (menu.manager.rainWorld.flatIllustrations || (ModManager.MMF && (menu.manager.rainWorld.options.quality == Options.Quality.MEDIUM || menu.manager.rainWorld.options.quality == Options.Quality.LOW)));

                self.slugcatImage = new Menu.InteractiveMenuScene(self.menu, self, sceneID);
                self.subObjects.Add(self.slugcatImage);
            }
            else
            {
                orig(self);
            }
        }
        

    }
}

public class PhantomConversationSpeaker : UpdatableAndDeletable, Conversation.IOwnAConversation
{

    public DialogBox dialogBox;
    /*
    {
        get
        {
            if (this.currentConversation != null)
            {
                return this.currentConversation.dialogBox;
            }
            if (this.room.game.cameras[0].hud.dialogBox == null)
            {
                this.room.game.cameras[0].hud.InitDialogBox();
            }
            return this.room.game.cameras[0].hud.dialogBox;
        }
    }
    */

    public PhantomConversationSpeaker(Room room, PlacedObject placedObject)
    {
        this.placedObject = placedObject;
        this.pos = placedObject.pos;
        this.rad = (placedObject.data as PlacedObject.ResizableObjectData).Rad;
        this.room = room;

        this.conversationSaveID = room.roomSettings.name + "-PhantomSpoke";
        this.conversationStartedAndSaved = room.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(conversationSaveID);
    }
    public Vector2 pos;
    public float rad;
    public PlacedObject placedObject;
    public PhantomConversation currentConversation;
    public bool conversationActive;

    private string conversationSaveID;
    private bool conversationStartedAndSaved;
    private int conversationStartedButPlayerLeftCounter;


    // heck yeah babei lemme just hardcode a buncha values letsgoooooooo
    public override void Update(bool eu)
    {
        if (endingStarted)
        {
            endingStartCounter++;
            if (endingStartCounter > endingStartCounterMax)
            {
                StartAltEnding();
                endingStarted = false;
                endingStartCounter = 0;
                return;
            }
        }

        base.Update(eu);

        if (this.room.game.session is not StoryGameSession)
        {
            return;
        }

        // Currently playing message.
        else if (this.currentConversation != null && this.conversationActive)
        {
            this.currentConversation.Update();
            if (!this.room.ViewedByAnyCamera(this.pos, 100f))
            {
                this.conversationStartedButPlayerLeftCounter++;
            }
            else { this.conversationStartedButPlayerLeftCounter = 0; }
            
            if (this.currentConversation.slatedForDeletion )//|| this.conversationStartedButPlayerLeftCounter > 40)
            {
                this.conversationActive = false;
            }
        }


        // Stop message from starting if it has already begun.
        else if (this.currentConversation != null || this.conversationActive || this.conversationStartedAndSaved)
        {
            return;
        }
        else
        {
            for (int i = 0; i < this.room.game.Players.Count; i++)
            {
                if (this.room.game.Players[i].Room == this.room.abstractRoom)
                {
                    if  ( 
                        this.room.game.Players[i].realizedCreature != null 
                        && Custom.DistLess(
                            this.room.game.Players[i].realizedCreature.mainBodyChunk.pos, 
                            this.pos, this.rad)
                        )
                    {
                        this.StartConversation();
                    }
                }
            }
        }
    }

    private void StartConversation()
    {
        if (this.room.game.cameras[0].hud.dialogBox == null)
        {
            this.room.game.cameras[0].hud.InitDialogBox();
        }
        this.currentConversation = new PhantomConversation(ShuqingRemixConversationID.Unidentified, this, this.room.game.cameras[0].hud.dialogBox);
        this.conversationActive = true;

        room.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(conversationSaveID);
        this.conversationStartedAndSaved = true;
    }

    public string ReplaceParts(string s)
    {
        return s;
    }
    public void SpecialEvent(string eventName)
    {
        if (eventName == "RivEndingFade")
        {
            RainWorldGame.BeatGameMode(this.room.game, false);
            RoomSettings.RoomEffect effect = this.room.roomSettings.GetEffect(MoreSlugcatsEnums.RoomEffectType.Advertisements);
            if (effect != null)
            {
                effect.amount = 0f;
            }
            this.room.AddObject(new FadeOut(this.room, Color.black, 200f, false));
        }
        if (eventName == "RivEndingCredits")
        {
            this.endingStarted = true;
        }
    }

    public bool endingStarted;
    public int endingStartCounter;
    public int endingStartCounterMax = 220;
    private void StartAltEnding()
    {
        Room room = this.room;
        RainWorldGame game = room.game;
        ProcessManager manager = game.manager;
        RainWorld rainWorld = manager.rainWorld;
        PlayerProgression progression = rainWorld.progression;
        SaveState state = game.GetStorySession.saveState;
        DeathPersistentSaveData data = state.deathPersistentSaveData;

        game.cameras[0].ExitCutsceneMode();
        MusicPlayer musicPlayer = manager.musicPlayer;
        if (musicPlayer != null)
        {
            musicPlayer.FadeOutAllSongs(20f);
        }
        //CustomScene selectMenuScene;
        /*if ( SlugBase.Assets.CustomScene.Registry
            .TryGet(ShuqingRemixFeatures.Shuqing_SelectMenuScene_ID, out selectMenuScene) )
        {
            selectMenuScene.SetSelectMenuScene(state, ShuqingRemixFeatures.Shuqing_AltEndScene_ID);
        }*/

        bool flag2 = !rainWorld.saveBackedUp;
        if (flag2)
        {
            rainWorld.saveBackedUp = true;
            progression.BackUpSave("_Backup");
        }
        SaveState.forcedEndRoomToAllowwSave = "RWS_emhillshelt2";
        state.SessionEnded(game, true, false);
        SaveState.forcedEndRoomToAllowwSave = "";

        manager.statsAfterCredits = true;
        manager.desiredCreditsSong = "RW_8 - Sundown";
        manager.RequestMainProcessSwitch(ProcessManager.ProcessID.Credits);

        SlugBase.Assets.CustomScene.SetSelectMenuScene(state, ShuqingRemixFeatures.Shuqing_AltEndScene_ID);
        data.altEnding = true;
        data.ascended = false;
        manager.specialUnlockText = "";
        state.denPosition = "RWS_emhillshelt2";
        progression.SaveWorldStateAndProgression(false);
    }

}


public class PhantomConversation : Conversation
{
    // Token: 0x06001759 RID: 5977 RVA: 0x001A2CCE File Offset: 0x001A0ECE
    public PhantomConversation(Conversation.ID id, PhantomConversationSpeaker speaker, DialogBox dialogBox) : base(speaker, id, dialogBox)
    {
        this.speaker = speaker;
        this.currentSaveFile = speaker.room.game.StoryCharacter;
        this.AddEvents();
    }

    private static void AddText(PhantomConversation conversation, string text)
    {
        conversation.events.Add(new Conversation.TextEvent(conversation, 0, text, 20));
    }
    private static void AddSpecialEvent(PhantomConversation conversation, string eventName, int wait=0)
    {
        conversation.events.Add(new Conversation.SpecialEvent(conversation, wait, eventName));
    }


    public override void AddEvents()
    {
        // ignore the ID mwahahhaha
        if (speaker.room.roomSettings.name == "lf_b05")
        {
            AddText(this, "Behold this empty husk of a land... <LINE>losers.");
            AddSpecialEvent(this, "RivEndingFade");
            AddSpecialEvent(this, "RivEndingCredits");
            //AddText(this, "It is sad... And moldy!");
            //AddText(this, "Behold this empty husk of a land... losers.");
            //AddText(this, "It is sad... And joldy!");

        }
        else if (speaker.room.roomSettings.name == "rws_a6gate")
        {
            AddText(this, "ENDING REACHED");
            AddSpecialEvent(this, "RivEndingFade");
            AddSpecialEvent(this, "RivEndingCredits");
        }
    }

    // Token: 0x04001510 RID: 5392
    public PhantomConversationSpeaker speaker;
}
