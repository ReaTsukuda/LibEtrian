namespace LibEtrian.Dungeon.YggMap.V3;

/// <summary>
/// A V3 YMD file, used by EO3.
/// </summary>
public class Ymd
{
  /// <summary>
  /// The version string that EO3 YMDs should start with.
  /// </summary>
  private const string VersionString = "YGMD3003";
  
  /// <summary>
  /// How many tiles comprise a row.
  /// </summary>
  private const S32 TilesPerRow = 35;

  /// <summary>
  /// How many rows comprise a floor.
  /// </summary>
  private const S32 RowsPerFloor = 30;

  /// <summary>
  /// The raw linear list of tiles on this floor.
  /// </summary>
  public List<Tile> Tiles;

  /// <summary>
  /// The stairs on this floor.
  /// </summary>
  public List<StairsStruct> Stairs;

  /// <summary>
  /// The chests on this floor.
  /// </summary>
  public List<Chest> Chests;

  /// <summary>
  /// The one-way passages on this floor.
  /// </summary>
  public List<Passage> OneWays;

  /// <summary>
  /// The two-way passages on this floor.
  /// </summary>
  public List<Passage> TwoWays;

  public Ymd(string path)
  {
    var data = File.ReadAllBytes(path);
    // TODO: version string check
    var header = new Header(data);
    // Normal dungeon floors, as best as I can tell, set a tile data end offset of 0 and just let the length be inferred
    // from the objects section. 
    if (header.TileDataEnd == 0)
    {
      Tiles = TableBuilder.BuildTable<Tile>(data, TilesPerRow * RowsPerFloor, header.TileDataOffset);
    }
    // However, MapB26 (the sea) is unique and actually uses this value, and is the only map in the game that's larger
    // than 35x30, so it has to be handled specially.
    else
    {
      var tileLength =
        (Attribute.GetCustomAttribute(typeof(Tile), typeof(TableComponentAttribute)) as TableComponentAttribute)!
        .Length;
      var tileCount = (header.TileDataEnd - header.TileDataOffset) / tileLength;
      Tiles = TableBuilder.BuildTable<Tile>(data, tileCount, header.TileDataOffset);
    }
    Stairs = TableBuilder.BuildTable<StairsStruct>(data, header.StairsCount, header.StairsOffset);
    Chests = TableBuilder.BuildTable<Chest>(data, header.ChestsCount, header.ChestsOffset);
    OneWays = TableBuilder.BuildTable<Passage>(data, header.OneWayCount, header.OneWayOffset);
    TwoWays = TableBuilder.BuildTable<Passage>(data, header.TwoWayCount, header.TwoWayOffset);
  }

  /// <summary>
  /// Retrieves the tile for this floor at the given coordinates. This is 0-indexed.
  /// </summary>
  /// <param name="x">The X coordinate of the tile.</param>
  /// <param name="y">The Y coordinate of the tile.</param>
  /// <returns>The tile at the provided coordinates.</returns>
  public Tile GetTile(S32 x, S32 y)
  {
    return Tiles[(y * TilesPerRow) + x];
  }

  /// <summary>
  /// The YMD data for each tile in the physical layout of a floor.
  /// </summary>
  [TableComponent(0x8)]
  public class Tile(U8[] data)
  {
    /// <summary>
    /// The tile's type, which determines how the player interacts with it.
    /// </summary>
    public Types Type => (Types)data[0];

    /// <summary>
    /// The tile's ID, which is how other tiles on the floor interact with it.
    /// </summary>
    public S8 Id => (S8)data[1];

    /// <summary>
    /// The set of encounters the player can encounter if they start a battle on this tile.
    /// </summary>
    public U8 EncounterGroup => data[2];
    
    /// <summary>
    /// How much danger this tile adds.
    /// </summary>
    public S16 Danger => BitConverter.ToInt16(data, 4);
    
    public S16 Unk1 => BitConverter.ToInt16(data, 6);

    /// <summary>
    /// The different types of tiles.
    /// </summary>
    public enum Types
    {  
      /// <summary>
      /// Space that very literally does not exist.
      /// </summary>
      InvisibleOob = 0x00,
      /// <summary>
      /// A tile that the player can walk on. Can be occupied by an object that makes it unwalkable.
      /// </summary>
      Walkable = 0x01,
      /// <summary>
      /// A walkable tile that damages the player when they step on it.
      /// </summary>
      Damage = 0x02,
      /// <summary>
      /// A walkable tile that will send the player in the direction they approach it from.
      /// </summary>
      Ice = 0x03,
      /// <summary>
      /// A walkable tile that will send the player to the same coordinate on the floor below them. A hole on B25F will
      /// crash the game.
      /// </summary>
      Hole = 0x04,
      /// <summary>
      /// Pushes the player in a direction. I need to figure out which one.
      /// </summary>
      Push1 = 0x05,
      /// <summary>
      /// Pushes the player in a direction. I need to figure out which one.
      /// </summary>
      Push2 = 0x06,
      /// <summary>
      /// Pushes the player in a direction. I need to figure out which one.
      /// </summary>
      Push3 = 0x07,
      /// <summary>
      /// Pushes the player in a direction. I need to figure out which one.
      /// </summary>
      Push4 = 0x08,
      /// <summary>
      /// A tile that will take the player two turns to walk into.
      /// </summary>
      Mud = 0x0A,
      /// <summary>
      /// A tile that obscures the player and all FOEs' locations on the map.
      /// </summary>
      NoMap = 0x0B,
      /// <summary>
      /// A tile that spins the player.
      /// </summary>
      Spinner = 0x0C,
      /// <summary>
      /// A tile that the player can use a tent on.
      /// </summary>
      Campsite = 0x0D,
      /// <summary>
      /// A wall.
      /// </summary>
      Wall = 0x0E,
      /// <summary>
      /// A tile that the player cannot walk onto in most circumstances, but which is visible, unlike normal
      /// out-of-bounds spaces. The waterfall area on B1F and the raft paths in S3 are good examples of this.
      /// </summary>
      VisibleOob = 0x0F,
      /// <summary>
      /// A door.
      /// </summary>
      Door = 0x10,
      /// <summary>
      /// A geomagnetic pole.
      /// </summary>
      GeomagneticPole = 0x11,
      /// <summary>
      /// Stairs. Needs a corresponding stairs object to work correctly.
      /// </summary>
      Stairs = 0x12,
      /// <summary>
      /// A chest. Needs a corresponding chest object to work correctly.
      /// </summary>
      Chest = 0x13,
      /// <summary>
      /// A one-way passage. Needs a corresponding one-way passage object to work correctly.
      /// </summary>
      OneWay = 0x14,
      /// <summary>
      /// A two-way passage (shortcuts). Needs a corresponding two-way passage object to work correctly.
      /// </summary>
      TwoWay = 0x15,
      /// <summary>
      /// A shutter. Needs a corresponding shutter object to work correctly.
      /// </summary>
      Shutter = 0x16,
      /// <summary>
      /// A locked door. Needs a corresponding locked door object to work correctly.
      /// </summary>
      LockedDoor = 0x17,
      /// <summary>
      /// A teleporter. Needs a corresponding teleporter object to work correctly.
      /// </summary>
      Teleporter = 0x18,
      /// <summary>
      /// A shutter-opening button. Needs a corresponding button object to work correctly.
      /// </summary>
      Button = 0x19,
      /// <summary>
      /// A sea tile that will wreck the player's ship and immediately send them back to town, incurring a monetary cost
      /// and severe damage to the active party members.
      /// </summary>
      SeaWhirlpool = 0x1A,
      /// <summary>
      /// A sea tile that requires specific equipment to cross.
      /// </summary>
      SeaShallows = 0x1B,
      /// <summary>
      /// A sea tile that requires specific equipment to cross.
      /// </summary>
      SeaReef = 0x1C,
      /// <summary>
      /// A tile that combines the effects of mud and no-map.
      /// </summary>
      MudNoMap = 0x1D,
      /// <summary>
      /// An eye that causes all FOEs in the room to aggro on the player if they get too close. This probably only
      /// works in the 6th Stratum.
      /// </summary>
      Eye = 0x1E,
    }
  }

  /// <summary>
  /// The YMD data for stairs. It's called this because I can't just call it Stairs or Stair.
  /// </summary>
  /// <param name="data">The byte data for these stairs.</param>
  [TableComponent(0x8)]
  public class StairsStruct(U8[] data)
  {
    /// <summary>
    /// The floor this set of stairs leads to. A value of 30 will send the player back to town.
    /// </summary>
    public U8 DestinationFloor => data[0];

    /// <summary>
    /// The X coordinate the player will be sent to on the destination floor.
    /// </summary>
    public U8 DestinationX => data[1];

    /// <summary>
    /// The Y coordinate the player will be sent to on the destination floor.
    /// </summary>
    public U8 DestinationY => data[2];

    /// <summary>
    /// Bitfield; angle the player will be facing on the destination floor, as well as what angle the player needs to be
    /// facing in order for the stairs to be interactable. Be careful with this, improper values  can result in the 3D
    /// viewport and the map disagreeing about what angle the player is facing, resulting in very strange behavior.
    /// </summary>
    public U8 AngleInfo => data[3];

    /// <summary>
    /// What sound will be played upon using the stairs.
    /// 1: Standard
    /// 2: Falling down a hole
    /// 3: Teleporter
    /// 4: Unknown, some kind of click
    /// 5: Entering a shortcut
    /// </summary>
    public U8 Sfx => data[4];

    /// <summary>
    /// The prompt to show in the top-right corner of the screen when facing the stairs. The following values reference
    /// uses the English text.
    /// 1: Up
    /// 2: Talk
    /// 3: Open
    /// 4: Down
    /// 5: Check
    /// 6: Camp
    /// </summary>
    public U8 Prompt => data[5];

    public U8 Unk1 => data[6];

    public U8 Unk2 => data[7];

    public override string ToString() => DestinationFloor == 30 
        ? "Town" 
        : $"{DestinationFloor}F @ ({DestinationX + 1}, {DestinationY + 1})";
  }

  /// <summary>
  /// A chest.
  /// </summary>
  [TableComponent(0x4)]
  public class Chest(U8[] data)
  {
    /// <summary>
    /// Can be either the item ID or amount of money given, depending on the chest's flags.
    /// </summary>
    public S16 Arg => BitConverter.ToInt16(data, 0x0);

    public U8 Unk1 => data[2];

    public U8 Unk2 => data[3];

    public bool IsItem => Unk2.IsBitSet(6);
  }

  /// <summary>
  /// A passage, either one-way or two-way.
  /// </summary>
  [TableComponent(0x4)]
  public class Passage(U8[] data)
  {
    /// <summary>
    /// The direction the passage must be approached from.
    /// </summary>
    public U8 Direction => data[0];

    /// <summary>
    /// The MBM message to show upon interacting with the passage.
    /// </summary>
    public U8 InteractionMessageId => data[1];

    /// <summary>
    /// The MBM message to show when prompting the player on whether to use it.
    /// </summary>
    public U8 ConfirmationMessageId => data[2];

    /// <summary>
    /// The MBM message to show when the player can't use this passage.
    /// </summary>
    public U8 CannotUseMessageId => data[3];
  }

  /// <summary>
  /// A shutter that blocks movement after the player steps into its tile from a specific direction.
  /// </summary>
  [TableComponent(0x4)]
  public class Shutter(U8[] data)
  {
    /// <summary>
    /// The direction the player must walk for the shutter to activate.
    /// </summary>
    public U8 Direction => data[0];
  }

  /// <summary>
  /// A door that requires a specific global flag be set in order to be opened.
  /// </summary>
  [TableComponent(0x4)]
  public class LockedDoor(U8[] data)
  {
    /// <summary>
    /// The global flag that must be set to open the door.
    /// </summary>
    public S16 Flag => BitConverter.ToInt16(data, 0x0);

    /// <summary>
    /// The ID of the message that is shown if the flag isn't set.
    /// </summary>
    public U8 MessageId => data[2];
  }

  /// <summary>
  /// The header of a YMD file, which defines tile data offsets and metadata regarding objects.
  /// </summary>
  /// <param name="data"></param>
  private class Header(U8[] data)
  {    
    public S32 TileDataOffset => BitConverter.ToInt32(data, 0x08);
    /// <summary>
    /// In EO3, this is only used for MapB26, the sea, presumably due to a lack of any objects from which the end of
    /// the tile data can be inferred.
    /// </summary>
    public S32 TileDataEnd => BitConverter.ToInt32(data, 0x0C);
    public S32 StairsCount => BitConverter.ToInt32(data, 0x10);
    public S32 StairsOffset => BitConverter.ToInt32(data, 0x14);
    public S32 ChestsCount => BitConverter.ToInt32(data, 0x18);
    public S32 ChestsOffset => BitConverter.ToInt32(data, 0x1C);
    public S32 OneWayCount => BitConverter.ToInt32(data, 0x20);
    public S32 OneWayOffset => BitConverter.ToInt32(data, 0x24);
    public S32 TwoWayCount => BitConverter.ToInt32(data, 0x28);
    public S32 TwoWayOffset => BitConverter.ToInt32(data, 0x2C);
    public S32 ShutterCount => BitConverter.ToInt32(data, 0x30);
    public S32 ShutterOffset => BitConverter.ToInt32(data, 0x34);
    public S32 LockedDoorCount => BitConverter.ToInt32(data, 0x38);
    public S32 LockedDoorOffset => BitConverter.ToInt32(data, 0x3C);
    public S32 TeleporterCount => BitConverter.ToInt32(data, 0x40);
    public S32 TeleporterOffset => BitConverter.ToInt32(data, 0x44);
    public S32 RaftCount => BitConverter.ToInt32(data, 0x48);
    public S32 RaftOffset => BitConverter.ToInt32(data, 0x4C);
    public S32 CampCount => BitConverter.ToInt32(data, 0x50);
    public S32 CampOffset => BitConverter.ToInt32(data, 0x54);
    public S32 ButtonCount => BitConverter.ToInt32(data, 0x58);
    public S32 ButtonOffset => BitConverter.ToInt32(data, 0x5C);
    public S32 SpinnerCount => BitConverter.ToInt32(data, 0x60);
    public S32 SpinnerOffset => BitConverter.ToInt32(data, 0x64);
  }
}