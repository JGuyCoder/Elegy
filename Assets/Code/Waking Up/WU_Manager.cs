using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    [Header("Effects")]
    [SerializeField] private Animation correctAnim;
    [SerializeField] private Animation incorrectAnim;
    [SerializeField] private Animation cutscene;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip alarm;
    [SerializeField] private AudioClip alarmBlast;
    [SerializeField] private AudioClip mechanicalClunk;
    [SerializeField] private AudioClip endClip;
    [Header("Notes")]
    [SerializeField] private AudioClip incrementSFX;
    [SerializeField] private AudioClip selectSFX;
    [SerializeField] private AudioClip enterSFX;
    [Header("Gameplay")]
    [SerializeField] private int[] levels;
    public int levelsCompleted;
    private int size;
    private int numCells;
    public int targetedCell;
    public bool[] cellsToFill;
    public bool[] filledCells;
    private bool levelTransition = true;
    [Header("Transition Objects")]
    [SerializeField] private TextMeshProUGUI[] textToFadeIn;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private SpriteRenderer[] spritesToFadeIn;
    private Bounds bounds;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bounds = gridBounds.GetComponent<SpriteRenderer>().bounds;

        audioSource.PlayOneShot(alarm, 0.1f);
        StartCoroutine(unfadeStuff());
        //AnimationInDone();
    }

    private void AnimationInDone()
    {
        audioSource.Play();
        ShowPuzzle(1,1);
    }

    public void Select()
    {
        if (levelTransition) return;
        audioSource.PlayOneShot(selectSFX, 1);
        FillCell(targetedCell);
        filledCells[targetedCell] = true;
    }

    public void Enter()
    {
        if (levelTransition) return;
        audioSource.PlayOneShot(enterSFX, 1);
        bool correct = true;
        for (int i = 0; i < cellsToFill.Length; i++)
        {
            if (cellsToFill[i] != filledCells[i])
                correct = false;
        }
        if (correct)
        {
            // TODO win animation
            Debug.Log("YOU WON THIS LEVEL");
            levelsCompleted += 1;
            DestroyCells();
            correctAnim.Play();
            audioSource.PlayOneShot(mechanicalClunk, 0.1f);
            Invoke("GenerateNewLevel", 0.5f);
        } else
        {
            // TODO loose animation
            Debug.Log("you lost this level");
            DestroyCells();
            incorrectAnim.Play();
            audioSource.PlayOneShot(alarmBlast, 0.1f);
            Invoke("GenerateNewLevel", 0.5f);
        }
    }

    public void increment()
    {
        if (levelTransition) return;
        audioSource.PlayOneShot(incrementSFX, 1);
        if (targetedCell < numCells-1)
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
        } else
        {
            if(!filledCells[targetedCell])
            {
                EmptyCell(targetedCell);
            }
            targetedCell = 0;
            if(!filledCells[targetedCell])
            {
                SelectCell(targetedCell);
            }
        }
    }

    // public void up()
    // {
    //     if ((targetedCell + 1) % size != 0)
    //     {
    //         if(!filledCells[targetedCell])
    //         {
    //             EmptyCell(targetedCell);
    //         }
    //         targetedCell += 1;
    //         if(!filledCells[targetedCell])
    //         {
    //             SelectCell(targetedCell);
    //         }
    //     }
    // }
    // public void down()
    // {
    //     if (targetedCell % size != 0)
    //     {
    //         if(!filledCells[targetedCell])
    //         {
    //             EmptyCell(targetedCell);
    //         }
    //         targetedCell -= 1;
    //         if(!filledCells[targetedCell])
    //         {
    //             SelectCell(targetedCell);
    //         }
    //     }
    // }
    // public void left()
    // {
    //     if (targetedCell - size >= 0)
    //     {
    //         if(!filledCells[targetedCell])
    //         {
    //             EmptyCell(targetedCell);
    //         }
    //         targetedCell = targetedCell - size;
    //         if(!filledCells[targetedCell])
    //         {
    //             SelectCell(targetedCell);
    //         }
    //     }
    // }
    // public void right()
    // {
    //     if (targetedCell + size < numCells)
    //     {
    //         if(!filledCells[targetedCell])
    //         {
    //             EmptyCell(targetedCell);
    //         }
    //         targetedCell += size;
    //         if(!filledCells[targetedCell])
    //         {
    //             SelectCell(targetedCell);
    //         }
    //     }
    // }

    private void GenerateNewLevel()
    {
        levelTransition = true;
        if (levelsCompleted < levels[0])
        {
            ShowPuzzle(1, 1);
        } else if (levelsCompleted < levels[1])
        {
            ShowPuzzle(2, 1);
        } else if (levelsCompleted < levels[2])
        {
            ShowPuzzle(2,2);
        } else if (levelsCompleted < levels[3])
        {
            ShowPuzzle(3,2);
        } else if (levelsCompleted < levels[4])
        {
            ShowPuzzle(3,4);
        } else if (levelsCompleted < levels[5])
        {
            ShowPuzzle(3,5);
        } else if (levelsCompleted < levels[6])
        {
            ShowPuzzle(4,7);
        } else
        {
            Debug.Log("YOU WON THE ENTIRE PUZZLE");
            StartCoroutine(EndCycle());
        }
    }

    // Uses the gridBounds gameobject for size and position and populates the area 
    // with size x size grid of numFull random gridFull or gridEmpty prefabs
    private void ShowPuzzle(int m_size, int numFull)
    {
        size = m_size;
        numCells = size*size;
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
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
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
        
        StartCoroutine(BlinkCells());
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

    private IEnumerator EndCycle()
    {
        cutscene.Play();
        audioSource.loop = false;
        while (audioSource.isPlaying) {
            yield return new WaitForEndOfFrame();
        }
        audioSource.clip = endClip;
        audioSource.Play();
        while (audioSource.isPlaying) {
            yield return new WaitForEndOfFrame();
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    private IEnumerator BlinkCells()
    {
        int numChildren = transform.childCount;
        for (int child = 0; child < numChildren; child++)
        {
            EmptyCell(child);
        }
        yield return new WaitForSeconds(0.2f);
        for (int child = 0; child < numChildren; child++)
        {
            if (cellsToFill[child])
                FillCell(child);
        }
        yield return new WaitForSeconds(0.5f);
        for (int child = 0; child < numChildren; child++)
        {
            EmptyCell(child);
        }
        yield return new WaitForSeconds(0.5f);
        for (int child = 0; child < numChildren; child++)
        {
            if (cellsToFill[child])
                FillCell(child);
        }
        yield return new WaitForSeconds(0.5f);
        for (int child = 0; child < numChildren; child++)
        {
            EmptyCell(child);
        }
        yield return new WaitForSeconds(0.5f);
        SelectCell(0);
        targetedCell = 0;
        levelTransition = false;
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
            Destroy(transform.GetChild(child).gameObject);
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
