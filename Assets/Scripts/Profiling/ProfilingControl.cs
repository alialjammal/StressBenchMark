using System.Collections.Generic;
using UnityEngine;

public class ProfilingControl : MonoBehaviour
{
    public List<ControlProfiling> controlProfiling;


    private void FixedUpdate()
    {
        foreach (var profile in controlProfiling)
        {
            profile.profileName = profile.profilingTool.name;

            if (profile.enabled)
            {
                profile.stats = profile.profilingTool.Profile();
                profile.enabled = false;
            }
        }
    }

    [System.Serializable]
    public class ControlProfiling
    {
        public string profileName;
        public ProfilingTool profilingTool;
        public bool enabled;
        public float stats;
    }
}
