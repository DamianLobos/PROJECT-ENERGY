
using UnityEngine;

public class EnergyCollectible : MonoBehaviour
{
    private EnergyManager energyManager;

    private void Start()
    {
        energyManager = FindFirstObjectByType<EnergyManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (energyManager != null)
        {
            energyManager.CollectEnergy();
        }
        else
        {
            Debug.LogError("No se encontró EnergyManager.");
        }

        Destroy(gameObject);
    }
}
