using Menu.Remix.MixedUI;
using MoreSlugcats;
using UnityEngine;

public class ShuqingRemixOptions : OptionInterface
{
    public readonly Configurable<int> BoostAngleHorizontal;
    public readonly Configurable<int> BoostAngleVertical;
    public readonly Configurable<bool> BlockDiagonalBoosts;
    public readonly Configurable<bool> HideTutorials;
    public readonly Configurable<bool> UntestedWallpounceLeniency;
    public readonly Configurable<bool> WallpounceAgainstWalls;

    public ShuqingRemixOptions()
    {
        BoostAngleHorizontal = config.Bind("Suqing_H_Boost_Angle", 22, new ConfigurableInfo("Angle between player and floor during horizontal boosts.", new ConfigAcceptableRange<int>(0, 90), "Settings", "Horizontal Boost Angle"));
        BoostAngleVertical = config.Bind("Suqing_V_Boost_Angle", 81, new ConfigurableInfo("Angle between player and floor during vertical boosts.", new ConfigAcceptableRange<int>(0, 90), "Settings", "Vertical Boost Angle"));
        BlockDiagonalBoosts = config.Bind("Suqing_Boost_BlockDiagonal", defaultValue: false);
        HideTutorials = config.Bind("Suqing_Hide_Tutorials", defaultValue:false);
        UntestedWallpounceLeniency = config.Bind("Suqing_Always_Wallpounce_On", defaultValue: false);
        WallpounceAgainstWalls = config.Bind("Suqing_Normal_Wallpounces", defaultValue: true);
    }

    public override void Initialize()
    {
        int num = 100;
        Color cheatColor = new Color(0.85f, 0.35f, 0.4f);

    OpTab mopTab = new OpTab(this, OptionInterface.Translate("Settings"));
        OpContainer opContainer = new OpContainer(new Vector2(0f, 0f));
        mopTab.AddItems(opContainer);

        UIelement[] array = new UIelement[14]
        {

            new OpUpdown(BoostAngleHorizontal, new Vector2(20f, 440f), 60f)
            {
                description = "Angle between player and floor during HORIZONTAL boosts. (Default: 22°)"
            },
            new OpLabel(new Vector2(90f, 405f), new Vector2(num, num), OptionInterface.Translate("Horizontal Boost Angle"), FLabelAlignment.Left),
            new OpUpdown(BoostAngleVertical, new Vector2(20f, 400f), 60f)
            {
                description = "Angle between player and floor during VERTICAL boosts. (Default: 81°)"
            },
            new OpLabel(new Vector2(90f, 365f), new Vector2(num, num), OptionInterface.Translate("Vertical Boost Angle"), FLabelAlignment.Left),
            new OpCheckBox(BlockDiagonalBoosts, new Vector2(50f, 360f))
            {
                description = "If diagonal boosts make traveling too easy, this will disable them."
            },
            new OpLabel(new Vector2(90f, 325f), new Vector2(num, num), OptionInterface.Translate("Block Diagonal Boost"), FLabelAlignment.Left),

            new OpCheckBox(HideTutorials, new Vector2(260f, 440f))
            {
                description = "Onscreen tutorials for Shuqing's mechanics will no longer show."
            },
            new OpLabel(new Vector2(290f, 405f), new Vector2(num, num), OptionInterface.Translate("Hide Tutorials"), FLabelAlignment.Left),
            new OpCheckBox(UntestedWallpounceLeniency, new Vector2(260f, 400f))
            {
                colorEdge = cheatColor,
                description = "! UNTESTED BEHAVIOR ! Enables Wallpouncing leniency even if already allowed by RWRemix."
            },
            new OpLabel(new Vector2(290f, 365f), new Vector2(num, num), OptionInterface.Translate("Force Easy Wallpounces"), FLabelAlignment.Left)
            {
                color = cheatColor
            },
            new OpCheckBox(WallpounceAgainstWalls, new Vector2(260f, 360f))
            {
                colorEdge = cheatColor,
                description = "Always boosts against walls. This prevents accidentally phasing inside walls."
            },
            new OpLabel(new Vector2(290f, 325f), new Vector2(num, num), OptionInterface.Translate("Boost Against Walls"), FLabelAlignment.Left)
            {
                color = cheatColor
            },

            new OpLabel(new Vector2(200f, 220f), new Vector2(200f, 200f), OptionInterface.Translate("The Boost Stamina option is at the original Shuqing mod."), FLabelAlignment.Center, bigText: false),
            new OpLabel(new Vector2(200f, 185f), new Vector2(200f, 200f), OptionInterface.Translate("The Legacy Walljumping option is at Rain World Remix."), FLabelAlignment.Center, bigText: false)
        };
        mopTab.AddItems(array);


        OpTab graffitiTab = new OpTab(this, OptionInterface.Translate("Graffiti Credits"));
        OpContainer graffitiContainer = new OpContainer(new Vector2(0f, 0f));
        mopTab.AddItems(graffitiContainer);
        current_Label_Line = 0;
        UIelement[] array2 = new UIelement[2]
        {
            new OpLabel(new Vector2(20f,525f), new Vector2(250f,0f),
            "Graffiti Credits", FLabelAlignment.Left, bigText: true),

            NewLabelLine("RWS_of5", "abrigo2"),
        };
        graffitiTab.AddItems(array2);

        OpTab creditTab = new OpTab(this, OptionInterface.Translate("Other Credits"));
        OpContainer creditContainer = new OpContainer(new Vector2(0f, 0f));
        mopTab.AddItems(creditContainer);
        current_Label_Line = 0;
        UIelement[] array3 = new UIelement[2]
        {
            NewLabelLine("yeremail for composing the threat variation \nfor Column of Spiritualism! (in under an hour!!).", "", 2),
            NewLabelLine("echo-ify (github) for the fisobs lizard template! it helped out a lot!", ""),
        };
        creditTab.AddItems(array3);


        Tabs = new OpTab[3] { mopTab, graffitiTab, creditTab };
    }

    int current_Label_Line;
    bool is_Big_Text = false;
    private OpLabel NewLabelLine(string room, string credits = "", int lines_Used = 1)
    {
        int current_line = current_Label_Line;
        current_Label_Line += lines_Used;

        string returnstring = room;
        if (credits.Length > 1)  { returnstring += ": " + credits;}

        return new OpLabel( 
            new Vector2( 20f, 500f - (float)current_line*20f ), new Vector2( 250f, (float)lines_Used * 20f ),
            returnstring,
            FLabelAlignment.Left, bigText: is_Big_Text);
    }
    
}