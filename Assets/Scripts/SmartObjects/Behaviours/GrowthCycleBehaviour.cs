using System;
using System.Collections.Generic;
using AI;
using UnityEngine;

namespace SmartObjects.Behaviours
{
    public enum ETreeState
    {
        PLANTED,
        GROWING,
        FULLY_GROWN
    }

    /// <summary>
    /// Manages a multi-stage growth lifecycle (PLANTED → GROWING → FULLY_GROWN).
    /// Implements IDepletionCondition so that DepletableResourceBehaviour on the
    /// same GameObject is gated until the resource is fully grown.
    /// Implements ISmartObjectBehaviour.CanReserve() to block agent reservation
    /// until fully grown.
    /// </summary>
    public class GrowthCycleBehaviour : MonoBehaviour, ISmartObjectBehaviour, IDepletionCondition
    {
        [SerializeField] private float treeChangeStateTime = 120f;
        [SerializeField] private List<Sprite> spriteTextures = new List<Sprite>(3);

        private ETreeState _treeState = ETreeState.PLANTED;
        private CountdownTimer _growthCountdown;
        private SpriteRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();

            if (_renderer == null || spriteTextures == null)
            {
                Debug.LogWarning("No SpriteRenderer component found on " + gameObject.name);
                return;
            }

            SetState(ETreeState.PLANTED);
        }

        private void Start()
        {
            _growthCountdown = new CountdownTimer(treeChangeStateTime);
            _growthCountdown.Start();
            _growthCountdown.OnTimerStop += () =>
            {
                switch (_treeState)
                {
                    case ETreeState.PLANTED:
                        SetState(ETreeState.GROWING);
                        _growthCountdown.Start();
                        break;
                    case ETreeState.GROWING:
                        SetState(ETreeState.FULLY_GROWN);
                        break;
                }
            };
        }

        private void Update()
        {
            _growthCountdown.Tick(Time.deltaTime);
        }

        // ISmartObjectBehaviour — growth cycle never directly handles action callbacks
        public bool CanHandle(string actionName) => false;

        /// <summary>Blocks reservation until the resource is fully grown.</summary>
        public bool CanReserve() => _treeState == ETreeState.FULLY_GROWN;

        public void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner) { }
        public void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner) { }

        // IDepletionCondition — checked by DepletableResourceBehaviour.CanHandle
        public bool CanDeplete() => _treeState == ETreeState.FULLY_GROWN;

        public void SetState(ETreeState newState)
        {
            _treeState = newState;

            try
            {
                _renderer.sprite = spriteTextures[(int)_treeState];
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to set Sprite Texture: " + ex.Message);
            }
        }
    }
}
