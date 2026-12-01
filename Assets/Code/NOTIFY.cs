using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class NOTIFY : MonoBehaviour
{
    public RectTransform notif;
    public float timer, maxTime;
    public Animation animtor;
    void Start()
    {
        StartCoroutine(doTheThing());
    }

    // Update is called once per frame
    void Update()
    {

    }

    public IEnumerator doTheThing()
    {
        animtor.Play("SlideDown");
        while (timer <= maxTime)
        {
            yield return null;
            timer += Time.deltaTime;
        }
        animtor.Play("SlideUp");
    }

    
}
