
using UnityEngine;
using TMPro;

public class EnergyManager : MonoBehaviour
{
    [Header("Energy Settings")]
    [SerializeField] private int totalEnergy = 5;

    [Header("UI")]
    [SerializeField] private TMP_Text energyText;

    private int collectedEnergy = 0;

    private void Start()
    {
        UpdateUI();
    }

    public void CollectEnergy()
    {
        collectedEnergy++;

        Debug.Log("Energía recolectada: " + collectedEnergy);

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (energyText != null)
        {
            energyText.text =
                "ENERGÍA: " + collectedEnergy + " / " + totalEnergy;
        }
    }
}
