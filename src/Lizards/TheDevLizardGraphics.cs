using LizardCosmetics;
using RWCustom;
using ShuqingRemix.Lizards.Hooks;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ShuqingRemix.Lizards;

sealed class TheDevLizardGraphics : LizardGraphics
{
    public float gradientAmount = 0f;
    public float lastTimestacker;
    public readonly Color effectColorA;
    public readonly Color effectColorB;

    // this determines what your lizard's cosmetics will be. the last two are random (ShortBodyScales and TailGeckoScales), the first is guaranteed (TailTuft)
    // also if you need to know what cosmetics there are, open dnspy and go into the LizardCosmetics namespace in Assembly-CSharp
    public TheDevLizardGraphics(TheDevLizard ow) : base(ow)
    {
        var state = Random.state;
        Random.InitState(ow.abstractPhysicalObject.ID.RandomSeed);
        var spriteIndex = startOfExtraSprites + extraSprites;

        if (Random.value < 0.65f)
            spriteIndex = AddCosmetic(spriteIndex, new WingScales(this, spriteIndex));
        else
        {
            this.gradientAmount = Mathf.Pow(Random.value, 1.6f) + 0.1f;
        }

        float num1 = (Random.value-0.5f);
        this.effectColorA = Custom.HSL2RGB(0.704f, 1f, 0.55f + num1);
        float num2 = (Random.value - 0.5f);
        this.effectColorB = Custom.HSL2RGB(0.805f, 1f, 0.55f + num1);


        if (this.iVars.tailColor == 0f)
        {
            this.iVars.tailColor = 0.1f + 0.9f * Random.value;
        }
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

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        base.ApplyPalette(sLeaser, rCam, palette);

        if (!this.debugVisualization)
        {
            if (this.lizard.Template.type == CreatureTemplateType.TheDevLizard)
            {
            }
        }
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        base.InitiateSprites(sLeaser, rCam);
    }

    
    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        this.lastTimestacker = timeStacker;

        if (!this.debugVisualization && this.lizard.Template.type == CreatureTemplateType.TheDevLizard)
        {
            // Full-body gradient was a fuuun idea.
            this.ivarBodyColor = this.palette.blackColor;

            if (gradientAmount > 0f && this.effectColor != Color.white)
            {
                ivarBodyColor = Color.Lerp(ivarBodyColor, this.effectColor, 0.1f + gradientAmount * 0.15f);
            }
            this.ColorBody(sLeaser, this.ivarBodyColor);
            

            // Color limbs!
            int num7 = this.SpriteLimbsColorStart - this.SpriteLimbsStart;
            for (int l = this.SpriteLimbsStart; l < this.SpriteLimbsEnd; l++)
            {
                //sLeaser.sprites[l + num7].alpha = Mathf.Abs(Mathf.Sin(this.whiteCamoColorAmount * Mathf.PI)) * 0.3f;
                //sLeaser.sprites[l + num7].color = this.effectColor;
                sLeaser.sprites[l + num7].alpha = Mathf.Lerp(1f, 0.45f, Mathf.Abs(Mathf.Lerp(this.lastDepthRotation, this.depthRotation, timeStacker)));
            }

            float num = Mathf.Lerp(this.lastHeadDepthRotation, this.headDepthRotation, timeStacker);
            int num13 = 3 - (int)(Mathf.Abs(num) * 3.9f);
            sLeaser.sprites[this.SpriteHeadStart + 4].element = Futile.atlasManager.GetElementWithName("TheDevLizardEyes" + num13.ToString() + "." + this.lizard.lizardParams.headGraphics[4].ToString());
            // Keep the head black
            sLeaser.sprites[this.SpriteHeadStart].color = this.ivarBodyColor;
            sLeaser.sprites[this.SpriteHeadStart + 3].color = this.ivarBodyColor;

            // Color the eyes and maw
            sLeaser.sprites[this.SpriteHeadStart + 4].color = this.effectColor;
            sLeaser.sprites[this.SpriteHeadStart + 1].color = this.effectColor;
            sLeaser.sprites[this.SpriteHeadStart + 2].color = this.effectColor;

        }
    }

    public override void Update()
    {
        base.Update();
    }

}
