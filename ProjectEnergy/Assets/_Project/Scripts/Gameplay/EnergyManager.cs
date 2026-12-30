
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
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (collectedEnergy >= totalEnergy)
            return;

        collectedEnergy++;

        Debug.Log("Energía recolectada: " + collectedEnergy);

        UpdateUI();

        if (collectedEnergy >= totalEnergy)
        {
            GameManager.Instance.WinGame();
        }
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
