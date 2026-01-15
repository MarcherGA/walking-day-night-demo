using System.Collections;
using System.Collections.Generic;
using Sydewa;
using UnityEngine;

public class SetTimeOfDay : MonoBehaviour
{

    [SerializeField] private LightingManager _lightningManager;
    [SerializeField] [Range(0, 24)] private float _timeOfDayToSet = 12f;

    void Awake()
    {
        if(_lightningManager == null)
        {
            _lightningManager = FindObjectOfType<LightingManager>();
        }
    }

    public void SetTime()
    {
        _lightningManager.TimeOfDay = _timeOfDayToSet;
    }
}
