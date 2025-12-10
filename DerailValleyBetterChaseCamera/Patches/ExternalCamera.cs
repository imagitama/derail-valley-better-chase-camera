using DerailValleyBetterChaseCamera;
using DV.Interaction.Inputs;
using HarmonyLib;
using UnityEngine;
using UnityModManagerNet;
using Rewired;

[HarmonyPatch(typeof(ExternalCamera), "TurnOn")]
public static class Patch_ExternalCamera_TurnOn
{
    private static UnityModManager.ModEntry.ModLogger Logger => Main.ModEntry.Logger;
    static void Prefix(ExternalCamera __instance, ref Vector3 _pos, ref Quaternion _rot, ref bool followCar)
    {
        // var oldPos = _pos;
        // var oldRot = _rot;

        var car = PlayerManager.Car?.transform;
        if (car != null)
        {
            if (Settings.LastPosition != null)
                _pos = car.TransformPoint(Settings.LastPosition.Value);

            if (Settings.LastRotation != null)
                _rot = car.rotation * Settings.LastRotation.Value;
        }

        Main.OnExternalCameraOn();

        // Logger.Log($"ExternalCamera.TurnOn.Prefix APPLY RELATIVE oldPos={oldPos} oldRot={oldRot}  ==> newPos={_pos} newRot={_rot}");
    }
}

[HarmonyPatch(typeof(ExternalCamera), "TurnOff")]
public static class Patch_ExternalCamera_TurnOff
{
    private static UnityModManager.ModEntry.ModLogger Logger => Main.ModEntry.Logger;
    static void Prefix(ExternalCamera __instance, float transitionTime)
    {
        var car = PlayerManager.Car?.transform;
        if (car != null)
        {
            Settings.LastPosition = car.InverseTransformPoint(__instance.transform.position);
            Settings.LastRotation = Quaternion.Inverse(car.rotation) * __instance.transform.rotation;

            // TODO: do this every time? it does write to file which is a bit wasteful
            Main.settings.Save(Main.ModEntry);

            Main.OnExternalCameraOff();

            // Logger.Log($"ExternalCamera.TurnOff SAVE RELATIVE ===> pos={Settings.LastPosition} rot={Settings.LastRotation}");
        }
    }
}

[HarmonyPatch(typeof(ExternalCamera), "LateUpdate")]
public static class Patch_ExternalCamera_LateUpdate
{
    private static void Postfix(ExternalCamera __instance)
    {
        if (Main.externalCameraManager == null || !ReInput.isReady)
            return;

        Vector2 mouseAxisInput = InputManager.GetMouseAxisInput();

        if (Main.externalCameraManager.Frozen)
        {
            if (mouseAxisInput.magnitude > 0.01f)
                Main.externalCameraManager.Unfreeze();

            Main.externalCameraManager.ForceExternalCameraToTrain(__instance);
        }
    }
}
