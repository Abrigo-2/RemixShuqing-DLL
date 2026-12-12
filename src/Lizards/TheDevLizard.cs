using UnityEngine;
using RWCustom;

namespace ShuqingRemix.Lizards;

sealed class TheDevLizard : Lizard
{
    public TheDevLizard(AbstractCreature abstractCreature, World world) : base(abstractCreature, world)
    {
        var state = Random.state;
        // only one dev lizard exists so they should always look the same. but doing this doesn't rlly work so.
        //favorite lizard ids: //7750 // 2341 //6852 //8406
        Random.InitState(abstractCreature.ID.RandomSeed);

        //this.effectColor = Custom.HSL2RGB(Custom.WrappedRandomVariation(0.49f, 0.04f, 0.6f), 1f, Custom.ClampedRandomVariation(0.5f, 0.15f, 0.1f));
        if (this.lizardParams.tongue)
            this.tongue = new LizardTongue(this);
        this.jumpModule = new LizardJumpModule(this);

        Random.state = state;
    }



    public override void InitiateGraphicsModule() => graphicsModule ??= new TheDevLizardGraphics(this);
    public override void LoseAllGrasps() => ReleaseGrasp(0);
}
