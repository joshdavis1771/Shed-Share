using System.Security.Cryptography;
namespace ShedShare.Core.Services;
public static class InviteCode
{
// No 0/O or 1/I/L, so a code is easy to read out over the fence
  private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
  public const int Length = 8;
  public static string Create() => RandomNumberGenerator.GetString(Alphabet, Length);
  public static string Normalise(string code) => code.Trim().ToUpperInvariant();
}