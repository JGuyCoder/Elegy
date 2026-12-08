using System.Collections;
using TMPro;
using UnityEngine;

public class WU_Manager : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private Transform gridBounds;
    [SerializeField] private GameObject gridFull;
    [SerializeField] private GameObject gridEmpty;
    [SerializeField] private float maxGridSize = 13;
    [SerializeField] private float gridBorderThickness = 2;
    private bool[] toFill;
    [Header("Transition Objects")]
    [SerializeField] private TextMeshProUGUI[] textToFadeIn;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private SpriteRenderer[] spritesToFadeIn;
    private Bounds bounds;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bounds = gridBounds.GetComponent<SpriteRenderer>().bounds;

        //StartCoroutine(unfadeStuff());
        AnimationInDone();
    }

    void AnimationInDone()
    {
        ShowPuzzle(4,5);
    }

    // Uses the gridBounds gameobject for size and position and populates the area 
    // with size x size grid of numFull random gridFull or gridEmpty prefabs
    void ShowPuzzle(int size, int numFull)
    {
        Debug.Log(gridBounds.position);
        Debug.Log(gridBounds.GetComponent<SpriteRenderer>().bounds);
        Debug.Log(gridBounds.position - gridBounds.lossyScale/2);
        Transform grid;
        Vector3 borderOffset = new Vector3(gridBorderThickness, gridBorderThickness, 0);
        Vector3 bottomLeft = bounds.center - bounds.extents + borderOffset;
        float step = (bounds.extents.x-borderOffset.x)*2 / size;
        bottomLeft.x += step/2;
        bottomLeft.y += step/2;
        toFill = new bool[size * size];

        // Randomize the slots in full
        int slotsToFill = numFull;
        int filled = 0;
        while (filled < slotsToFill)
        {
            int index = Random.Range(0, toFill.Length);
            if (!toFill[index])
            {
                toFill[index] = true;
                ++filled;
            }
        }

        int i = 0;
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                Vector3 deltaPos = new Vector3(x*step, y*step, 0);
                if (toFill[i])
                    grid = Instantiate(gridFull, bottomLeft + deltaPos, transform.rotation, transform).transform;
                else
                    grid = Instantiate(gridEmpty, bottomLeft + deltaPos, transform.rotation, transform).transform;
                grid.localScale = Vector3.one * maxGridSize/size;
                ++i;
            }
        }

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
        AnimationInDone();
    }
}
