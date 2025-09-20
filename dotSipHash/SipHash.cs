using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace nebulae.dotSipHash
{
    public static class SipHash
    {
        // ------------------------
        // SipHash-2-4 (64-bit)
        // ------------------------

        public static ulong Compute64(ReadOnlySpan<byte> data, ReadOnlySpan<byte> key16)
        {
            if (key16.Length != 16) throw new ArgumentException("Key must be 16 bytes", nameof(key16));

            ulong k0 = BinaryPrimitives.ReadUInt64LittleEndian(key16.Slice(0, 8));
            ulong k1 = BinaryPrimitives.ReadUInt64LittleEndian(key16.Slice(8, 8));

            return SipHash_2_4(data, k0, k1);
        }

        public static ulong Compute64(byte[] data, byte[] key16) =>
            Compute64(data.AsSpan(), key16.AsSpan());

        // ------------------------
        // SipHash-2-4-128
        // ------------------------

        public static bool TryCompute128(ReadOnlySpan<byte> data, ReadOnlySpan<byte> key16, Span<byte> destination)
        {
            if (key16.Length != 16) throw new ArgumentException("Key must be 16 bytes", nameof(key16));
            if (destination.Length < 16) throw new ArgumentException("Destination must be at least 16 bytes", nameof(destination));

            ulong k0 = BinaryPrimitives.ReadUInt64LittleEndian(key16.Slice(0, 8));
            ulong k1 = BinaryPrimitives.ReadUInt64LittleEndian(key16.Slice(8, 8));

            (ulong lo, ulong hi) = SipHash_2_4_128(data, k0, k1);

            BinaryPrimitives.WriteUInt64LittleEndian(destination.Slice(0, 8), lo);
            BinaryPrimitives.WriteUInt64LittleEndian(destination.Slice(8, 8), hi);
            return true;
        }

        public static byte[] Compute128(ReadOnlySpan<byte> data, ReadOnlySpan<byte> key16)
        {
            Span<byte> out16 = stackalloc byte[16];
            TryCompute128(data, key16, out16);
            return out16.ToArray();
        }

        public static byte[] Compute128(byte[] data, byte[] key16) =>
            Compute128(data.AsSpan(), key16.AsSpan());

        // ------------------------
        // Core SipHash logic
        // ------------------------

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Round(ref ulong v0, ref ulong v1, ref ulong v2, ref ulong v3)
        {
            v0 += v1; v1 = Rotl(v1, 13); v1 ^= v0; v0 = Rotl(v0, 32);
            v2 += v3; v3 = Rotl(v3, 16); v3 ^= v2;
            v0 += v3; v3 = Rotl(v3, 21); v3 ^= v0;
            v2 += v1; v1 = Rotl(v1, 17); v1 ^= v2; v2 = Rotl(v2, 32);
        }

        private static ulong SipHash_2_4(ReadOnlySpan<byte> msg, ulong k0, ulong k1)
        {
            ulong v0 = 0x736f6d6570736575UL ^ k0;
            ulong v1 = 0x646f72616e646f6dUL ^ k1;
            ulong v2 = 0x6c7967656e657261UL ^ k0;
            ulong v3 = 0x7465646279746573UL ^ k1;

            int len = msg.Length;
            int fullBlocks = len & ~7;

            for (int i = 0; i < fullBlocks; i += 8)
            {
                ulong m = BinaryPrimitives.ReadUInt64LittleEndian(msg.Slice(i, 8));
                v3 ^= m;
                Round(ref v0, ref v1, ref v2, ref v3);
                Round(ref v0, ref v1, ref v2, ref v3);
                v0 ^= m;
            }

            ulong last = (ulong)len << 56;
            int rem = len & 7;
            for (int i = 0; i < rem; i++)
                last |= ((ulong)msg[fullBlocks + i]) << (8 * i);

            v3 ^= last;
            Round(ref v0, ref v1, ref v2, ref v3);
            Round(ref v0, ref v1, ref v2, ref v3);
            v0 ^= last;

            v2 ^= 0xff;
            for (int i = 0; i < 4; i++)
                Round(ref v0, ref v1, ref v2, ref v3);

            return v0 ^ v1 ^ v2 ^ v3;
        }

        private static (ulong lo, ulong hi) SipHash_2_4_128(ReadOnlySpan<byte> msg, ulong k0, ulong k1)
        {
            ulong v0 = 0x736f6d6570736575UL ^ k0;
            ulong v1 = 0x646f72616e646f6dUL ^ k1;
            ulong v2 = 0x6c7967656e657261UL ^ k0;
            ulong v3 = 0x7465646279746573UL ^ k1;

            int len = msg.Length;
            int fullBlocks = len & ~7;

            for (int i = 0; i < fullBlocks; i += 8)
            {
                ulong m = BinaryPrimitives.ReadUInt64LittleEndian(msg.Slice(i, 8));
                v3 ^= m;
                Round(ref v0, ref v1, ref v2, ref v3);
                Round(ref v0, ref v1, ref v2, ref v3);
                v0 ^= m;
            }

            ulong last = (ulong)len << 56;
            int rem = len & 7;
            for (int i = 0; i < rem; i++)
                last |= ((ulong)msg[fullBlocks + i]) << (8 * i);

            v3 ^= last;
            Round(ref v0, ref v1, ref v2, ref v3);
            Round(ref v0, ref v1, ref v2, ref v3);
            v0 ^= last;

            v1 ^= 0xee;
            for (int i = 0; i < 4; i++)
                Round(ref v0, ref v1, ref v2, ref v3);
            ulong lo = v0 ^ v1 ^ v2 ^ v3;

            v1 ^= 0xdd;
            for (int i = 0; i < 4; i++)
                Round(ref v0, ref v1, ref v2, ref v3);
            ulong hi = v0 ^ v1 ^ v2 ^ v3;

            return (lo, hi);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong Rotl(ulong x, int r) => (x << r) | (x >> (64 - r));
    }
}
