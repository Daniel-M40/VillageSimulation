using System.Linq;
using CameraController;
using MapGenerationSystem;
using UnityEngine;

namespace Audio
{
    [RequireComponent(typeof(Camera2DController))]
    public class WorldAudio : MonoBehaviour
    {
        //Based on the max zoo,
        [SerializeField] private float height = 10f;
        [SerializeField] private float reCheckSound = 3f;
        private Camera2DController _camera2DController;
        private CountdownTimer _incrementTimer;

        private void Start()
        {
            //get camera component
            _camera2DController = GetComponent<Camera2DController>();

            if (_camera2DController == null)
            {
                Debug.LogError("Failed to find camera 2D controller");
                return;
            }

            _incrementTimer = new CountdownTimer(reCheckSound);

            SetupTimers();
        }

        private void Update()
        {
            // use unscaled delta time as we dont want this to be affect by the time speed up 
            _incrementTimer.Tick(Time.unscaledDeltaTime);
        }

        private void SetupTimers()
        {
            _incrementTimer.OnTimerStop += () =>
            {
                var currentPanHeight = _camera2DController.GetCurrentZoom();

                //check pan height
                if (currentPanHeight >= height)
                    //play winds
                    AudioManager.Instance?.PlaySong(0);
                else
                    PlayAmbientSoundBasedOnBiome();
                _incrementTimer.Start();
            };
            _incrementTimer.Start();
        }

        private EBiomeType GetMostFrequentBiome()
        {
            var visibleTiles = _camera2DController.GetVisibleTiles();

            if (visibleTiles == null || visibleTiles.Count == 0)
                return default;

            return visibleTiles
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;
        }

        private void PlayAmbientSoundBasedOnBiome()
        {
            //get most frequent value
            var type = GetMostFrequentBiome();

            //play sound based on list
            AudioManager.Instance?.PlaySoundBasedOnBiome(type);
        }
    }
}