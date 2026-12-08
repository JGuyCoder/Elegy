using System.Collections;
using TMPro;
using UnityEngine;

public class WU_Manager : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private Transform gridBounds;
    [SerializeField] private GameObject gridFull;
    [SerializeField] private GameObject gridEmpty;
    [SerializeField] private Sprite emptySprite;
    [SerializeField] private Sprite fullSprite;
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private float maxGridSize = 13;
    [SerializeField] private float gridBorderThickness = 2;
    // [Header("Gameplay")]
    private int size;
    private int numCells;
    public int targetedCell;
    public bool[] cellsToFill;
    public bool[] filledCells;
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

    private void AnimationInDone()
    {
        ShowPuzzle(3,1);
        Invoke("EmptyCells", 0.5f);
    }

    public void Select()
    {
        FillCell(targetedCell);
        filledCells[targetedCell] = true;
    }

    public void Enter()
    {
        bool correct = true;
        for (int i = 0; i < cellsToFill.Length; i++)
        {
            if (cellsToFill[i] != filledCells[i])
                correct = false;
        }
        if (correct)
        {
            // TODO randomize next level
            Debug.Log("YOU WON THIS LEVEL");
        } else
        {
            // TODO loose screen
            Debug.Log("you lost this level");
        }
    }

    public void up()
    {
        if ((targetedCell + 1) % size != 0)
        {
            if(!filledCells[targetedCell])
            {
                EmptyCell(targetedCell);
            }
            targetedCell += 1;
            if(!filledCells[targetedCell])
            {
                SelectCell(targetedCell);
            }
        }
    }
    public void down()
    {
        if (targetedCell % size != 0)
        {
            if(!filledCells[targetedCell])
            {
                EmptyCell(targetedCell);
            }
            targetedCell -= 1;
            if(!filledCells[targetedCell])
            {
                SelectCell(targetedCell);
            }
        }
    }
    public void left()
    {
        if (targetedCell - size >= 0)
        {
            if(!filledCells[targetedCell])
            {
                EmptyCell(targetedCell);
            }
            targetedCell = targetedCell - size;
            if(!filledCells[targetedCell])
            {
                SelectCell(targetedCell);
            }
        }
    }
    public void right()
    {
        if (targetedCell + size < numCells)
        {
            if(!filledCells[targetedCell])
            {
                EmptyCell(targetedCell);
            }
            targetedCell += size;
            if(!filledCells[targetedCell])
            {
                SelectCell(targetedCell);
            }
        }
    }

    // Uses the gridBounds gameobject for size and position and populates the area 
    // with size x size grid of numFull random gridFull or gridEmpty prefabs
    private void ShowPuzzle(int m_size, int numFull)
    {
        size = m_size;
        numCells = size*size;
        Debug.Log(gridBounds.position);
        Debug.Log(gridBounds.GetComponent<SpriteRenderer>().bounds);
        Debug.Log(gridBounds.position - gridBounds.lossyScale/2);
        Transform grid;
        Vector3 borderOffset = new Vector3(gridBorderThickness, gridBorderThickness, 0);
        Vector3 bottomLeft = bounds.center - bounds.extents + borderOffset;
        float step = (bounds.extents.x-borderOffset.x)*2 / size;
        bottomLeft.x += step/2;
        bottomLeft.y += step/2;
        cellsToFill = new bool[numCells];
        filledCells = new bool[numCells];

        // Randomize the slots in full
        int slotscellsToFill = numFull;
        int filled = 0;
        while (filled < slotscellsToFill)
        {
            int index = Random.Range(0, cellsToFill.Length);
            if (!cellsToFill[index])
            {
                cellsToFill[index] = true;
                ++filled;
            }
        }

        int i = 0;
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                Vector3 deltaPos = new Vector3(x*step, y*step, 0);
                if (cellsToFill[i])
                    grid = Instantiate(gridFull, bottomLeft + deltaPos, transform.rotation, transform).transform;
                else
                    grid = Instantiate(gridEmpty, bottomLeft + deltaPos, transform.rotation, transform).transform;
                grid.localScale = Vector3.one * maxGridSize/size;
                ++i;
            }
        }
    }

    // Gives all cells the empty sprite
    private void EmptyCells()
    {
        SelectCell(0);
        targetedCell = 0;
        for (int child = 1; child < transform.childCount; child++)
        {
            EmptyCell(child);
        }
    }

    private void EmptyCell(int cell)
    {
        transform.GetChild(cell).GetComponent<SpriteRenderer>().sprite = emptySprite;
    }
    private void SelectCell(int cell)
    {
        transform.GetChild(cell).GetComponent<SpriteRenderer>().sprite = selectedSprite;
    }
    private void FillCell(int cell)
    {
        transform.GetChild(cell).GetComponent<SpriteRenderer>().sprite = fullSprite;
    }

    private void DestroyCells()
    {
        for (int child = 0; child < transform.childCount; child++)
        {
            Destroy(transform.GetChild(child));
        }
    }

    private IEnumerator unfadeStuff()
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
