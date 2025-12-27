using UnityEngine;

public abstract class StressTest : ScriptableObject
{
    [SerializeField]
    internal string unit;
    [SerializeField]
    internal string tooltip;
    internal abstract void Trigger(float intensity, GlobalVariables globalVariables);
}