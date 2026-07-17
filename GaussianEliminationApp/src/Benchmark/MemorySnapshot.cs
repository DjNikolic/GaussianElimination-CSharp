namespace GaussianElimination.Benchmark
{
    public class MemorySnapshot
    {
        public long HeapUsedMB { get; set; }
        public long TotalAllocatedMB { get; set; }
        public long FragmentedHeapMB { get; set; }
        public int GCGen0 { get; set; }
        public int GCGen1 { get; set; }
        public int GCGen2 { get; set; }
        public int GCTotal => GCGen0 + GCGen1 + GCGen2;
    }
}