using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TimeOutPannelManager : MonoBehaviour
{
    [SerializeField] private GameObject timeOutPannel;
    [SerializeField] private float timeOut;
    private Coroutine _currentTimeOutCheckFlow;
    
    public void CheckTimeout()
    {
        timeOutPannel.SetActive(false);
        if (_currentTimeOutCheckFlow != null)
        {
            StopCoroutine(_currentTimeOutCheckFlow);
            _currentTimeOutCheckFlow = StartCoroutine(CheckTimeoutFlow());
        }
        else
        {
            _currentTimeOutCheckFlow = StartCoroutine(CheckTimeoutFlow());
        }
    }

    private IEnumerator CheckTimeoutFlow()
    {
        yield return new WaitForSeconds(timeOut);
        timeOutPannel.SetActive(true);
        _currentTimeOutCheckFlow = null;
    }
    
}
