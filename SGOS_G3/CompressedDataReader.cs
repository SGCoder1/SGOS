using System.Runtime.InteropServices;

namespace SGOS_G3
{
    internal sealed class CompressedDataReader : IDisposable
    {
        private const int ChunkLoadSize = sizeof(ulong) * 64;
        private readonly BinaryReader m_reader;
        private ulong[] m_loadedChunk;
        private ulong[] m_prevLoadedChunk;
        private ulong[] m_nextLoadedChunk;

        internal CompressedDataReader(FileStream stream)
        {
            m_reader = new(stream);
            m_loadedChunk = new ulong[64];
            m_prevLoadedChunk = new ulong[64];
            m_nextLoadedChunk = new ulong[64];

            Span<byte> buffer = new byte[ChunkLoadSize];
            stream.Position = 16;

            int read = stream.Read(buffer);
            if ((read % 8) != 0)
            {
                throw new InvalidDataException("Invalid content was read. Data was misaligned.");
            }

            MemoryMarshal.Cast<byte, ulong>(buffer).CopyTo(m_loadedChunk);

            if (read != ChunkLoadSize)
            {
                return;
            }

            read = stream.Read(buffer);
            if ((read % 8) != 0)
            {
                throw new InvalidDataException("Invalid content was read. Data was misaligned.");
            }

            MemoryMarshal.Cast<byte, ulong>(buffer).CopyTo(m_nextLoadedChunk);
        }

        internal ushort ReadValue(int resourceAddress)
        {
            return 0;
        }

        void IDisposable.Dispose()
        {
            m_reader.Dispose();
        }
    }
}
