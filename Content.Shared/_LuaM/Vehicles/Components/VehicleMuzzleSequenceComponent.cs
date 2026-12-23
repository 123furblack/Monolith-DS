/*
 * This file is licensed under AGPLv3.
 * See AGPLv3.txt for details.
 */

using System.Numerics;
using Robust.Shared.GameStates;

namespace Content.Shared._LuaM.Vehicles.Components;

/// <summary>
/// Optional cycle of muzzle positions for one logical vehicle weapon.
/// Offsets are measured in pixels from the turret pivot, with zero rotation
/// facing south and the Y axis pointing up. Each successful shot uses the
/// next position, even after the trigger is released or weapons are switched.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class VehicleMuzzleSequenceComponent : Component
{
    [DataField(required: true)]
    public List<Vector2> Offsets = new();

    [DataField, AutoNetworkedField]
    public int NextIndex;
}
