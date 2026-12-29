
using UnityEngine;

public class EnergyCollectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        Debug.Log("¡Unidad de energía recolectada!");

        Destroy(gameObject);
    }
}
