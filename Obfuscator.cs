using System.Security.Cryptography;

namespace ObfuscatorCLI;

internal class Obfuscator : ObfuscationBase
{
    private static readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();

    /// <summary>
    /// Obfuscate the specified text.
    /// </summary>
    /// <returns>The obfuscate.</returns>
    /// <param name="text">Text.</param>
    public string Obfuscate(string text)
    {
        byte[] ARC4Key = GetRandomBytes(KEYLENGTH);
        ModifiedArc4 modifiedARC = new ModifiedArc4(ARC4Key);
        byte[] ARC4Enc = modifiedARC.Encrypt(text);
        byte[] shuffle = Concat(ARC4Key, ARC4Enc);
        byte[] RSeed = GetRandomBytes(SEEDLENGTH);
        short[] swappers = GenerateSwappers(shuffle.Length, RSeed);
        byte[] swapped = Swap(shuffle, swappers, true);
        byte[] result = Concat(swapped, RSeed);
        return Convert.ToBase64String(result);
    }

    protected static byte[] Concat(byte[] a, byte[] b)
    {
        byte[] c = new byte[a.Length + b.Length];
        a.CopyTo(c, 0);
        b.CopyTo(c, a.Length);
        return c;
    }

    protected static byte[] GetRandomBytes(int length)
    {
        byte[] bytes = new byte[length];
        rng.GetNonZeroBytes(bytes);
        return bytes;
    }
}