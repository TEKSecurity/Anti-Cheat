using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MFPSEditor;
using UnityEditor;

public class AntiCheatDocumentation : TutorialWizard
{
    //required//////////////////////////////////////////////////////
    public string FolderPath = "mfps2/editor/anticheat/";
    public NetworkImages[] m_ServerImages = new NetworkImages[]
    {
        new NetworkImages{Name = "img-0.png", Image = null},
        new NetworkImages{Name = "img-1.png", Image = null},
        new NetworkImages{Name = "img-2.png", Image = null},
        new NetworkImages{Name = "img-3.png", Image = null},
        new NetworkImages{Name = "img-4.png", Image = null},
    };
    public Steps[] AllSteps = new Steps[] {
    new Steps { Name = "Integration", StepsLenght = 0 , DrawFunctionName = nameof(GetStartedDoc)},
    new Steps { Name = "Anti Cheat", StepsLenght = 0, DrawFunctionName = nameof(SecondSection) },
    new Steps { Name = "User Report", StepsLenght = 0, DrawFunctionName = nameof(UserReportDoc) },
    new Steps { Name = "Auto Ban", StepsLenght = 0, DrawFunctionName = nameof(AutoBanDoc) },
    };
    private readonly GifData[] AnimatedImages = new GifData[]
   {
        new GifData{ Path = "name.gif" },
   };

    public override void OnEnable()
    {
        base.OnEnable();
        base.Initizalized(m_ServerImages, AllSteps, FolderPath, AnimatedImages);
        allowTextSuggestions = true;
    }

    public override void WindowArea(int window)
    {
        AutoDrawWindows();
    }
    //final required////////////////////////////////////////////////

    void GetStartedDoc()
    {
        DrawSuperText("Anti-Cheat and Report Addon require <b>ULogin Pro</b> Addon and the <?link=https://assetstore.unity.com/packages/tools/utilities/anti-cheat-toolkit-2021-202695?aid=1101lJFi>Anti-Cheat Toolkit</link> asset to work.\n\nBefore integrate this addon you have to make sure <b>ULogin Pro is present and enabled</b> in the project.\n\nIf both addons requirements are meet, then you can continue with the Integration, click in the button below to open <b>Integration</b> wizard and follow the indications there.");

        Space(20);
        using (new CenteredScope())
        {
            if (DrawButton("Open Integration Wizard"))
            {
                GetWindow<AntiCheatIntegration>();
            }
        }
    }

    void SecondSection()
    {
        DrawSuperText("Since version 1.9.2, MFPS includes the integration and basic support for the third-party Anti-Cheat tool which allows protecting the game against common cheat engines and injection hacks, the basic integration in the core package only prevents the players can modify the game values like bullets, coins, score, etc... but with this addon, the integration allows to detect and auto-ban players using speed hacks, code injection, memory injection, and wallhack.\n \n<b>In order to enable these features</b>, you first have to have imported the <?link=https://assetstore.unity.com/packages/tools/utilities/anti-cheat-toolkit-2021-202695?aid=1101lJFi>Anti Cheat Toolkit</link> asset from the Asset Store in your project, once you have it, you simply have to <b>activate the Anti Cheat by clicking on the button below</b>");
        Space(10);
        using (new CenteredScope())
        {
#if !ACTK_IS_HERE
        if(GUILayout.Button("Activate Anti Cheat Toolking", MFPSEditorStyles.EditorSkin.customStyles[11]))
            {
                EditorUtils.SetEnabled("ACTK_IS_HERE", true);
            }
#else
            DrawText("<color=#2BCC3AFF>Anti Cheat is already activated!</color>");
#endif
        }
        DrawHorizontalSeparator();
        DrawText("Some features like <b>Code Injection</b> and <b>WallHack detection</b> require to be enabled in the Anti Cheat Toolking Settings menu, for it, go to the editor top navigation menu > <i>Tools > Code Stage > Anti-Cheat Toolking > Settings... ></i> in the new window foldout the <b>Code Injection</b> Tab and enable the <i>Add mono injection support..</i>. toggle, then go to the <b>WallHack Detector</b> tab and include the shader mentioned there with the button in that menu.\n \nOnce you have that, you are all set, the anti-cheat system will be fully working in your game, it will automatically ban any player that is detected using one of these cheat methods.");
        DrawServerImage("img-0.png");
    }

    void UserReportDoc()
    {
        DrawText("The user report allows players to report other players suspected to be cheating/hacking/exploiting the game, this is an extra method of the ban these kinds of players since the Anti-Cheat system wouldn't always automatically detect certain hack/exploits methods so we can rely on the help of the community to report suspected behave of other players, of course, we can't trust just one or a few player reports, but when a player have been reported a considerable amount of times then you or your game moderators can check that player account stats and give a verdict about the player, <b>e.g</b> if have a lot of reports and an unusual KD ratio or score in a relatively new account that player most likely is cheating so you can take an action like ban him or reset his account stats.\n \nThe User Report system requires ULogin Pro, you have to have it imported and integrated before integrating the User Report system,\nif you already have ULogin Pro ready in your project then simply follow the integration wizard of this addon <i>(if you haven't already)</i>.");

        DrawHorizontalSeparator();

        DrawSuperText("<?background=#fff>How to use it?</background>\n\n<b><size=16>Report a player</size></b>\n \nIn order to report a player in-game, the player who we want to report has to be in the same room we are, so you or the players can <b>open the scoreboard menu</b> <i>(TAB by default)</i> > Left Mouse Click over the target player name in the scoreboard > in the popup menu select the <b>REPORT</b> option > in the prompt window select the reason of the report and that's all.");
        DrawServerImage("img-1.png");
        DrawText("<b><size=16>Manage reports</size></b>\n\nIn order to manage the reported players, you or your game moderators have to go to the <i>(ULogin Pro)</i> <b>AdminPanel</b> scene > open the <b>REPORTS</b> tab > the list of reported players will appear there, you can administer each player individually by clicking over the target player in the list and this will fetch all reports for that player along with some quick actions that you can take for the case.");
    }

    void AutoBanDoc()
    {
        DrawSuperText("The auto-ban feature is just like the name says, it automatically bans players that are detected by the Anti-Cheat system, you can modify a few properties in the <?link=asset:Assets/Addons/AntiCheat/Resources/AntiCheatSettings.asset>AntiCheatSettings</link> like the message that will appear to the banned players or the scene to load after the player is banned.");
    }

    [MenuItem("MFPS/Addons/AntiCheat/Documentation")]
    [MenuItem("MFPS/Tutorials/AntiCheat")]
    static void Open()
    {
        GetWindow<AntiCheatDocumentation>();
    }
}