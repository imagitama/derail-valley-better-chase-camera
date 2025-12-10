using UnityEngine;
using UnityModManagerNet;

namespace DerailValleyBetterChaseCamera;

public class Settings : UnityModManager.ModSettings, IDrawable
{
    [Draw(Label = "If to freeze the external camera until you move your mouse")]
    public bool FreezeCamera = true;
    public static Vector3? LastPosition;
    public static Quaternion? LastRotation;

    public override void Save(UnityModManager.ModEntry modEntry)
    {
        Save(this, modEntry);
    }

    public void OnChange()
    {
    }
}
