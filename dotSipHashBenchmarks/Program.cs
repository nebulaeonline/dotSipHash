using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using nebulae.dotSipHash;

namespace dotSipHashBenchmarks;

[MemoryDiagnoser]
public class SipHashBenchmark
{
    private byte[] _key;
    private byte[] _data32;
    private byte[] _data128;
    private byte[] _data1024;

    [GlobalSetup]
    public void Setup()
    {
        _key = Enumerable.Range(0, 16).Select(i => (byte)i).ToArray();
        _data32 = Enumerable.Range(0, 32).Select(i => (byte)(i * 17)).ToArray();
        _data128 = new byte[128];
        _data1024 = new byte[1024];

        new Random(42).NextBytes(_data128);
        new Random(42).NextBytes(_data1024);
    }

    // ------------ 64-bit Native ------------
    [Benchmark]
    public ulong Native_64_32B() => SipHash.Compute64(_data32, _key);

    [Benchmark]
    public ulong Native_64_128B() => SipHash.Compute64(_data128, _key);

    [Benchmark]
    public ulong Native_64_1024B() => SipHash.Compute64(_data1024, _key);

    // ------------ 64-bit Managed ------------
    [Benchmark]
    public ulong Managed_64_32B() => SipHash.Compute64(_data32, _key);

    [Benchmark]
    public ulong Managed_64_128B() => SipHash.Compute64(_data128, _key);

    [Benchmark]
    public ulong Managed_64_1024B() => SipHash.Compute64(_data1024, _key);

    // ------------ 128-bit Native ------------
    private byte[] _tmp16 = new byte[16];

    [Benchmark]
    public byte[] Native_128_32B() => SipHash.Compute128(_data32, _key);

    [Benchmark]
    public byte[] Native_128_1024B() => SipHash.Compute128(_data1024, _key);

    // ------------ 128-bit Managed ------------
    [Benchmark]
    public byte[] Managed_128_32B() => SipHash.Compute128(_data32, _key);

    [Benchmark]
    public byte[] Managed_128_1024B() => SipHash.Compute128(_data1024, _key);
}

internal class Program
{
    static void Main(string[] args)
    {
        BenchmarkRunner.Run<SipHashBenchmark>();
    }
}
