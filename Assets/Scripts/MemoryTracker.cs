using UnityEngine;
using UnityEngine.Profiling;

public class MemoryTracker
{
    private float peakMemoryTracker;

    public void StartTracking()
    {
        peakMemoryTracker = 0f;
    }

    public void UpdateMemoryTracking()
    {
        float currentMemory = Profiler.GetTotalReservedMemoryLong() / (1024f * 1024f);

        peakMemoryTracker = Mathf.Max(peakMemoryTracker, currentMemory);
    }
    
    //getter
    public float GetPeakMemoryTracker()
    {
        return peakMemoryTracker;
    }
}
