using System;
using UnityEngine;

public class House : MonoBehaviour
{
    public event Action CameIn;
    public event Action CameOut;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Rogue>(out _))
            CameIn?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Rogue>(out _))
            CameOut?.Invoke();
    }
}
