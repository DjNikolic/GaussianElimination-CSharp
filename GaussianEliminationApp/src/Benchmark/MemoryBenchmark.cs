namespace GaussianElimination.Benchmark
{
    public class MemoryBenchmark
    {

        public MemorySnapshot TakeSnapshot()
        {
            GCMemoryInfo memory = GC.GetGCMemoryInfo();
            return new MemorySnapshot
            {
                HeapUsedMB = BytesToMB(memory.HeapSizeBytes),
                TotalAllocatedMB = BytesToMB(GC.GetTotalAllocatedBytes()),
                FragmentedHeapMB = BytesToMB(memory.FragmentedBytes),
                GCGen0 = GC.CollectionCount(0),
                GCGen1 = GC.CollectionCount(1),
                GCGen2 = GC.CollectionCount(2)
            };
        }

        public void PrintMemoryStats()
        {
            MemorySnapshot temp = TakeSnapshot();

            Console.WriteLine("HeapUsed - zauzeta heap memorija: " + temp.HeapUsedMB + " MB");
            Console.WriteLine("TotalAllocated - ukupno alocirano od starta: " + temp.TotalAllocatedMB + " MB");
            Console.WriteLine("FragmentedHeap - fragmentirana heap memorija: " + temp.FragmentedHeapMB + " MB");
            Console.WriteLine("NumGC - broj GC ciklusa: " + temp.GCTotal);
            Console.WriteLine();
        }

        public void ForceGC()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        private long BytesToMB(long b)
        {
            return b / 1024 / 1024;
        }
    }
}