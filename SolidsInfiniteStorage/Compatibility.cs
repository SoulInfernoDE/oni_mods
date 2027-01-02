using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Keeps the buildings and their contents when a new build of the game no longer fits every part of this mod. The
    /// game would otherwise switch off the whole mod, and everything in the storages would be lost with the next save.
    /// Each part is tried on its own: one that does not fit stays off, and the reason is in Player.log.
    /// This class itself must not use anything from the game.
    /// </summary>
    internal static class Compatibility
    {
        private const string Prefix = "[SolidsInfiniteStorage] ";
        private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        private static readonly Dictionary<string, bool> Checked = new Dictionary<string, bool>();
        private static readonly HashSet<string> Reported = new HashSet<string>();
        private static readonly HashSet<string> Active = new HashSet<string>();

        /// <summary>Whether something does not work with this build of the game.</summary>
        internal static bool IsLimited => Reported.Count > 0;

        /// <summary>Whether a storage or container is missing altogether. Saving would lose what was in it.</summary>
        internal static bool IsLost { get; private set; }

        /// <summary>A storage or container could not be created in any way: warns the player in every colony.</summary>
        internal static void Lose(string part, Exception e)
        {
            Report(part, e);
            if (IsLost)
            {
                return;
            }

            IsLost = true;
            Run(nameof(LostNotice), () =>
            {
                GameObject go = new GameObject(nameof(LostNotice));
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.AddComponent<LostNotice>();
            });
        }

        /// <summary>
        /// Applies patch classes that only make sense together. If one fails, none of them stays.
        /// They are given by name: mentioning a type that cannot be loaded would already be an error here.
        /// </summary>
        internal static bool Patch(Harmony harmony, string part, string[] patches, params string[] needs)
        {
            if (!needs.All(Fits) || !patches.All(Fits))
            {
                Report(part, null);
                return false;
            }

            List<Type> types = patches.Select(Find).ToList();
            try
            {
                foreach (Type type in types)
                {
                    harmony.CreateClassProcessor(type).Patch();
                }

                Active.Add(part);
                return true;
            }
            catch (Exception e)
            {
                Report(part, e);
                Run(part, () => Undo(harmony, types));
                return false;
            }
        }

        internal static bool IsActive(string part)
        {
            return Active.Contains(part);
        }

        private static void Undo(Harmony harmony, List<Type> types)
        {
            foreach (MethodBase original in harmony.GetPatchedMethods().ToList())
            {
                Patches patches = Harmony.GetPatchInfo(original);
                foreach (HarmonyLib.Patch patch in Join(patches.Prefixes, patches.Postfixes, patches.Finalizers))
                {
                    if (types.Contains(patch.PatchMethod.DeclaringType))
                    {
                        harmony.Unpatch(original, patch.PatchMethod);
                    }
                }
            }
        }

        /// <summary>Adds a component of this mod, unless it or something it needs does not fit.</summary>
        internal static bool Add(GameObject go, string component, params string[] needs)
        {
            if (!needs.All(Fits) || !Fits(component))
            {
                Report(component, null);
                return false;
            }

            return Run(component, () =>
            {
                Type type = Find(component);
                if (go.GetComponent(type) == null)
                {
                    go.AddComponent(type);
                }
            });
        }

        /// <summary>
        /// Whether everything this class uses still exists in the game. Reads the code of its methods and looks up
        /// whatever is mentioned there, which fails if it is gone. Nothing is run or translated to machine code:
        /// that can crash the whole game if something is missing.
        /// </summary>
        internal static bool Fits(string name)
        {
            if (Checked.TryGetValue(name, out bool fits))
            {
                return fits;
            }

            fits = true;
            try
            {
                Type type = Find(name) ?? throw new TypeLoadException(name);
                foreach (Type part in Join(new[] { type }, type.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public)))
                {
                    foreach (MethodBase method in Join<MethodBase>(part.GetMethods(Declared), part.GetConstructors(Declared)))
                    {
                        if (method.GetMethodBody() != null && !method.ContainsGenericParameters)
                        {
                            fits &= Run(name + "." + method.Name, () => PatchProcessor.ReadMethodBody(method).ToList());
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Report(name, e);
                fits = false;
            }

            Checked[name] = fits;
            return fits;
        }

        /// <summary>Not Concat: the game has one of its own, which the compiler would take.</summary>
        private static List<T> Join<T>(params IEnumerable<T>[] parts)
        {
            return parts.SelectMany(part => part).ToList();
        }

        /// <summary>A component of the game, added if it is not there yet.</summary>
        internal static T Ensure<T>(GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            return component != null ? component : go.AddComponent<T>();
        }

        private static Type Find(string name)
        {
            return typeof(Compatibility).Assembly.GetType(typeof(Compatibility).Namespace + "." + name);
        }

        /// <summary>Runs one step. An error is reported once and does not reach the game.</summary>
        internal static bool Run(string part, System.Action step)
        {
            try
            {
                step();
                return true;
            }
            catch (Exception e)
            {
                Report(part, e);
                return false;
            }
        }

        internal static T Get<T>(string part, Func<T> value, T otherwise)
        {
            T result = otherwise;
            Run(part, () => result = value());
            return result;
        }

        /// <summary>The same for an event handler: the other handlers, the game's own included, must still run.</summary>
        internal static Action<object> Guard(string part, Action<object> handler)
        {
            return data =>
            {
                try
                {
                    handler(data);
                }
                catch (Exception e)
                {
                    Report(part, e);
                }
            };
        }

        /// <summary>
        /// Calls a method of the game by the names of its parameters. Works on after the game has added, removed or
        /// reordered some of them, which a direct call does not.
        /// </summary>
        internal static object Call(Type type, string method, Dictionary<string, object> values)
        {
            foreach (MethodInfo candidate in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Where(m => m.Name == method)
                .OrderByDescending(m => m.GetParameters().Count(p => values.ContainsKey(p.Name))))
            {
                ParameterInfo[] parameters = candidate.GetParameters();
                if (parameters.All(p => p.HasDefaultValue || values.TryGetValue(p.Name, out object value) && (value == null || p.ParameterType.IsInstanceOfType(value))))
                {
                    return candidate.Invoke(null, parameters.Select(p =>
                        values.TryGetValue(p.Name, out object value) && (value == null || p.ParameterType.IsInstanceOfType(value)) ? value : p.DefaultValue).ToArray());
                }
            }

            throw new MissingMethodException(type.Name, method);
        }

        private static void Report(string part, Exception e)
        {
            if (Reported.Add(part))
            {
                // A warning on purpose: the game answers an error with its crash window and switches mods off.
                UnityEngine.Debug.LogWarning(Prefix + "\"" + part + "\" does not work with this build of the game and stays off."
                    + (e == null ? "" : " " + e));
            }
        }
    }
}
