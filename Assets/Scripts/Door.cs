using System;
using UnityEngine;

public class Door : MonoBehaviour
{
    private bool _isCameIn = false;

    public event Action CameIn;
    public event Action CameOut;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Rogue>(out _))
        {
            if (!_isCameIn)
            {
                CameIn?.Invoke();
                _isCameIn = true;
            }
            else
            {
                CameOut?.Invoke();
                _isCameIn = false;
            }
        }
    }
}
