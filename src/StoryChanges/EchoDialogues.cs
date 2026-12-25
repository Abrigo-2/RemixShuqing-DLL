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
    // Overwrite existing echo dialogue.
    internal class EchoDialogues
    {
        private static void Text(GhostConversation conversation, string text)
        {
            conversation.events.Add(new Conversation.TextEvent(conversation, 0, text, 0));
        }

        // Override dialogue for Shuqing's farm arrays echo.
        public static void Ghost_AddEvents(On.GhostConversation.orig_AddEvents orig, GhostConversation self)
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
    }
}
