using System;
using System.Collections;
using UnityEngine;


public class EnergyCounter : MonoBehaviour
{

    [SerializeField] float startValue = 80f;
    [SerializeField] float decreaseSpeed = 1f;

    public static float startingEnergy;
    private static float currentEnergy;
    private static float pauseTimer = 0f;
    private const float pauseDuration = 0.4f;

    public static event Action<float> OnEnergyChanged;
    private static float maxEnergy;
    public static event Action<float> OnEnergyReady;


    void Awake()
    {
        startingEnergy = startValue;
        maxEnergy = startingEnergy;
        currentEnergy = startingEnergy;
    }

    void Start()
    {
        OnEnergyReady?.Invoke(maxEnergy);
    }

    private void Update()
    {
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;
            return;
        }

        if (currentEnergy > 0)
        {
            currentEnergy = MathF.Max(0, currentEnergy - decreaseSpeed * Time.deltaTime);
            OnEnergyChanged?.Invoke(currentEnergy);
        }
    }


    public static void addEnergy(int value)
    {
        currentEnergy = Mathf.Clamp(currentEnergy + value, 0, maxEnergy);
        pauseTimer = pauseDuration;
        OnEnergyChanged?.Invoke(currentEnergy);

    }

    public static float getCurrentEnergy()
    {
        return currentEnergy;
    }

    public static float getStartingEnergy()
    {
        return startingEnergy;
    }

    public static void resetCurrentEnergy(float newValue)
    {
        currentEnergy = Mathf.Clamp(newValue, 0, maxEnergy);
        pauseTimer = pauseDuration;
        OnEnergyChanged?.Invoke(currentEnergy);
    }




}
