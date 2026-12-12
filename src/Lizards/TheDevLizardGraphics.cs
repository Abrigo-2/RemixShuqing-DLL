using LizardCosmetics;
using ShuqingRemix.Lizards.Hooks;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ShuqingRemix.Lizards;

sealed class TheDevLizardGraphics : LizardGraphics
{
    // this determines what your lizard's cosmetics will be. the last two are random (ShortBodyScales and TailGeckoScales), the first is guaranteed (TailTuft)
    // also if you need to know what cosmetics there are, open dnspy and go into the LizardCosmetics namespace in Assembly-CSharp
    public TheDevLizardGraphics(TheDevLizard ow) : base(ow)
    {
        var state = Random.state;
        Random.InitState(ow.abstractPhysicalObject.ID.RandomSeed);

        // Lizard cosmetics!
        var spriteIndex = startOfExtraSprites + extraSprites;
        
        if (Random.value < 0.65f)
            spriteIndex = AddCosmetic(spriteIndex, new WingScales(this, spriteIndex));
        else
            this.gradientAmount = Mathf.Pow(Random.value, 1.6f) + 0.1f;

        if (this.iVars.tailColor < 0.2f)
            this.iVars.tailColor = 0.2f + 0.6f * Random.value;

        if (Random.value < 0.5f)
        {
            spriteIndex = AddCosmetic(spriteIndex, new TailGeckoScales(this, spriteIndex));
        }

        spriteIndex = AddCosmetic(spriteIndex, new JumpRings(this, spriteIndex));

        // Cyan lizard tail.
        for (int k = 0; k < this.lizard.lizardParams.tailSegments; k++)
        {
            float num4 = Mathf.InverseLerp(0f, (float)(this.lizard.lizardParams.tailSegments - 1), (float)k);
            this.tail[k].rad += Mathf.Sin(Mathf.Pow(num4, 0.7f) * Mathf.PI) * 2.5f;
            this.tail[k].rad *= 1f - Mathf.Sin(Mathf.InverseLerp(0f, 0.4f, num4) * Mathf.PI) * 0.5f;
        }


        Random.state = state;
    }

    public Color effectColorB = new Color(.85f, 0.1f, 1f);
    public float gradientAmount = 0f;

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        base.ApplyPalette(sLeaser, rCam, palette);

        if (!this.debugVisualization)
        {
            if (this.lizard.tongue != null)
            {
                sLeaser.sprites[this.SpriteTongueStart].color = palette.blackColor;
                sLeaser.sprites[this.SpriteTongueStart + 1].color = palette.blackColor;
            }

            if (!(this.gradientAmount > 0f))
            {
                this.ivarBodyColor = this.palette.blackColor;
            }

            // Color head again for some reason. Doesn't have the same effect as drawsprites.
            sLeaser.sprites[this.SpriteHeadStart].color = palette.blackColor;
            sLeaser.sprites[this.SpriteHeadStart + 3].color = palette.blackColor;
        }
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        base.InitiateSprites(sLeaser, rCam);
    }

    public float lastTimestacker;
    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        lastTimestacker = timeStacker;

        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        if (this.culled)
        {
            return;
        }
        if (this.freeze > 0)
        {
            timeStacker = 1f;
        }

        if (!this.debugVisualization && this.lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            Color effectColor = this.effectColor;

            // Full-body gradient was a fuuun idea.
            this.ivarBodyColor = this.palette.blackColor;
            if (this.gradientAmount > 0f && effectColor != Color.white)
            {
                this.ivarBodyColor = Color.Lerp(this.ivarBodyColor, effectColor, 0.1f + this.gradientAmount * 0.15f);
            }
            this.ColorBody(sLeaser, this.ivarBodyColor);
            

            // Color limbs!
            int num7 = this.SpriteLimbsColorStart - this.SpriteLimbsStart;
            for (int l = this.SpriteLimbsStart; l < this.SpriteLimbsEnd; l++)
            {
                //sLeaser.sprites[l + num7].alpha = Mathf.Abs(Mathf.Sin(this.whiteCamoColorAmount * Mathf.PI)) * 0.3f;
                //sLeaser.sprites[l + num7].color = effectColor;
                sLeaser.sprites[l + num7].alpha = Mathf.Lerp(1f, 0.45f, Mathf.Abs(Mathf.Lerp(this.lastDepthRotation, this.depthRotation, timeStacker)));
            }

            
            // Keep the head black
            sLeaser.sprites[this.SpriteHeadStart].color = this.ivarBodyColor;
            sLeaser.sprites[this.SpriteHeadStart + 3].color = this.ivarBodyColor;

            
            float num = Mathf.Lerp(this.lastHeadDepthRotation, this.headDepthRotation, timeStacker);
            int num13 = 3 - (int)(Mathf.Abs(num) * 3.9f);
            sLeaser.sprites[this.SpriteHeadStart + 4].element = Futile.atlasManager.GetElementWithName("TheDevLizardEyes" + num13.ToString() + "." + this.lizard.lizardParams.headGraphics[4].ToString());
            // Color the eyes and maw
            sLeaser.sprites[this.SpriteHeadStart + 4].color = effectColor;
            sLeaser.sprites[this.SpriteHeadStart + 1].color = effectColor;
            sLeaser.sprites[this.SpriteHeadStart + 2].color = effectColor;

            // Color the tongue (maybe)
            if (this.lizard.tongue != null)
            {
                sLeaser.sprites[this.SpriteTongueStart].color = palette.blackColor;
                sLeaser.sprites[this.SpriteTongueStart + 1].color = palette.blackColor;
            }

        }
    }

    public override void Update()
    {
        base.Update();
    }

}
