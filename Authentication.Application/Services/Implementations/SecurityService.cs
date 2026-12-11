using System.Buffers.Binary;
using System.Text;
using Authentication.Application.Services.Interfaces;
using Authentication.Common.Constants;
using Sqids;
using TM.Common.Utils;

namespace Authentication.Application.Services.Implementations
{
    public class SecurityService(
        SqidsEncoder<long> sqidLongEncoder,
        SqidsEncoder<ulong> sqidULongEncoder) : ISecurityService
    {
        // ==========================================
        // 1. Numeric IDs (long)
        // ==========================================
        public string Encode(long seqId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seqId);
            return sqidLongEncoder.Encode(seqId);
        }

        public long? Decode(string hashedString)
        {
            Guard.AgainstNullOrEmpty(hashedString, "String can't be null or empty");
            ArgumentOutOfRangeException.ThrowIfLessThan(hashedString.Length, RegEx.SeqId.MIN_LENGTH);

            var decoded = sqidLongEncoder.Decode(hashedString);
            long id = decoded.FirstOrDefault();
            if (id > 0 && id < long.MaxValue)
            {
                var actualId = Encode(id);
                return actualId.Equals(hashedString, StringComparison.Ordinal) ? id : null;
            }

            return null;
        }

        // ==========================================
        // 2. Universal String IDs (Any Prefix + Any Length)
        // ==========================================
        public string EncodeString(string actualString, string prefix)
        {
            Guard.AgainstNullOrEmpty(actualString, "String can't be null or empty");
            ArgumentNullException.ThrowIfNull(prefix);

            if (!actualString.StartsWith(prefix, StringComparison.Ordinal))
                throw new ArgumentException($"ID must start with prefix '{prefix}'.", nameof(actualString));

            // Strip the prefix so we don't waste slug length encoding static prefix characters
            string payload = actualString[prefix.Length..];
            byte[] utf8Bytes = Encoding.UTF8.GetBytes(payload);

            // Pack into ulong chunks:
            // chunks[0] = exact byte length of the payload (prevents padding loss)
            // chunks[1..N] = 8-byte blocks of the UTF-8 string
            int chunkCount = (utf8Bytes.Length + 7) / 8;
            ulong[] chunks = new ulong[chunkCount + 1];
            chunks[0] = (ulong)utf8Bytes.Length;

            Span<byte> buffer = stackalloc byte[8];
            for (int i = 0; i < chunkCount; i++)
            {
                buffer.Clear();
                int offset = i * 8;
                int length = Math.Min(8, utf8Bytes.Length - offset);
                utf8Bytes.AsSpan(offset, length).CopyTo(buffer);
                chunks[i + 1] = BinaryPrimitives.ReadUInt64LittleEndian(buffer);
            }

            return sqidULongEncoder.Encode(chunks);
        }

        public string? DecodeString(string hashedString, string prefix)
        {
            Guard.AgainstNullOrEmpty(hashedString, "String can't be null or empty");
            ArgumentNullException.ThrowIfNull(prefix);
            ArgumentOutOfRangeException.ThrowIfLessThan(hashedString.Length, RegEx.SeqId.MIN_LENGTH);

            var chunks = sqidULongEncoder.Decode(hashedString);
            if (chunks.Count < 1)
                return null;

            // Canonical check: re-encoding must match the incoming slug
            if (!sqidULongEncoder.Encode(chunks).Equals(hashedString, StringComparison.Ordinal))
                return null;

            // Validate expected byte length from chunks[0]
            ulong expectedByteLength = chunks[0];
            int expectedChunkCount = (int)((expectedByteLength + 7) / 8);

            if (expectedByteLength > 2040 || chunks.Count != expectedChunkCount + 1)
                return null;

            byte[] utf8Bytes = new byte[expectedByteLength];
            Span<byte> buffer = stackalloc byte[8];

            for (int i = 0; i < expectedChunkCount; i++)
            {
                BinaryPrimitives.WriteUInt64LittleEndian(buffer, chunks[i + 1]);
                int offset = i * 8;
                int length = Math.Min(8, (int)expectedByteLength - offset);
                buffer[..length].CopyTo(utf8Bytes.AsSpan(offset, length));
            }

            return prefix + Encoding.UTF8.GetString(utf8Bytes);
        }

        // ==========================================
        // 3. Encoder Configurations
        // ==========================================
        public static SqidsEncoder<ulong> GetSqidEncoderConfigULong()
        {
            return new SqidsEncoder<ulong>(new SqidsOptions
            {
                Alphabet = "mTHivO7hx3RAbr1f586SwjWka2dec049pLznqZByKguXoDNsVCtYlGJEQUFM",
                MinLength = RegEx.SeqId.MIN_LENGTH,
            });
        }

        public static SqidsEncoder<long> GetSqidEncoderConfigLong()
        {
            return new SqidsEncoder<long>(new SqidsOptions
            {
                Alphabet = "mTHivO7hx3RAbr1f586SwjWka2dec049pLznqZByKguXoDNsVCtYlGJEQUFM",
                MinLength = RegEx.SeqId.MIN_LENGTH,
            });
        }
    }
}
