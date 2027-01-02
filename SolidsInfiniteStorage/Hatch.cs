using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The hatch of the intake. It is open while somebody brings or takes something. The game's own storages only
    /// move theirs once everything is over, and not at all when a whole pile of food is taken.
    /// Every step waits for the end of the animation before it, so the hatch never jumps, and two items in quick
    /// succession keep it open. It stands still while it is out of view, as in the game's own buildings.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class Hatch : KMonoBehaviour
    {
        private enum Phase
        {
            Closed,
            Opening,
            Open,
            Closing,
            Alone, // something was moved without a worker: opens and closes once
        }

        private static readonly Dictionary<WorkerBase, Hatch> InUse = new Dictionary<WorkerBase, Hatch>();

        private readonly HashSet<WorkerBase> workers = new HashSet<WorkerBase>();
        private KBatchedAnimController controller;
        private Phase phase = Phase.Closed;
        private bool taking;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            controller = GetComponent<KBatchedAnimController>();
            Subscribe((int)GameHashes.OnStorageInteracted, Compatibility.Guard(nameof(Hatch), Moved));
            Subscribe((int)GameHashes.AnimQueueComplete, Compatibility.Guard(nameof(Hatch), Next));
        }

        protected override void OnCleanUp()
        {
            Forget();
            base.OnCleanUp();
        }

        protected override void OnLoadLevel()
        {
            Forget();
            base.OnLoadLevel();
        }

        private void Forget()
        {
            foreach (WorkerBase worker in workers)
            {
                InUse.Remove(worker);
            }

            workers.Clear();
        }

        /// <summary>A Duplicant, robot or Auto-Sweeper starts to work on something.</summary>
        internal static void Begin(WorkerBase worker)
        {
            WorkerBase.StartWorkInfo info = worker.GetStartWorkInfo();
            if (info == null || worker.GetState() == WorkerBase.State.Idle)
            {
                return; // over before it began
            }

            Pickupable item = (info as Pickupable.PickupableStartWorkInfo)?.originalPickupable;
            Storage storage = item != null ? item.storage : info.workable as Storage;
            if (storage != null && storage.TryGetComponent(out Hatch hatch))
            {
                End(worker);
                InUse[worker] = hatch;
                hatch.workers.Add(worker);
                hatch.taking = item != null;
                if (hatch.phase == Phase.Closed)
                {
                    hatch.Play(Phase.Opening, "working_pre");
                }
            }
        }

        /// <summary>The work is done or was cancelled.</summary>
        internal static void End(WorkerBase worker)
        {
            if (InUse.TryGetValue(worker, out Hatch hatch))
            {
                InUse.Remove(worker);
                hatch.workers.Remove(worker);
            }
        }

        private void Moved(object data)
        {
            if (phase == Phase.Closed)
            {
                Play(Phase.Alone, "working");
            }
        }

        private void Next(object data)
        {
            switch (phase)
            {
                case Phase.Opening:
                    PlayOpen();
                    break;
                case Phase.Open:
                    if (IsNeeded())
                    {
                        PlayOpen();
                    }
                    else
                    {
                        Play(Phase.Closing, "working_pst");
                    }

                    break;
                case Phase.Closing:
                case Phase.Alone:
                    if (IsNeeded())
                    {
                        Play(Phase.Opening, "working_pre");
                    }
                    else
                    {
                        Play(Phase.Closed, "off");
                    }

                    break;
            }
        }

        private bool IsNeeded()
        {
            // Whoever vanished in the middle of the work must not keep the hatch open for ever.
            foreach (WorkerBase worker in workers.Where(w => w == null || w.GetState() == WorkerBase.State.Idle).ToList())
            {
                InUse.Remove(worker);
                workers.Remove(worker);
            }

            return workers.Count > 0;
        }

        private void PlayOpen()
        {
            Play(Phase.Open, taking ? "working_out" : "working_in");
        }

        private void Play(Phase next, string anim)
        {
            phase = next; // first, an animation may end at once
            controller.Play(anim);
        }
    }

    [HarmonyPatch(typeof(StandardWorker), nameof(StandardWorker.StartWork))]
    internal static class StandardWorker_StartWork_Patch
    {
        private static void Postfix(StandardWorker __instance)
        {
            Compatibility.Run(nameof(Hatch), () => Hatch.Begin(__instance));
        }
    }

    /// <summary>The game comes here after every piece of work, whether it was finished or cancelled.</summary>
    [HarmonyPatch(typeof(StandardWorker), "InternalStopWork")]
    internal static class StandardWorker_InternalStopWork_Patch
    {
        private static void Postfix(StandardWorker __instance)
        {
            Compatibility.Run(nameof(Hatch), () => Hatch.End(__instance));
        }
    }
}
