// Films the scene of the animated Workshop preview in a test colony (needs the helpers Kit and TestLab of the test tool).
// Run: Movie.Run "2,hat_role_basekeeping1,Happy" (Duplicant, hat, face). Not part of the mod.
using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using OniTests; using UnityEngine;
public static class Movie
{
    const string BASIN = "SolidsInfiniteStorage", FOOD = "SolidsInfiniteStorageFood"; static int At(int x, int y) => Grid.XYToCell(55 + x, 106 + y); static Tag T(SimHashes h) => h.CreateTag();
    static Storage S(GameObject g) => g.GetComponent<Storage>(); static void Set(GameObject g, params Tag[] t) => g.GetComponent<TreeFilterable>().UpdateFilters(new HashSet<Tag>(t)); static void Prio(GameObject g, int p) => g.GetComponent<Prioritizable>().SetMasterPriority(new PrioritySetting(PriorityScreen.PriorityClass.basic, p));
    static void Air() { foreach (MinionIdentity m in Kit.Dupes()) { TestLab.FillDupe(m); TestLab.Fill(Db.Get().Amounts.Breath.Lookup(m), true); } }
    static void Haul(MinionIdentity m, bool on) { foreach (ChoreGroup g in Db.Get().ChoreGroups.resources) m.GetComponent<ChoreConsumer>().SetPermittedByUser(g, on && (g == Db.Get().ChoreGroups.Storage || g == Db.Get().ChoreGroups.Hauling)); }
    static string dir; static int n; static StringBuilder log;
    static IEnumerator Shoot(Func<bool> until, float max, string what)
    {
        float t0 = Time.time; int first = n; while (!until() && Time.time - t0 < max) { yield return new WaitForEndOfFrame(); int h = Screen.height, x = (Screen.width - h) / 2; Texture2D s = new Texture2D(h, h, TextureFormat.RGB24, false); s.ReadPixels(new Rect(x, 0, h, h), 0, 0); File.WriteAllBytes(Path.Combine(dir, n.ToString("0000") + ".jpg"), s.EncodeToJPG(95)); UnityEngine.Object.Destroy(s); n++; if (n % 10 == 0) Air(); yield return null; }
        log.AppendLine("     " + what + ": " + first + "-" + (n - 1) + (until() ? "" : " TIMEOUT"));
    }
    public static IEnumerator Run(string arg, StringBuilder o)
    {
        log = o; string[] a = arg.Split(','); int who = int.Parse(a[0]); dir = Path.Combine(Kit.StateDir, "movie"); if (Directory.Exists(dir)) Directory.Delete(dir, true); Directory.CreateDirectory(dir); n = 0; DiscoveredResources.Instance.Discover("SpiceBread", GameTags.Edible); foreach (SimHashes h in new[] { SimHashes.Obsidian, SimHashes.Water, SimHashes.Cuprite }) { Element e = ElementLoader.FindElementByHash(h); DiscoveredResources.Instance.Discover(e.tag, DiscoveredResources.GetCategoryForTags(new HashSet<Tag>(e.oreTags) { e.tag })); }
        foreach (Pickupable p in Components.Pickupables.Items.ToList()) if (p != null && p.storage == null && p.GetComponent<MinionIdentity>() == null) { Grid.CellToXY(Grid.PosToCell(p), out int px, out int py); if (px >= 55 && px < 101 && py >= 106 && py < 115) Util.KDestroyGameObject(p.gameObject); }
        for (int x = 1; x <= 30; x++) TestLab.Build("Tile", At(x, 1), null, ""); TestLab.Build("DevGenerator", At(20, 7), null, ""); foreach (int x in new[] { 9, 14 }) TestLab.Build("CeilingLight", At(x, 7), null, ""); yield return TestLab.RunFor(1f, 0, Air); yield return Kit.DragUtility("Wire", Enumerable.Range(9, 12).Select(x => At(x, 7)).ToList());
        GameObject b = TestLab.Build(BASIN, At(12, 2), o, "12,2"), c = TestLab.Build(FOOD, At(13, 2), o, "13,2"), b2 = TestLab.Build(BASIN, At(5, 2), o, "5,2"), c2 = TestLab.Build(FOOD, At(6, 2), o, "6,2"); yield return TestLab.RunFor(1f, 0, Air); Set(b2); Set(c2); Prio(b2, 9); Prio(c2, 9);
        for (int x = 1; x <= 44; x++) for (int y = 2; y <= 7; y++) if (!Grid.Solid[At(x, y)]) SimMessages.ReplaceElement(At(x, y), SimHashes.Oxygen, CellEventLogger.Instance.SandBoxTool, 1.8f, 293f);
        var dupes = Kit.Dupes().ToList(); o.AppendLine("     dupes " + string.Join(", ", dupes.Select((m, i) => i + " " + m.GetProperName() + " " + m.PrefabID().Name))); MinionIdentity d = dupes[who]; int k = 0; foreach (MinionIdentity m in dupes) { m.GetComponent<ChoreDriver>().StopChore(); Haul(m, m == d); m.transform.SetPosition(Grid.CellToPosCBC(At(m == d ? 7 : 24 + k++, 2), Grid.SceneLayer.Move)); }
        foreach (MinionIdentity m in dupes) if (m != d) Util.KDestroyGameObject(m.gameObject); if (a.Length > 1) Wear(d, a[1]); if (a.Length > 2) Face(d, a[2]); CameraController.Instance.SnapTo(new Vector3(Grid.CellToPos(At(12, 2)).x - 0.1f, Grid.CellToPos(At(12, 2)).y + 1.85f, 0f), 2.35f); Kit.Deselect(); if (!DebugHandler.HideUI) DebugHandler.ToggleScreenshotMode(); yield return TestLab.RunFor(2f, 0, Air); if (a.Length > 3) { o.AppendLine("RESULT PASS 1/1"); yield break; }
        SpeedControlScreen.Instance.SetSpeed(0); Kit.Unpause(); Time.captureDeltaTime = 1f / 15f; Tag bread = "SpiceBread", obs = T(SimHashes.Cuprite), wat = T(SimHashes.Water); Set(b, obs, wat); Set(c, bread); Func<bool> away = () => Grid.CellColumn(Grid.PosToCell(d)) - 55 <= 7; System.Action leave = () => d.GetSMI<MoveToLocationMonitor.Instance>().MoveToLocation(At(3, 2));
        yield return Shoot(() => false, 0.7f, "empty");
        TestLab.SpawnKg(SimHashes.Cuprite, At(4, 2), 180f); yield return Shoot(() => S(b).items.Count > 0, 20f, "ore in"); leave(); yield return Shoot(away, 8f, "leaves");
        GameObject f = TestLab.Spawn("SpiceBread", At(4, 2)); f.GetComponent<PrimaryElement>().Units = 5; yield return Shoot(() => S(c).items.Count > 0, 20f, "food in"); leave(); yield return Shoot(away, 8f, "leaves");
        TestLab.SpawnKg(SimHashes.Water, At(4, 2), 100f); yield return Shoot(() => S(b).items.Count > 1, 20f, "bottle in"); leave(); yield return Shoot(away, 8f, "leaves"); yield return Shoot(() => false, 1.0f, "full");
        Set(b2, obs); yield return Shoot(() => S(b2).items.Count > 0, 25f, "ore out"); leave(); yield return Shoot(() => false, 0.6f, "gap"); Set(c2, bread); yield return Shoot(() => S(c2).items.Count > 0, 25f, "food out"); leave(); yield return Shoot(() => false, 0.6f, "gap"); Set(b2, obs, wat); yield return Shoot(() => S(b2).items.Count > 1, 25f, "bottle out"); leave(); yield return Shoot(() => false, 0.8f, "empty again");
        Time.captureDeltaTime = 0f; Kit.Pause(); o.AppendLine("     pictures " + n); o.AppendLine("RESULT PASS 1/1");
    }
    public static IEnumerator Cast(string arg, StringBuilder o)
    {
        for (int x = 1; x <= 30; x++) TestLab.Build("Tile", At(x, 1), null, ""); foreach (int x in new[] { 9, 14 }) TestLab.Build("CeilingLight", At(x, 7), null, ""); while (Kit.Dupes().Count < 12) { GameObject go = Util.KInstantiate(Assets.GetPrefab(new Tag(MinionConfig.ID))); go.SetActive(true); new MinionStartingStats(false).Apply(go); go.transform.SetPosition(Grid.CellToPosCBC(At(20, 2), Grid.SceneLayer.Move)); yield return null; }
        yield return TestLab.RunFor(1f, 0, Air); int k = 0; foreach (MinionIdentity m in Kit.Dupes()) { Haul(m, false); m.GetComponent<ChoreDriver>().StopChore(); m.transform.SetPosition(Grid.CellToPosCBC(At(4 + k++, 2), Grid.SceneLayer.Move)); } yield return TestLab.RunFor(0.4f, 0, Air); CameraController.Instance.SnapTo(Grid.CellToPos(At(10, 3)), 3.4f); Kit.Deselect(); o.AppendLine(string.Join(", ", Kit.Dupes().Select((m, i) => i + " " + m.GetProperName()))); yield return Kit.Frames(3); o.AppendLine("RESULT PASS 1/1");
    }
    static void Face(MinionIdentity m, string e) { m.GetComponent<FaceGraph>().SetOverrideExpression((Expression)typeof(Database.Expressions).GetField(e).GetValue(Db.Get().Expressions)); }
    static void Wear(MinionIdentity m, string hat) { MinionResume r = m.GetComponent<MinionResume>(); r.SetHats(hat, null); MinionResume.ApplyHat(hat, m.GetComponent<KBatchedAnimController>()); }
    public static IEnumerator Hat(string arg, StringBuilder o)
    {
        MinionIdentity d = Kit.Dupes()[2]; Kit.Dupes().ToList().ForEach(m => { Haul(m, false); m.GetComponent<ChoreDriver>().StopChore(); m.transform.SetPosition(Grid.CellToPosCBC(At(m == d ? 10 : 24, 2), Grid.SceneLayer.Move)); }); string[] h = arg.Split(','); Wear(d, h[0]); if (h.Length > 1) Face(d, h[1]); yield return TestLab.RunFor(0.5f, 0, Air); CameraController.Instance.SnapTo(d.transform.GetPosition() + new Vector3(0, 1f, 0), 2f); if (!DebugHandler.HideUI) DebugHandler.ToggleScreenshotMode(); yield return Kit.Frames(5); o.AppendLine("RESULT PASS 1/1");
    }
}
