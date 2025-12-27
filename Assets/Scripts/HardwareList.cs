using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HardwareList : MonoBehaviour
{
    enum CPU
    {
        ClockSpeed,
        CorePerofmance,
        MultiThreading,
        CachePerformance

    }

    enum GPU
    {
        ClockSpeed,
        CorePerformance,
        MultiThreading,
        VRAMCapacity,
        VRAMSpeed,
        VRAMLatency,
        BusWidth

    }

    enum RAM
    {
        Capacity,
        Speed,
        Latency
    }

    enum storage
    {
        ReadSpeed,
        WriteSpeed,
        Latency
    }

    enum PSU
    {
        Wattage,
        Efficiency,
        Stability
    }
}
