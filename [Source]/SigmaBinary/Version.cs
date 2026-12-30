using UnityEngine;


namespace SigmaBinaryPlugin
{
    [KSPAddon(KSPAddon.Startup.Instantly, true)]
    public class Version : MonoBehaviour
    {
        public static readonly System.Version number = new System.Version("1.7.4");

        void Awake()
        {
#if KSP_RETOOLED
            const string runtime = "Retooled 1.13.0";
#else
            const string runtime = "stock KSP 1.12.5";
#endif
            UnityEngine.Debug.Log("[SigmaLog] Version Check:   Sigma Binary v" + number + " (" + runtime + " build)");
        }
    }
}
