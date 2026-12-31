using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using OniTests; using UnityEngine;
// Needs the helpers Kit and TestLab of the test tool. Not part of the mod. The published film used:
// Movie.Run "2,hat_role_basekeeping1,Happy,11,GoldAmalgam:10.2 Sulfur:10.65 Diamond:11.1 SwampFruit:14.5"
// Films the scene of the animated Workshop preview in one take: a Duplicant brings ore, food and a bottle, leaves,
// comes back and takes everything out again. The walking and working are the game's own; only the order is given here.
public static class Movie
{
    const string BASIN = "SolidsInfiniteStorage", FOOD = "SolidsInfiniteStorageFood"; const int Rate = 16; static int At(int x, int y) => Grid.XYToCell(55 + x, 106 + y);
    static Storage S(GameObject g) => g.GetComponent<Storage>(); static string dir; static int n; static StringBuilder log; static readonly CellOffset[] Here = { new CellOffset(0, 0) };
    static void Air() { foreach (MinionIdentity m in Kit.Dupes()) { TestLab.FillDupe(m); TestLab.Fill(Db.Get().Amounts.Breath.Lookup(m), true); } }
    static void Note(string what) => log.AppendLine("     " + n + " " + what);
    static IEnumerator Wait(float seconds) { float t = Time.time; while (Time.time - t < seconds) yield return null; }
    static IEnumerator Walk(MinionIdentity d, int x) { Navigator v = d.GetComponent<Navigator>(); v.GoTo(At(x, 2), Here); yield return null; while (v.IsMoving()) yield return null; }
    static IEnumerator Work(MinionIdentity d, WorkerBase.StartWorkInfo info) { StandardWorker w = d.GetComponent<StandardWorker>(); info.workable.SetWorkTime(1.4f); w.StartWork(info); do yield return null; while (w.Work(Time.deltaTime) == WorkerBase.WorkResult.InProgress); }

    static IEnumerator Act(MinionIdentity d, GameObject b, GameObject c, GameObject[] goods, int stand)
    {
        Storage back = d.GetComponent<Storage>(); Storage[] to = { S(b), S(c), S(b) };
        yield return Wait(0.6f); Note("comes in"); yield return Walk(d, stand);
        for (int i = 0; i < 3; i++) { Note("brings " + goods[i].PrefabID()); yield return Work(d, new WorkerBase.StartWorkInfo(to[i])); UnityEngine.Object.DestroyImmediate(goods[i].GetComponent<KBatchedAnimTracker>()); back.Transfer(goods[i], to[i], false, true); }
        Note("leaves"); yield return Walk(d, 6); Note("away"); yield return Wait(0.9f); Note("comes back"); yield return Walk(d, stand);
        for (int i = 0; i < 3; i++) { Note("takes " + goods[i].PrefabID()); Pickupable p = goods[i].GetComponent<Pickupable>(); yield return Work(d, new Pickupable.PickupableStartWorkInfo(p, p.TotalAmount * p.PrimaryElement.MassPerUnit, _ => { })); }
        Note("leaves"); yield return Walk(d, 6); Note("away");
    }
    static bool Step(Stack<IEnumerator> s) { while (s.Count > 0) { if (!s.Peek().MoveNext()) { s.Pop(); continue; } if (s.Peek().Current is IEnumerator inner) { s.Push(inner); continue; } return true; } return false; }

    // arg: Duplicant, hat, face, cell to stand on, decoration as "name:place ..."
    public static IEnumerator Run(string arg, StringBuilder o)
    {
        log = o; string[] a = arg.Split(','); dir = Path.Combine(Kit.StateDir, "movie"); if (Directory.Exists(dir)) Directory.Delete(dir, true); Directory.CreateDirectory(dir); n = 0; DiscoveredResources.Instance.Discover("SpiceBread", GameTags.Edible); foreach (SimHashes h in new[] { SimHashes.Water, SimHashes.Cuprite }) { Element e = ElementLoader.FindElementByHash(h); DiscoveredResources.Instance.Discover(e.tag, DiscoveredResources.GetCategoryForTags(new HashSet<Tag>(e.oreTags) { e.tag })); }
        foreach (Pickupable p in Components.Pickupables.Items.ToList()) if (p != null && p.storage == null && p.GetComponent<MinionIdentity>() == null) { Grid.CellToXY(Grid.PosToCell(p), out int px, out int py); if (px >= 55 && px < 101 && py >= 106 && py < 115) Util.KDestroyGameObject(p.gameObject); }
        for (int x = 1; x <= 30; x++) TestLab.Build("Tile", At(x, 1), null, ""); TestLab.Build("DevGenerator", At(20, 7), null, ""); foreach (int x in new[] { 9, 14 }) TestLab.Build("CeilingLight", At(x, 7), null, ""); yield return TestLab.RunFor(1f, 0, Air); yield return Kit.DragUtility("Wire", Enumerable.Range(9, 12).Select(x => At(x, 7)).ToList());
        GameObject b = TestLab.Build(BASIN, At(12, 2), o, "12,2"), c = TestLab.Build(FOOD, At(13, 2), o, "13,2"); yield return TestLab.RunFor(1f, 0, Air); b.GetComponent<TreeFilterable>().UpdateFilters(new HashSet<Tag> { SimHashes.Cuprite.CreateTag(), SimHashes.Water.CreateTag() }); c.GetComponent<TreeFilterable>().UpdateFilters(new HashSet<Tag> { "SpiceBread" });
        for (int x = 1; x <= 44; x++) for (int y = 2; y <= 7; y++) if (!Grid.Solid[At(x, y)]) SimMessages.ReplaceElement(At(x, y), SimHashes.Oxygen, CellEventLogger.Instance.SandBoxTool, 1.8f, 293f);
        MinionIdentity d = Kit.Dupes()[int.Parse(a[0])]; foreach (MinionIdentity m in Kit.Dupes().ToList()) if (m != d) Util.KDestroyGameObject(m.gameObject); MinionResume r = d.GetComponent<MinionResume>(); r.SetHats(a[1], null); MinionResume.ApplyHat(a[1], d.GetComponent<KBatchedAnimController>()); d.GetComponent<FaceGraph>().SetOverrideExpression((Expression)typeof(Database.Expressions).GetField(a[2]).GetValue(Db.Get().Expressions));
        d.GetComponent<MinionBrain>().Stop("film"); d.GetComponent<MinionBrain>().Suspend("film"); d.GetComponent<OxygenBreather>().O2toCO2conversion = 0f; d.transform.SetPosition(Grid.CellToPosCBC(At(6, 2), Grid.SceneLayer.Move));
        GameObject bread = TestLab.Spawn("SpiceBread", At(6, 2)); yield return null; bread.GetComponent<PrimaryElement>().Units = 5; GameObject[] goods = { TestLab.SpawnKg(SimHashes.Cuprite, At(6, 2), 180f), bread, TestLab.SpawnKg(SimHashes.Water, At(6, 2), 100f) }; foreach (GameObject g in goods) d.GetComponent<Storage>().Store(g, true);
        // lies beside the storages as decoration: ores and rocks on the left, fruit on the right
        foreach (string s in a[4].Split(' ')) { string[] q = s.Split(':'); float x = float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture); GameObject g = Enum.TryParse(q[0], out SimHashes h) ? TestLab.SpawnKg(h, At((int)x, 2), 3000f) : TestLab.Spawn(q[0], At((int)x, 2)); yield return null; Vector3 p = g.transform.GetPosition(); p.x = Grid.CellToPos(At(0, 2)).x + x; p.y = Grid.CellToPos(At(0, 2)).y + 0.35f; g.transform.SetPosition(p); }
        Vector3 at = Grid.CellToPos(At(12, 2)); CameraController.Instance.SnapTo(new Vector3(at.x + 0.5f, at.y + 2.15f, 0f), 2.6f); Kit.Deselect(); if (!DebugHandler.HideUI) DebugHandler.ToggleScreenshotMode(); yield return TestLab.RunFor(2f, 0, Air);
        // The fog takes 10 s for one round and the water 6 s. A little faster, both fit into the 18 s of the loop.
        KBatchedAnimController fog = c.GetComponentsInChildren<KBatchedAnimController>(true).First(k => k.name.EndsWith(".inside")); fog.PlaySpeedMultiplier = 10f / 9f; fog.Play("inside", KAnim.PlayMode.Loop); yield return TestLab.RunFor(0.5f, 0, Air);
        if (a.Length > 5) { o.AppendLine("RESULT PASS 1/1"); yield break; }
        SpeedControlScreen.Instance.SetSpeed(0); Kit.Unpause(); Time.captureDeltaTime = 1f / Rate; Stack<IEnumerator> act = new Stack<IEnumerator>(); act.Push(Act(d, b, c, goods, int.Parse(a[3]))); int end = -1; float t0 = Time.time;
        while ((end < 0 || n < end) && n < 480)
        {
            if (end < 0 && !Step(act)) end = Math.Max(n + 8, 18 * Rate + 4); yield return new WaitForEndOfFrame(); int h = Screen.height; Texture2D s = new Texture2D(h, h, TextureFormat.RGB24, false); s.ReadPixels(new Rect((Screen.width - h) / 2, 0, h, h), 0, 0); File.WriteAllBytes(Path.Combine(dir, n.ToString("0000") + ".jpg"), s.EncodeToJPG(95)); UnityEngine.Object.Destroy(s); n++; if (n % 10 == 0) Air(); yield return null;
        }
        Time.captureDeltaTime = 0f; Kit.Pause(); Note("end after " + (Time.time - t0) + " s"); o.AppendLine("RESULT PASS 1/1");
    }
}
