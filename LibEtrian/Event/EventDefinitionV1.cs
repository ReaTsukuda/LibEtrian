namespace LibEtrian.Event;

/// <summary>
/// An entry in an event table, which determines what events occur on a dungeon floor or quest. This version is used in
/// EO3 and EO4.
/// </summary>
[TableComponent(0x2C)]
public class EventDefinitionV1(U8[] data)
{
  /// <summary>
  /// The index of the FlowScript function that will be executed when this event activates.
  /// </summary>
  public U8 ScriptIndex => data[0x00];

  /// <summary>
  /// The state the player needs to be in for the event to activate.
  /// </summary>
  public U8 Condition => data[0x01];

  /// <summary>
  /// The earliest hour the event can be activated.
  /// </summary>
  public U8 MinHour => data[0x02];

  /// <summary>
  /// The latest hour the event can be activated.
  /// </summary>
  public U8 MaxHour => data[0x03];

  /// <summary>
  /// The X coordinate of the event, if it happens in the labyrinth. -1 if the event can happen anywhere.
  /// </summary>
  public S8 CoordX => (S8)data[0x04];

  /// <summary>
  /// The Y coordinate of the event, if it happens in the labyrinth. -1 if the event can happen anywhere.
  /// </summary>
  public S8 CoordY => (S8)data[0x05];

  /// <summary>
  /// Whether the event activates automatically, or if not, what prompt it shows the player.
  /// </summary>
  public S16 ActivationType => BitConverter.ToInt16(data, 0x06);

  /// <summary>
  /// Whether the event activates if the player is facing east.
  /// </summary>
  public bool ActivatesFacingEast => data[0x08] == 1;

  /// <summary>
  /// Whether the event activates if the player is facing west.
  /// </summary>
  public bool ActivatesFacingWest => data[0x09] == 1;

  /// <summary>
  /// Whether the event activates if the player is facing south.
  /// </summary>
  public bool ActivatesFacingNorth => data[0x0A] == 1;

  /// <summary>
  /// Whether the event activates if the player is facing south.
  /// </summary>
  public bool ActivatesFacingSouth => data[0x0B] == 1;

  /// <summary>
  /// The ID of the flag that must be set for this event to activate. -1 if the event does not need a flag to be set
  /// to activate.
  /// </summary>
  public S16 NeededSetFlag => BitConverter.ToInt16(data, 0x0C);

  /// <summary>
  /// The ID of the flag that must be unset for this event to activate. -1 if the event does not need a flag to be unset
  /// to activate.
  /// </summary>
  public S16 NeededUnsetFlag => BitConverter.ToInt16(data, 0x0E);
  
  public S32 Unk1 => BitConverter.ToInt32(data, 0x10);
  
  public S16 Unk2 => BitConverter.ToInt16(data, 0x14);
  
  public S16 Unk3 => BitConverter.ToInt16(data, 0x16);
  
  public S32 Unk4 => BitConverter.ToInt32(data, 0x18);

  public U8[] Unk5 => data.Skip(0x1C).Take(0x10).ToArray();
}