using System;
using JetBrains.Annotations;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Utilities
{
    public struct FullName
    {
        public string firstName;
        public string lastName;

        public string ToString()
        {
            return firstName + lastName;
        }
    }
    
    public class RandomNameGenerator : MonoBehaviour
    {
        private TextAsset _firstNamesFile;
        private TextAsset _lastNamesFile;

        private string[] _firstNames;
        private string[] _lastNames;
        
        [CanBeNull] public static RandomNameGenerator Instance { get; private set; }
        
        /// <summary>
        ///     Config
        /// </summary>
        private void Awake()
        {
            Instance = Instance ?? this;
            if (Instance != this)
            {
                DestroyImmediate(gameObject);
                return;
            }

            LoadNames();
        }


        private void LoadNames()
        {
            _firstNamesFile = Resources.Load<TextAsset>("first_names");
            _lastNamesFile = Resources.Load<TextAsset>("last_names");
            
            if (_firstNamesFile != null)
                _firstNames = _firstNamesFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            else
                Debug.LogError("First names file not assigned!");

            if (_lastNamesFile != null)
                _lastNames = _lastNamesFile.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            else
                Debug.LogError("Last names file not assigned!");
        }

        /// <summary>
        ///     Generates a random full name by combining a random first name and last name.
        /// </summary>
        public FullName GenerateRandomName()
        {
            if (_firstNames == null || _firstNames.Length == 0 ||
                _lastNames == null || _lastNames.Length == 0)
            {
                Debug.LogError("Names not loaded properly!");
                return new FullName();
            }

            var firstName = _firstNames[Random.Range(0, _firstNames.Length)];
            var lastName = _lastNames[Random.Range(0, _lastNames.Length)];

            return new FullName
            {
                firstName = firstName, 
                lastName = lastName
            } ;
        }
    }
}