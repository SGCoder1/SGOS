namespace SGOS_G3
{
    internal static class Constants
    {
        internal const string DefaultRootPoint = "/0";
        internal const string DefaultFATDriver = "s_fat32";
        internal static readonly byte[] CompressedDataHeader = [0x0F, 0xEE, 0xB2, 0x64];
    }
}
