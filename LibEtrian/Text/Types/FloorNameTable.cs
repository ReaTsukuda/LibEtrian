using System.Text;

namespace LibEtrian.Text.Types;

/// <summary>
/// So-named not because it's exclusively used for floor_name.tbl, but because that's the most obvious example
/// of this format I can think of.
/// </summary>
public class FloorNameTable : List<string>
{
  /// <summary>
  /// How long each entry is in Japanese, including potential null bytes. Does not count the S32 length that
  /// follows each entry.
  /// </summary>
  public const S32 JPLength = 0x28;
  
  /// <summary>
  /// Constructor for loading FloorNameTable objects from tbl files.
  /// </summary>
  /// <param name="location">The path to the requested tbl file.</param>
  /// <param name="isEnglish">True if this is from an EO game, false if this is from an SQ game.</param>
  public FloorNameTable(string location, S32 length)
  {
    var encodingProviderInstance = CodePagesEncodingProvider.Instance;
    Encoding.RegisterProvider(encodingProviderInstance);
    using var reader = new BinaryReader(new FileStream(location, FileMode.Open));
    while (reader.BaseStream.Position < reader.BaseStream.Length)
    {
      var buffer = reader.ReadBytes(length);
      Add(Encoding.GetEncoding("shift_jis").GetString(buffer)
        .Normalize(NormalizationForm.FormKC)
        .Replace("\0", string.Empty));
      reader.ReadInt32(); // Length, which is useless for us.
    }
  }
}