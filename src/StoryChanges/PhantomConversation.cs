using DevInterface;
using HUD;
using IL;
using MoreSlugcats;
using Music;
using On;
using RWCustom;
using ShuqingRemix;
using SlugBase.Assets;
using SlugBase.SaveData;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ShuqingRemix.StoryChanges
{
    // Stores the dialogues for all Phantom conversations!!
    public class PhantomConversation : Conversation
    {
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
        private static void AddSpecialEvent(PhantomConversation conversation, string eventName, int wait = 0)
        {
            conversation.events.Add(new Conversation.SpecialEvent(conversation, wait, eventName));
        }


        // I could and probably should split these off somewhere else, where it's more readable.
        // But this works, so.
        public override void AddEvents()
        {
            if (speaker.room.roomSettings.name == "lf_b05")
            {
                AddText(this, "Behold this empty husk of a land... <LINE>losers.");
                AddText(this, "It is sad... And moldy!");
                AddText(this, "Behold this empty husk of a land... <LINE>losers.");
                AddText(this, "It is sad... And joldy!");

            }
            else if (speaker.room.roomSettings.name == "rws_shuqend")
            {
                // Change intro dialogue based on current karma level.
                int karma = speaker.room.game.GetStorySession.saveState.deathPersistentSaveData.karma;

                string playername = "beast";

                AddText(this, "Took you long enough.");
                AddText(this, "Did you expect me to hold your paw?<LINE>I've been waiting here for ages!");
                AddText(this, "Now, let's see how you did...");
                if (karma <= 1)
                {
                    AddText(this, "...you look dirty, squalid, miserable, etc, among others.");
                    AddText(this, "That might be a problem, since I was counting on you being<LINE> able to keep up... Oh well. I'll figure that out.");
                }
                else if (karma == 2)
                {
                    playername = "friend";
                    AddText(this, "You look... okay. Nice. I was hoping you wouldn't become<LINE>lizard grub by the time I found you, and you've succeeded in<LINE>not doing that. Good job.");
                }
                else if (karma <= 6)
                {
                    playername = "survivor";
                    AddText(this, "...what's this? There's not a scratch on you! Amazing! ");
                    AddText(this, "You have officialy survived. Clap clap. Consider yourself psychologically <LINE>patted on the back, which I'd normally do physically.");
                }
                else if (karma <= 8)
                {
                    playername = "survivor";
                    AddText(this, "...Interesting. You turned out better than expected.<LINE>Much better than expected.");
                    AddText(this, "Maybe abandonment is actually kinda good for you?<LINE>...What, I'm kidding! It's funny! Yes it is!");
                }
                else
                {
                    playername = "cheater";
                    AddText(this, "...how did you get 10 karma?");
                }


                AddText(this, "Unforunately, there seems to be a huge wall in the way. <LINE>There's no way around it. Don't even try.");
                AddText(this, "But! It's fine! It's totally fine!<LINE>At least I know where you're at.");
                AddText(this, "Now, please do us both a favor and remain STILL while <LINE>I make my way over there. Can you do that? Excellent!");
                AddText(this, "I'll see you soon, little <PLAYERNAME>.".Replace("<PLAYERNAME>", playername));

                AddSpecialEvent(this, "RivEndingFade");
                AddSpecialEvent(this, "RivEndingCredits");
            }
            else if (speaker.room.roomSettings.name == "rws_lizai")
            {
                AddText(this, "Hey! Stop! Wait a second!");
                AddText(this, "Hello! It is me. The quote-unquote \"developer\".");
                AddText(this, "I say, in quotes, because most of the cool stuff <LINE>in this mod, is made by other people!");
                AddText(this, "I hope I've managed to make a somewhat tone-cohesive campaign. <LINE>Hope it was worth your time!");
                AddText(this, "For the Shuqing's developer: Hi! <LINE>During the ascension cutscene, you can disable the Shuqing's glow with <LINE>PlayerGraphic's \"inEndingRoom\" property...! I think!");
                AddText(this, "For the Southwest Exit's developer: Hi! <LINE>please please pleaseee split the region into smaller chunks. <LINE>My laptop is low-end and it makes it whirr like crazy!");

                AddText(this, "Speaking of which...! The ascension ending! <LINE>You're curious, aren't you! Wanna see it?");
                AddText(this, "Then follow the cable exiting my chamber! It should take you toward <LINE>those gates in Farm Arrays you couldn't access before.");
                AddText(this, "Make sure not to trip down on your way there! Toodles~");
            }
        }

        public PhantomConversationSpeaker speaker;
    }

    public class PhantomConversationSpeaker : UpdatableAndDeletable, Conversation.IOwnAConversation
    {
        public DialogBox dialogBox;

        public PhantomConversationSpeaker(Room room, PlacedObject placedObject)
        {
            this.placedObject = placedObject;
            this.pos = placedObject.pos;
            this.rad = (placedObject.data as PlacedObject.ResizableObjectData).Rad;
            this.room = room;

            this.players = room.game.Players;

            this.conversationSaveID = room.roomSettings.name + "-PhantomSpoke";
            this.conversationStartedAndSaved = room.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(conversationSaveID);

            this.id = room.roomSettings.name;
        }
        public Vector2 pos;
        public float rad;
        public PlacedObject placedObject;
        public PhantomConversation currentConversation;
        public string id;
        private List<AbstractCreature> players;

        public bool conversationActive;
        private string conversationSaveID;
        private bool conversationStartedAndSaved;
        private int conversationStartedButPlayerLeftCounter;


        // heck yeah babei lemme just hardcode a buncha values letsgoooooooo
        public override void Update(bool eu)
        {
            if (this.room == null) return;
            if (this.room.game == null) return;

            if (endingStarted)
            {
                endingStartCounter++;
                if (endingStartCounter > endingStartCounterMax)
                {
                    this.room.game.GoToRedsGameOver();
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

                if (this.currentConversation.slatedForDeletion)
                {
                    this.conversationActive = false;
                }
                if (this.conversationStartedButPlayerLeftCounter > 40)
                {
                    if (this.PlayerLeftConversation())
                    {
                        this.conversationActive = false;
                        return;
                    }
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
                        if (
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
                dialogBox = this.room.game.cameras[0].hud.InitDialogBox();
            }
            this.currentConversation = new PhantomConversation(ConversationID.Unidentified, this, dialogBox);
            this.conversationActive = true;

            room.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(conversationSaveID);
            this.conversationStartedAndSaved = true;

            this.id = this.room.roomSettings.name;
        }

        private bool PlayerLeftConversation()
        {
            if (this.id == "rws_lizai")
            {
                if (this.dialogBox != null) this.dialogBox.Interrupt("Okay, bye!", 0);
                return true;
            }
            else if (this.id == "rws_shuqend")
            {
                if (this.dialogBox != null) this.dialogBox.Interrupt("WHERE ARE YOU GOING!?", 0);

                for (int i = 0; i < this.players.Count; i++)
                {
                    if (this.players[i].realizedCreature != null)
                    {
                        if (i == 0)
                            this.players[0].realizedCreature.room.PlaySound(SoundID.Firecracker_Bang, this.room.game.Players[i].realizedCreature.mainBodyChunk, false, 1f, 0.87f);
                        this.players[i].realizedCreature.room.AddObject(new ShockWave((this.room.game.Players[i].realizedCreature.graphicsModule as PlayerGraphics).head.pos, 100f, 0.07f, 6, false));

                        this.players[i].realizedCreature.Stun(555);
                    }
                }


                this.room.game.GoToRedsGameOver();
                this.endingStarted = false;
                endingStartCounter = 0;

                return true;
            }

            return false;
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
        public int endingStartCounterMax = 40;

    }

}
