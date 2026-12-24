using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using EFT.UI.Health;
using PlayerEncumbranceBar.Config;
using PlayerEncumbranceBar.Patches;

namespace PlayerEncumbranceBar;

// the version number here is generated on build and may have a warning if not yet built
[BepInPlugin("com.mpstark.PlayerEncumbranceBar", "PlayerEncumbranceBar", BuildInfo.Version)]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    public static Plugin Instance;
    public static string PluginFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

    public PlayerEncumbranceBarComponent PlayerEncumbranceBar;

    public override void Load()
    {
        Instance = this;

        Settings.Init(Config);
        Config.SettingChanged += (x, y) =>
        {
            // the bar only exists once the inventory has been opened
            if (PlayerEncumbranceBar)
            {
                PlayerEncumbranceBar.OnSettingChanged();
            }
        };

        // patches
        new HealthParametersShowPatch().Enable();
    }

    /// <summary>
    /// Try to attach to HealthParametersPanel if needed, and call our own show method
    /// </summary>
    public void OnHealthParametersPanelShow(HealthParametersPanel parametersPanel)
    {
        if (!PlayerEncumbranceBar)
        {
            PlayerEncumbranceBar = PlayerEncumbranceBarComponent.AttachToHealthParametersPanel(parametersPanel);
        }

        // check if bar actually exists after trying to attach it
        if (PlayerEncumbranceBar)
        {
            PlayerEncumbranceBar.Show(parametersPanel._health, parametersPanel._inventory, parametersPanel._skills);
        }
    }
}
