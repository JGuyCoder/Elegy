using System.Collections;
using TMPro;
using UnityEngine;

public class WU_Manager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] textToFadeIn;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private SpriteRenderer[] spritesToFadeIn;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(unfadeStuff());
    }

    IEnumerator unfadeStuff()
    {

        float alpha = 0;
        Color color = new Color(1,1,1,0);
        foreach (SpriteRenderer sprite in spritesToFadeIn)
        {
            sprite.color = color;
        }
        foreach (TextMeshProUGUI text in textToFadeIn)
        {
            text.alpha = alpha;
        }
        yield return new WaitForSeconds(2.5f);

        alpha = 1;
        while (alpha > 0)
        {
            alpha -= Time.deltaTime * 2;
            timeText.alpha = alpha;
            yield return new WaitForEndOfFrame();
        } 

        yield return new WaitForSeconds(1f);

        while (alpha < 1)
        {
            alpha += Time.deltaTime * 0.4f * (alpha+1);
            color.a = alpha;
            foreach (SpriteRenderer sprite in spritesToFadeIn)
            {
                sprite.color = color;
            }
            foreach (TextMeshProUGUI text in textToFadeIn)
            {
                text.alpha = alpha;
            }
            yield return new WaitForEndOfFrame();
        }
    }
}
