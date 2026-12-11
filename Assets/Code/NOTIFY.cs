using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class NOTIFY : MonoBehaviour
{
    public RectTransform notif;
    public TextMeshProUGUI text;
    public float timer, maxTime;
    public float otherTimer;
    public int otherMaxTime;
    public Animation animtor;
    public string[] notifs;
    public bool running;
    public AudioSource source;
    public AudioClip clipC4;
    void Start()
    {
        StartCoroutine(doTheThing("Reminder: Start working on music"));
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= otherMaxTime)
        {
            timer = 0;
            StartCoroutine(doTheThing(notifs[Random.Range(0, notifs.Length - 1)]));
        }
    }

    public IEnumerator doTheThing(string str)
    {
        running = true;
        text.text = str;
        animtor.Play("SlideDown");
        while (timer <= maxTime)
        {
            yield return null;
            timer += Time.deltaTime;
            
        }
        // animtor.Play("SlideUp");
        // running = false;
    }

    public void C4(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (running)
            {
                source.PlayOneShot(clipC4);
                StopAllCoroutines();
                animtor.Play("SlideUp");
            }
        }
    }

    
}
