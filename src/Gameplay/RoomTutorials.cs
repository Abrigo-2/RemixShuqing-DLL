using BepInEx.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShuqingRemix.Gameplay
{

    // Class for generating in-game tutorials...~!
    public abstract class RoomTutorial : UpdatableAndDeletable
    {
        public string SaveDataID { get; set; }

        public int MinCycle { get; set; }
        private int _message = 0;

        public RoomTutorial(Room room) : base()
        {
            this.room = room;
        }

        public virtual bool EmittingMessageEnded(int message, Room room)
        {
            return true;
        }

        public override void Update(bool eu)
        {
            if (this.room == null) return;
            base.Update(eu);

            bool Tutorial_Started = this.room.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(this.SaveDataID + "-Begin");
            bool Tutorial_Ended = this.room.game.GetStorySession.saveState.unrecognizedSaveStrings.Contains(this.SaveDataID + "-End");


            // Quit after Cycle 1. This is so stupid- whose's idea was it!? ... Oh.
            /*else if (minCycle > 0 && this.room.game.GetStorySession.saveState.cycleNumber > minCycle)
            {
                this.Destroy();
                return;
            }*/
            // Quit if tutorials were disabled by Remix.
            if (ShuqingRemixFeatures.options.HideTutorials.Value == true)
            {
                ShuqingRemixFeatures.Logger.LogMessage("Quitting room tutorial: Player disabled tutorials.");
                this.Destroy();
                return;
            }
            // Quit if message has been shown.
            else if (Tutorial_Ended)
            {
                ShuqingRemixFeatures.Logger.LogMessage("Quitting room tutorial: tutorial ended!");
                this.Destroy();
                return;
            }
            else if (this.room.game.cameras[0].hud != null && this.room.game.cameras[0].hud.textPrompt.messages.Count < 1)
            {
                if (!Tutorial_Started)
                {
                    this.room.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(this.SaveDataID + "-Begin");
                }

                if (EmittingMessageEnded(this._message, this.room))
                {
                    this.room.game.GetStorySession.saveState.unrecognizedSaveStrings.Add(this.SaveDataID + "-End");
                }
                this._message++;
            }
        }
    }

    public class RoomTutorial_Boosting : RoomTutorial
    {
        public RoomTutorial_Boosting(Room room) : base(room)
        {
            this.SaveDataID = "BoostTutorial";
        }
        public override bool EmittingMessageEnded(int message, Room room)
        {
            switch (message)
            {
                case 0:
                    room.game.cameras[0].hud.textPrompt.AddMessage("Hold JUMP while moving to boost in that direction.", 40, 160, true, false);
                    return false;
                case 1:
                    room.game.cameras[0].hud.textPrompt.AddMessage("Before landing, tap JUMP to boost again! You can chain up to 3.", 60, 200, true, false);
                    return false;
                case 2:
                    room.game.cameras[0].hud.textPrompt.AddMessage("Be careful not to exhaust yourself.", 40, 90, true, false);
                    return false;
                case 3:
                    return true;
                default:
                    return true;
            }
        }
    }
    public class RoomTutorial_PoleBoosting : RoomTutorial
    {
        public RoomTutorial_PoleBoosting(Room room) : base(room)
        {
            this.SaveDataID = "PoleBoostTutorial";
        }
        public override bool EmittingMessageEnded(int message, Room room)
        {
            switch (message)
            {
                case 0:
                    room.game.cameras[0].hud.textPrompt.AddMessage("You can start and chain boosts while grabbing onto poles.", 120, 220, true, false);
                    return false;
                case 1:
                    room.game.cameras[0].hud.textPrompt.AddMessage("Holding JUMP while standing on poles will yield the same effect.", 80, 220, true, false);
                    return false;
                case 2:
                    return true;
                default:
                    return true;
            }
        }
    }
    public class RoomTutorial_ExhaustionCheat : RoomTutorial
    {
        public RoomTutorial_ExhaustionCheat(Room room) : base(room)
        {
            this.SaveDataID = "ExhaustionCheatTutorial";
        }
        public override bool EmittingMessageEnded(int message, Room room)
        {
            switch (message)
            {
                case 0:
                    room.game.cameras[0].hud.textPrompt.AddMessage("If struggling, you may disable boost exhuastion in REMIX.", 40, 160, true, false);
                    return false;
                case 1:
                    room.game.cameras[0].hud.textPrompt.AddMessage("For easier boost chains, disable Legacy Wallpouncing in REMIX.", 40, 160, true, false);
                    return false;
                case 2:
                    return true;
                default:
                    return true;
            }
        }
    }

}
