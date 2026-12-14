using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

namespace Authentication.Benchmarks
{
    /// <summary>Validates the one-minute sample of sleigh codes extracted by the elves (1,000,000 lines).</summary>
    [MemoryDiagnoser]
    [InProcess]
    public class SleighValidation
    {
        private string[] codes = [];

        [GlobalSetup]
        public void LoadCodes() =>
            codes = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "codes"));

        [Benchmark(Baseline = true)]
        public int Current()
        {
            var valid = 0;
            foreach (var code in codes)
            {
                if (Sleigh.IsValidCode(code))
                    valid++;
            }

            return valid;
        }

        [Benchmark]
        public int New()
        {
            var valid = 0;
            foreach (var code in codes)
            {
                if (Sleigh_New.IsValidCode(code))
                    valid++;
            }

            return valid;
        }

        [Benchmark]
        public int Newer()
        {
            var valid = 0;
            foreach (var code in codes)
            {
                if (Sleigh_Newer.IsValidCode(code))
                    valid++;
            }

            return valid;
        }
    }
}