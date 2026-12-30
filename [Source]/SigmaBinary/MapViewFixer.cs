using System;
using System.Collections;
using System.Reflection;
using KSP.Localization;
using KSP.UI.Screens.Mapview;
using KSP.UI.Screens.Mapview.MapContextMenuOptions;
using UnityEngine;

namespace SigmaBinaryPlugin
{
    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    class MapViewFixer : MonoBehaviour
    {
        private const BindingFlags TargeterFields = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly FieldInfo MenuMode = typeof(OrbitTargeter).GetField("menuDrawMode", TargeterFields);
        private static readonly FieldInfo ContextMenu = typeof(OrbitTargeter).GetField("ContextMenu", TargeterFields);
        private static readonly FieldInfo OrbitHit = typeof(OrbitTargeter).GetField("orbitCastHit", TargeterFields);
        private static readonly object TargetMode = Enum.Parse(MenuMode.FieldType, "TARGET");

        private MapContextMenu redirectedMenu;

        void Awake()
        {
            DontDestroyOnLoad(this);
        }

        void LateUpdate()
        {
            if (!MapView.MapIsEnabled || SigmaBinary.orbitMarkerTargets.Count == 0)
                return;

            OrbitTargeter targeter = FlightGlobals.ActiveVessel?.orbitTargeter;
            if (targeter == null || !Equals(MenuMode.GetValue(targeter), TargetMode))
                return;

            MapContextMenu menu = (MapContextMenu)ContextMenu.GetValue(targeter);
            if (menu == null || menu == redirectedMenu)
                return;

            var hit = (OrbitRendererBase.OrbitCastHit)OrbitHit.GetValue(targeter);
            OrbitDriver marker = hit.or != null ? hit.or.driver : null;
            if (marker == null || marker.celestialBody == null ||
                !SigmaBinary.orbitMarkerTargets.TryGetValue(marker.celestialBody.transform.name, out string targetName))
                return;

            CelestialBody body = PSystemManager.Instance.localBodies.Find(candidate => candidate.transform.name == targetName);
            if (body == null)
                return;

            StartCoroutine(RedirectMenu(targeter, menu, hit, body));
        }

        private IEnumerator RedirectMenu(OrbitTargeter targeter, MapContextMenu menu, OrbitRendererBase.OrbitCastHit hit, CelestialBody body)
        {
            menu.Dismiss();
            // PopupDialog invokes the stock menu's dismissal callback when Unity destroys it at the end of the frame.
            yield return null;
            if (!MapView.MapIsEnabled || targeter == null || FlightGlobals.ActiveVessel?.orbitTargeter != targeter ||
                body == null || ContextMenu.GetValue(targeter) != null)
                yield break;

            MapContextMenu replacement = null;
            replacement = MapContextMenu.Create(
                Localizer.Format(body.displayName).LocalizeRemoveGender(), new Rect(0.5f, 0.5f, 300f, 75f), hit,
                () =>
                {
                    if (ReferenceEquals(ContextMenu.GetValue(targeter), replacement))
                    {
                        targeter.ClearMenus();
                        ContextMenu.SetValue(targeter, null);
                    }
                },
                new SetAsTarget(body.orbitDriver.Targetable, () => FlightGlobals.fetch.VesselTarget),
                new FocusObject(body.orbitDriver));
            redirectedMenu = replacement;
            ContextMenu.SetValue(targeter, replacement);
            MenuMode.SetValue(targeter, TargetMode);
        }
    }
}
