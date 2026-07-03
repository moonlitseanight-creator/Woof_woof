using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flashbang : MonoBehaviour
{
    private SpriteRenderer _sr;
    bool isOnCorou;

    public bool IsOnCorou { get => isOnCorou; set => isOnCorou = value; }
    void Start()
    {
        _sr = GetComponent<SpriteRenderer>();
    }
    public void RanchAction()
    {
        DoDelayAction(0.03f);
    }
    void DoDelayAction(float delaytime)
    {
        StartCoroutine(DelayAction(delaytime));
    }
    IEnumerator DelayAction(float delaytime)
    {
        for (float i = 1; i > -0.1f; i -= 0.1f)
        {
            _sr.color = new Color(1f, 1f, 1f, i);
            yield return new WaitForSeconds(delaytime);

        }
        
    }
}
