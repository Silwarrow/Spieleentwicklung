using UnityEngine;
using UnityEngine.UI;

public class EnergyDisplay : MonoBehaviour
{
    [SerializeField] Slider durationSlider;


    void OnEnable()
    {
        EnergyCounter.OnEnergyChanged += EnergyHasBeenUpdated;
        EnergyCounter.OnEnergyReady += EnergyIsReady;
        /* notizen an mich weil ich noch mit den actions struggle
         * Also EnergyHasBeenUpdated() ist nun subscribed zu OnEnergyChanged
         * OnEnergyChanged ist aber keine Methode sondern eine art referenz
         * Undzwar muss man irgendwie Rückwertdenken den im anderen code ist
         *  OnEnergyChanged?.Invoke(currentEnergy);
         * Das macht: alle die zu ÓnEnergyChanged subsribled sind sollen ihre methoden aufruden mit dem WERT currentEnergy
         */
    }
    void OnDisable()
    {
        EnergyCounter.OnEnergyChanged -= EnergyHasBeenUpdated;
        EnergyCounter.OnEnergyReady -= EnergyIsReady;
    }


    private void EnergyIsReady(float maxValue)
    {
        durationSlider.maxValue = maxValue;
        durationSlider.value = EnergyCounter.getCurrentEnergy();
    }

    public void ResetPressed()
    {
        EnergyCounter.resetCurrentEnergy(EnergyCounter.startingEnergy);
    }


    public void EnergyHasBeenUpdated(float value)
    {
        durationSlider.value = value;
    }


}