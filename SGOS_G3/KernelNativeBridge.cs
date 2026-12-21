using Cosmos.Executable.ELF.StandardLibrary;

namespace SGOS_G3
{
    internal sealed class KernelNativeBridge : InteropBridge
    {
        protected override unsafe void CloseStream(FILE* stream)
        {
            throw new NotImplementedException();
        }

        protected override unsafe void FlushStream(FILE* stream)
        {
            throw new NotImplementedException();
        }

        protected override void OpenStream(string? path, string? mode)
        {
            throw new NotImplementedException();
        }

        protected override unsafe int ReadStream(FILE* stream, Span<byte> buffer)
        {
            throw new NotImplementedException();
        }
    }
}
