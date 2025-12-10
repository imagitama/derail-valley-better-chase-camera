using System;
using System.Reflection;
using HarmonyLib;
using UnityModManagerNet;

namespace DerailValleyBetterChaseCamera;

#if DEBUG
[EnableReloading]
#endif
public static class Main
{
    public static UnityModManager.ModEntry ModEntry;
    public static Settings settings;
    public static ExternalCameraManager externalCameraManager;

    private static bool Load(UnityModManager.ModEntry modEntry)
    {
        ModEntry = modEntry;

        Harmony? harmony = null;
        try
        {
            settings = Settings.Load<Settings>(modEntry);
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            externalCameraManager = new ExternalCameraManager();

            harmony = new Harmony(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            ModEntry.Logger.Log("DerailValleyBetterChaseCamera started");
        }
        catch (Exception ex)
        {
            ModEntry.Logger.LogException($"Failed to load {modEntry.Info.DisplayName}:", ex);
            harmony?.UnpatchAll(modEntry.Info.Id);
            return false;
        }

        modEntry.OnUnload = Unload;
        return true;
    }

    public static void OnExternalCameraOn()
    {
        if (externalCameraManager != null)
            externalCameraManager.Freeze();
    }

    public static void OnExternalCameraOff()
    {
        if (externalCameraManager != null)
            externalCameraManager.Unfreeze();
    }

    static void OnGUI(UnityModManager.ModEntry modEntry)
    {
        settings.Draw(modEntry);
    }

    static void OnSaveGUI(UnityModManager.ModEntry modEntry)
    {
        settings.Save(modEntry);
    }

    private static bool Unload(UnityModManager.ModEntry entry)
    {
        ModEntry.Logger.Log("DerailValleyBetterChaseCamera stopped");
        return true;
    }
}
