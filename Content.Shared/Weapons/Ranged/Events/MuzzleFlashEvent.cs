using Robust.Shared.Map;
using Robust.Shared.Serialization;

namespace Content.Shared.Weapons.Ranged.Events;

/// <summary>
/// Raised whenever a muzzle flash client-side entity needs to be spawned.
/// </summary>
[Serializable, NetSerializable]
public sealed class MuzzleFlashEvent : EntityEventArgs
{
    public NetEntity Uid;
    public string Prototype;

    public Angle Angle;

    // Optional authoritative origin for sequential vehicle muzzles.
    public NetCoordinates? Origin;

    public MuzzleFlashEvent(NetEntity uid, string prototype, Angle angle, NetCoordinates? origin = null)
    {
        Uid = uid;
        Prototype = prototype;
        Angle = angle;
        Origin = origin;
    }
}
