using nebulae.dotSipHash;

namespace dotSipHashTests
{
    public class SipHashTests
    {
        private static readonly byte[] TestKey =
        {
            0x00, 0x01, 0x02, 0x03,
            0x04, 0x05, 0x06, 0x07,
            0x08, 0x09, 0x0a, 0x0b,
            0x0c, 0x0d, 0x0e, 0x0f
        };

        // These are taken from the original SipHash test vectors
        // https://131002.net/siphash/siphash.pdf

        [Theory]
        [InlineData(0, 0x726fdb47dd0e0e31UL)]
        [InlineData(1, 0x74f839c593dc67fdUL)]
        [InlineData(2, 0x0d6c8009d9a94f5aUL)]
        [InlineData(3, 0x85676696d7fb7e2dUL)]
        [InlineData(4, 0xcf2794e0277187b7UL)]
        [InlineData(5, 0x18765564cd99a68dUL)]
        [InlineData(6, 0xcbc9466e58fee3ceUL)]
        [InlineData(7, 0xab0200f58b01d137UL)]
        [InlineData(8, 0x93f5f5799a932462UL)]
        [InlineData(9, 0x9e0082df0ba9e4b0UL)]
        [InlineData(10, 0x7a5dbbc594ddb9f3UL)]
        [InlineData(11, 0xf4b32f46226bada7UL)]
        [InlineData(12, 0x751e8fbc860ee5fbUL)]
        [InlineData(13, 0x14ea5627c0843d90UL)]
        [InlineData(14, 0xf723ca908e7af2eeUL)]
        [InlineData(15, 0xa129ca6149be45e5UL)]
        public void SipHash64_KnownVectors(int length, ulong expected)
        {
            Span<byte> msg = stackalloc byte[length];
            for (int i = 0; i < length; i++) msg[i] = (byte)i;

            ulong result = SipHash.Compute64(msg, TestKey);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void SipHash64_Empty()
        {
            ulong result = SipHash.Compute64(Array.Empty<byte>(), TestKey);
            Assert.Equal(0x726fdb47dd0e0e31UL, result); // same as vector[0]
        }

        [Fact]
        public void SipHash64_OneByte()
        {
            ulong result = SipHash.Compute64(new byte[] { 0x00 }, TestKey);
            Assert.Equal(0x74f839c593dc67fdUL, result); // same as vector[1]
        }

        [Fact]
        public void SipHash128_LengthAndFormat()
        {
            byte[] msg = new byte[32];
            byte[] hash = SipHash.Compute128(msg, TestKey);

            Assert.NotNull(hash);
            Assert.Equal(16, hash.Length);
        }

        [Fact]
        public void SipHash128_Stable()
        {
            // Just make sure it’s deterministic (no known vectors for 128-bit version)
            byte[] msg = new byte[64];
            for (int i = 0; i < msg.Length; i++) msg[i] = (byte)(i * 17);

            byte[] h1 = SipHash.Compute128(msg, TestKey);
            byte[] h2 = SipHash.Compute128(msg, TestKey);

            Assert.Equal(h1, h2);
        }

        [Fact]
        public void SipHash64_RepeatedPattern()
        {
            byte[] data = Enumerable.Repeat((byte)0xAB, 64).ToArray();
            ulong result = SipHash.Compute64(data, TestKey);
            Assert.NotEqual(0UL, result); // Not zero
        }

        [Fact]
        public void SipHash64_FullByteRange()
        {
            byte[] data = Enumerable.Range(0, 256).Select(i => (byte)i).ToArray();
            ulong result = SipHash.Compute64(data, TestKey);
            Assert.NotEqual(0UL, result);
        }

        [Fact]
        public void SipHash64_BitFlipSensitivity()
        {
            byte[] baseInput = new byte[8];
            byte[] flipped = new byte[8];
            baseInput[0] = 0b00000000;
            flipped[0] = 0b00000001;

            ulong h1 = SipHash.Compute64(baseInput, TestKey);
            ulong h2 = SipHash.Compute64(flipped, TestKey);

            Assert.NotEqual(h1, h2);
        }

        [Fact]
        public void SipHash64_LargeMessage()
        {
            byte[] data = new byte[131072]; // 128 KB
            new Random(42).NextBytes(data);

            ulong result = SipHash.Compute64(data, TestKey);
            Assert.NotEqual(0UL, result);
        }
    }
}