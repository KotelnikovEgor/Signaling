using System.Collections;
using UnityEngine;

public class Signaling : MonoBehaviour
{
    [SerializeField] private House _house;
    [SerializeField] private AudioSource _audioSource;

    private readonly float _minVolume = 0f;
    private readonly float _maxVolume = 0.5f;
    private readonly float _rate = 0.01f;

    private Coroutine _coroutine;

    private void Start()
    {
        _house.CameIn += TurnOn;
        _house.CameOut += TurnOff;
        _audioSource.volume = 0f;
    }

    private void OnDisable()
    {
        _house.CameIn -= TurnOn;
        _house.CameOut -= TurnOff;
    }

    private void TurnOn()
    {
        if (_coroutine != null) 
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(ChangeVolume(_maxVolume));
    }

    private void TurnOff()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(ChangeVolume(_minVolume));
    }

    private IEnumerator ChangeVolume(float target)
    {
        WaitForSeconds seconds = new(_rate);

        while (_audioSource.volume != target)
        {
            _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, target, _rate);
            yield return seconds;
        }
    }
}
