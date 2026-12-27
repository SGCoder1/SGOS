using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;

namespace SGOS_G3
{
    internal static class Constants
    {
        internal const string DefaultRootPoint = "/0";
        internal const string DefaultFATDriver = "s_fat32";
        internal static readonly byte[] CompressedDataHeader = [0x0F, 0xEE, 0xB2, 0x64];

        internal static readonly string CosmosLogoAssetPath = "/cdrm/assets/img/cosmos-full-logo.png";
        internal static readonly string StartLogoAssetPath = "/cdrm/assets/img/start.png";

        internal static readonly Png CosmosLogoAsset = new(File.OpenRead("/cdrm/assets/img/cosmos-full-logo.png"));
        internal static readonly Png StartLogoAsset = new(File.OpenRead("/cdrm/assets/img/start.png"));
        internal static readonly Png PixelMouseAsset = new(File.OpenRead("/cdrm/assets/img/mouse.png"));
        internal static readonly TrueTypeFont RadlushReg = new(File.OpenRead("/cdrm/assets/fnt/radlush.ttf"));


        internal static readonly PCScreenFont ConsoleFont = PCScreenFont.DefaultFont;

        internal static int ConvertToPPU(int scrollUnits, out bool downScroll)
        {
            int scrollUnitsToCalculate = int.Abs(scrollUnits);
            downScroll = scrollUnits > 0;
            return scrollUnitsToCalculate * 10;
        }
    }
}
