using DV.Interaction.Inputs;
using DV.Utils;
using UnityEngine;
using UnityModManagerNet;

namespace DerailValleyBetterChaseCamera;

public class ExternalCameraManager
{
    private static UnityModManager.ModEntry.ModLogger Logger => Main.ModEntry.Logger;
    public bool Frozen = false;

    public void ForceExternalCameraToTrain(ExternalCamera camera)
    {
        var car = PlayerManager.Car;

        if (car == null)
            return;

        if (Settings.LastPosition != null)
            camera.transform.position = car.transform.TransformPoint(Settings.LastPosition.Value);

        if (Settings.LastRotation != null)
        {
            camera.transform.rotation = car.transform.rotation * Settings.LastRotation.Value;
        }
    }

    public void Freeze()
    {
        Logger.Log("[Manager] Freeze");
        Frozen = true;
    }

    public void Unfreeze()
    {
        Logger.Log("[Manager] Unfreeze");
        Frozen = false;
    }
}