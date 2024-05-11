using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.UIElements;

public class BulletPattern : MonoBehaviour
{
    public enum Pattern
    {
        SineWave
    }

    [Serializable]
    public class SineWave
    {
        // Sine wave attributes
        [SerializeField, MinValue(1f), MaxValue(50f), AllowNesting] public float amplitude;
        [SerializeField, MinValue(1f), MaxValue(50f), AllowNesting] public float frequency;
        [SerializeField, MinValue(0f), MaxValue(0.9f), AllowNesting] public float phase;

        // Specify a safe window between bullets
        // TODO: Shift the safe window position over time
        [SerializeField, AllowNesting] public bool blankPeriod;
        [SerializeField, ShowIf("blankPeriod"), MinValue(0.4f), MaxValue(1.6f), AllowNesting] public float blankPeriodSizeSin;

        // TODO: Make this an offset from object rotation?
        [MinValue(0f), MaxValue(359f), AllowNesting] public float fireDirectionDegrees;

        // Initialised at runtime
        [HideInInspector] public Vector2 fireDirection;
    }

    //
    // Select bullet pattern
    //
    [SerializeField] private Pattern pattern;
    // Structs for pattern specific settings are only shown (and used) if that pattern is selected
    [SerializeField, ShowIf("pattern", Pattern.SineWave), AllowNesting] private SineWave sineWave = new();

    [Space(5)]

    //
    // Common pattern settings
    //
    [SerializeField, MinValue(1f), MaxValue(20f)] private float spawnOffset; // Offset from transform position
    [SerializeField, MinValue(0f), MaxValue(60f)] private float startDelayMs; // Delay in Ms before bullets spawn after starting the pattern
    [SerializeField, MinValue(0.5f), MaxValue(10f)] private float bulletSpeed; // Speed for each projectile in the pattern
    [SerializeField, MinValue(1), MaxValue(1000)] private int bulletCount; // Number of bullets in the pattern
    [SerializeField, MinValue(5f), MaxValue(50f)] private float fireDelayMs; // Delay in Ms between each bullet
    // Specify a safe window between bullets
    // TODO: Is this needed, or should the safe window parameters be pattern specific?
    [SerializeField, AllowNesting] public bool blankPeriod;
    // After how many bullets should each blanking period occur
    [SerializeField, MinValue(2), ShowIf("blankPeriod"), MaxValue(100)] private int blankFrequency;
    // How many bullets will be skipped when a blanking period occurs
    [SerializeField, MinValue(1), ShowIf("blankPeriod"), MaxValue(10)] private int blankLength;

    [Space(5)]

    [SerializeField] private Bullet bulletPrefab;

    // Current state
    private bool started;
    private float startTimeSecs;
    private float startTimeMs;
    private float fireStartTimeSecs;
    private int firedCount;

    private void OnValidate()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("Bullet prefab is not set!");
        }
    }

    private void Start()
    {
        started = false;
    }

    private void Update()
    {
        if (!started)
        {
            // Pattern hasn't been started yet
            return;
        }

        float currentTimeSecs = Time.time;
        float currentTimeMs = currentTimeSecs * 100;
        if (currentTimeMs < startTimeSecs + startDelayMs)
        {
            // Waiting for start delay
            return;
        }

        if (firedCount > 0 && currentTimeMs < startDelayMs + (firedCount * fireDelayMs))
        {
            // Waiting for fire delay
            return;
        }

        // Update count even if this is a blank
        firedCount++;

        if (blankPeriod && firedCount % blankFrequency < blankLength)
        {
            // Don't fire anything on this cycle
            return;
        }

        // Time to fire something
        float relativeTime = currentTimeSecs - fireStartTimeSecs;
        switch (pattern)
        {
            case Pattern.SineWave:
                float sin = Mathf.Sin(sineWave.phase + relativeTime * sineWave.frequency);
                // TODO: This will need to change to allow the window to move over time
                if (sineWave.blankPeriod && sin >= -sineWave.blankPeriodSizeSin/2 && sin <= sineWave.blankPeriodSizeSin/2)
                {
                    break;
                }
                sin *= sineWave.amplitude;

                // Calculate spawn position
                Vector3 spawnPosition = transform.position + transform.forward * spawnOffset;
                spawnPosition.x += sin;

                // Finally instantiate and initialise the bullet
                Bullet bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
                bullet.Initialise(bulletSpeed, sineWave.fireDirection);
                break;
        }

        if (firedCount == bulletCount)
        {
            // All bullets have been fired, end the pattern
            started = false;
        }
    }

    [Button(enabledMode: EButtonEnableMode.Playmode)]
    private void Fire()
    {
        if (started)
        {
            // Pattern has already been started
            return;
        }

        // Initialise common stuff
        firedCount = 0;
        startTimeSecs = Time.time;
        startTimeMs = startTimeSecs * 1000;
        fireStartTimeSecs = startTimeSecs + (startDelayMs / 1000);

        // Anything we need to pre-compute for a specific pattern
        switch (pattern)
        {
            case Pattern.SineWave:
                float fireDirectionRadians = sineWave.fireDirectionDegrees * Mathf.Deg2Rad;
                sineWave.fireDirection = new(Mathf.Sin(fireDirectionRadians), Mathf.Cos(fireDirectionRadians));
                break;
        }

        started = true;
    }
}
