using System;
using System.Collections.Generic;
using System.Linq;
using AI.Data;
using UnityEngine;

namespace Components.Thoughts.Data
{
    #region Thoughts SO

    [Serializable]
    public class ActionThoughts
    {
        public string[] positiveMessages;
        public string[] negativeMessages;
        public List<TraitModifier> traitModifiers = new();
    }

    [Serializable]
    public struct TraitModifier
    {
        public StringKey traitKey;
        public string suffix;
    }

    [Serializable]
    public struct ActionThoughtPair
    {
        public StringKey actionKey;
        public ActionThoughts thoughts;
    }

    [Serializable]
    public class ThoughtCategorySO
    {
        public string categoryName;
        public List<ActionThoughtPair> actions;
    }

    #endregion

    /// <summary>
    ///     Thoughts DB to create and store thoughts against StringKeys
    ///     Primary use is against AgentBelief effects so when an action has been completed
    ///     It will perform a lookup in here to get the relevant though
    /// </summary>
    [CreateAssetMenu(menuName = "AI/ThoughtDatabase")]
    public class ThoughtDatabase : ScriptableObject
    {
        public List<ThoughtCategorySO> categories;
        public ActionThoughts fallbackGeneric;
        public List<TraitModifier> globalTraitSuffixes;
        private Dictionary<StringKey, Dictionary<StringKey, string>> _actionTraitCache;
        private Dictionary<StringKey, string> _globalTraitCache;


        private Dictionary<StringKey, ActionThoughts> _templateCache;

        public void Initialise()
        {
            _templateCache = new Dictionary<StringKey, ActionThoughts>();
            _actionTraitCache = new Dictionary<StringKey, Dictionary<StringKey, string>>();
            _globalTraitCache = globalTraitSuffixes.ToDictionary(x => x.traitKey, x => x.suffix);

            //go thought each category and store the thoughts in 
            foreach (var category in categories)
            foreach (var pair in category.actions)
            {
                // check if we have any duplicate action
                if (_templateCache.ContainsKey(pair.actionKey))
                    Debug.LogWarning(
                        $"Duplicate action '{pair.actionKey.name}' in category '{category.categoryName}'.");

                _templateCache[pair.actionKey] = pair.thoughts;

                // Cache action-specific trait overrides
                if (pair.thoughts.traitModifiers.Count > 0)
                    _actionTraitCache[pair.actionKey] = pair.thoughts.traitModifiers
                        .ToDictionary(x => x.traitKey, x => x.suffix);
            }
        }

        public ActionThoughts GetTemplate(StringKey actionKey)
        {
            return _templateCache.GetValueOrDefault(actionKey) ?? fallbackGeneric;
        }

        public string GetTraitSuffixes(List<StringKey> traitKeys, StringKey actionKey)
        {
            var traits = "";

            foreach (var key in traitKeys)
            {
                if (key == null)
                {
                    Debug.LogError($"Key is NULL for '{actionKey.name}'.");
                    continue;
                }
                // action-specific lookup
                if (_actionTraitCache.TryGetValue(actionKey, out var actionTraits)
                    && actionTraits.TryGetValue(key, out var suffix))
                {
                    if (traits.Length > 0)
                        traits += $", {suffix}";
                    else
                        traits += $"{suffix}";
                }
                
            }

            return traits;
        }
    }
}