using System;
using System.Data;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class DuckPuzzleManager : MonoBehaviour
{
    [Serializable]
    public struct DuckGroup
    {
        public int bigDucks;
        public int regularDucks;
        public int smallDucks;

    }
    [Serializable]
    public struct DuckLevel
    {
        public string message;
        public bool showMessageAfterFail;
        public DuckGroup[] groups;
    }
    [SerializeField] private TextMeshProUGUI counterText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private GameObject failureMessage;
    [SerializeField] private GameObject rulesMessage;
    [SerializeField] private SpriteRenderer results;
    [SerializeField] private Sprite toLittle;
    [SerializeField] private Sprite justRight;
    [SerializeField] private Sprite toMuch;
    [SerializeField] private GameObject borderLine;
    [SerializeField] private GameObject duckHolderTemplate;
    [SerializeField] private GameObject bigDuck;
    [SerializeField] private GameObject regDuck;
    [SerializeField] private GameObject smallDuck;
    [SerializeField] private AudioSource audioPlayer;
    [SerializeField] private AudioClip winSFX;
    [SerializeField] private AudioClip looseSFX;
    private Transform duckHolder;
    public DuckLevel[] levels;
    private DuckLevel randomLevel;
    public int count;
    public int failNum;
    public int marginForFailure = 20;
    public int level;
    public int levelBread;
    public bool doneWithTutorial;
    private bool failedTutorial;
    public bool rulesScreenShowing;
    public bool failureScreenShowing;
    public int randomLevels = 8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = 0;
        failNum = 0;
        doneWithTutorial = false;
        rulesScreenShowing = false;
        failureScreenShowing = false;
        placeDucks(levels[0]);
        results.gameObject.SetActive(false);
    }

    public void ShowRules(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) {
            if (doneWithTutorial && failedTutorial)
            {
                if (!rulesScreenShowing)
                {
                    rulesScreenShowing = true;
                    rulesMessage.SetActive(true);
                    failureMessage.SetActive(false);
                } else {
                    rulesScreenShowing = failureScreenShowing = false;
                    rulesMessage.SetActive(false);
                }
            }
        }
    }

    public void IncrementCounter(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) {
            ++count;
            counterText.text = "Bread: " + count;
        }
    }
    public void DoubleIncrementCounter(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) {
            count += 2;
            counterText.text = "Bread: " + count;
        }
    }
    public void TripleIncrementCounter(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) {
            count += 3;
            counterText.text = "Bread: " + count;
        }
    }

    public void Enter(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) {
            if (rulesScreenShowing || failureScreenShowing)
            {
                failureMessage.SetActive(false);
                rulesMessage.SetActive(false);

                rulesScreenShowing = failureScreenShowing = false;
                return;
            }


            if (count == levelBread)
            {
                // The bread number is correct
                Debug.Log("The duck(s) are happy!");
                ++level;
                results.sprite = justRight;
                if (levels.Length > level) {
                    // Learning Levels
                    placeDucks(levels[level]);
                    results.gameObject.SetActive(false);
                } else
                {
                    // Random Levels

                    if(!doneWithTutorial) {
                        // First random level
                        doneWithTutorial = true;

                        if (failNum <= marginForFailure)
                            return;

                        failureMessage.SetActive(true);
                        failedTutorial = true;
                        failureScreenShowing = true;
                    }

                    if (randomLevels < 1)
                    {
                        // ===============================
                        // WIN CONDITION -> TODO Endscreen
                        // ===============================
                        Debug.Log("YOU BEAT ALL THE LEVELS!");
                        counterText.text = "YOU BEAT ALL THE LEVELS!";
                        Destroy(gameObject);
                        return;
                    }

                    // Randomize level
                    RandomizeLevel();
                    placeDucksRandom(randomLevel);
                    --randomLevels;
                }
            } else {
                // Incorrect Guess

                if (count > levelBread)
                {
                    // The ducks are overfed
                    Debug.Log("You are wasting bread.");
                    results.sprite = toMuch;
                } else
                {
                    // The ducks are underfed
                    Debug.Log("The duck(s) are still hungry.");
                    results.sprite = toLittle;
                }

                audioPlayer.PlayOneShot(looseSFX);
                ++failNum;
                results.gameObject.SetActive(true);
                if (level < levels.Length) {
                    placeDucks(levels[level]);
                    messageText.text = levels[level].message;
                } else  {
                    placeDucksRandom(randomLevel);
                }
            }
            count = 0;
        }
    }

    // HELPER FUNCTIONS
    private void ApplyPuzzleLogic(int totalDucksInGroup, int numSmall, int numBig)
    {
        // If 3+ ducks in group, each duck consumes 1 less bread
        if (totalDucksInGroup > 2)
        {
            levelBread -= totalDucksInGroup;
        }

        // If small duck with another duck, small duck eats 1 more bread (total 2)
        if (numSmall > 0 && totalDucksInGroup > 1)
        {
            levelBread += numSmall;
        }

        // If big duck with another duck, big duck eats 2 less bread (total 3)
        if (numBig > 0 && totalDucksInGroup > 1)
        {
            levelBread -= numBig * 2;
        }
    }
    private void placeDucks(DuckLevel m_level)
    {
        // Remove all old ducks before instantiating new ones
        for (int child = 0; child < transform.childCount; child++)
        {
            duckHolder = transform.GetChild(child);
            Destroy(duckHolder.gameObject);
        }

        duckHolder = Instantiate(duckHolderTemplate, transform).transform;



        // Set up next level (init variables, instantiate ducks)
        count = 0;
        counterText.text = "Bread: " + count;
        if (!m_level.showMessageAfterFail)
            messageText.text = m_level.message;
        else
            messageText.text = "";
        levelBread = 0;

        float xmax = Camera.main.orthographicSize * Camera.main.aspect; //* 2 * Camera.main.aspect;// aspectRatio;//Display.main.systemWidth;
        float ymax = Camera.main.orthographicSize;

        float xstep = 2*xmax/(m_level.groups.Length + 1);
        float borderstep = xstep/2;
        int groupNum = 0;

        foreach (var group in m_level.groups)
        {
            ++groupNum;
            
            int totalDucksInGroup = group.bigDucks+group.regularDucks+group.smallDucks;

            float xpos = -xmax + xstep*groupNum;
            float ystep = 2*ymax/(totalDucksInGroup + 1);

            // Gen Group Wall
            Vector3 linePos = new Vector3(xpos-borderstep, 0, 0);
            Instantiate(borderLine, linePos, transform.rotation, duckHolder);
            linePos = new Vector3(xpos+borderstep, 0, 0);
            Instantiate(borderLine, linePos, transform.rotation, duckHolder);

            int duckSpawnIndex = 0;
            for (int i = 0; i < group.bigDucks; i++)
            {
                // BIG DUCKS
                levelBread += 5;
                ++duckSpawnIndex;

                float ypos = -ymax + ystep*duckSpawnIndex;
                Vector3 duckPos = new Vector3(xpos, ypos, 0);
                Instantiate(bigDuck, duckPos, transform.rotation, duckHolder);
            }
            for (int i = 0; i < group.regularDucks; i++)
            {
                // REG DUCKS
                levelBread += 3;

                ++duckSpawnIndex;

                float ypos = -ymax + ystep*duckSpawnIndex;
                Vector3 duckPos = new Vector3(xpos, ypos, 0);
                Instantiate(regDuck, duckPos, transform.rotation, duckHolder);
            }
            for (int i = 0; i < group.smallDucks; i++)
            {
                // SMALL DUCKS
                levelBread += 1;

                ++duckSpawnIndex;

                float ypos = -ymax + ystep*duckSpawnIndex;
                Vector3 duckPos = new Vector3(xpos, ypos, 0);
                Instantiate(smallDuck, duckPos, transform.rotation, duckHolder);
            }

            ApplyPuzzleLogic(totalDucksInGroup, group.smallDucks, group.bigDucks);
        }
    }
    private void placeDucksRandom(DuckLevel m_level)
    {
        // Remove all old ducks before instantiating new ones
        for (int child = 0; child < transform.childCount; child++)
        {
            duckHolder = transform.GetChild(child);
            Destroy(duckHolder.gameObject);
        }

        duckHolder = Instantiate(duckHolderTemplate, transform).transform;

        // Set up next level (init variables, instantiate ducks)
        count = 0;
        counterText.text = "Bread: " + count;
        if (!m_level.showMessageAfterFail)
            messageText.text = m_level.message;
        else
            messageText.text = "";
        levelBread = 0;

        float xmax = Camera.main.orthographicSize * Camera.main.aspect;
        float ymax = Camera.main.orthographicSize;

        float xstep = 2*xmax/(m_level.groups.Length + 1);
        float borderstep = xstep/2;
        int groupNum = 0;

        foreach (var group in m_level.groups)
        {
            ++groupNum;
            
            int totalDucksInGroup = group.bigDucks+group.regularDucks+group.smallDucks;
            int bigSpawned = 0;
            int regSpawned = 0;
            int smallSpawned = 0;

            float xpos = -xmax + xstep*groupNum;
            float ystep = 2*ymax/(totalDucksInGroup + 1);

            // Gen Group Wall
            Vector3 linePos = new Vector3(xpos-borderstep, 0, 0);
            Instantiate(borderLine, linePos, transform.rotation, duckHolder);
            linePos = new Vector3(xpos+borderstep, 0, 0);
            Instantiate(borderLine, linePos, transform.rotation, duckHolder);

            int duckSpawnIndex = 0;
            while (bigSpawned+regSpawned+smallSpawned != totalDucksInGroup)
            {
                int randoSpawn = UnityEngine.Random.Range(1,4);

                switch (randoSpawn)
                {
                    case 1:
                        if (bigSpawned < group.bigDucks)
                        {
                            // BIG DUCKS
                            levelBread += 5;

                            ++bigSpawned;
                            ++duckSpawnIndex;

                            float ypos = -ymax + ystep*duckSpawnIndex;
                            Vector3 duckPos = new Vector3(xpos, ypos, 0);
                            Instantiate(bigDuck, duckPos, transform.rotation, duckHolder);
                        }
                        break;
                    case 2:
                        if (regSpawned < group.regularDucks)
                        {
                            // REG DUCKS
                            levelBread += 3;

                            ++regSpawned;
                            ++duckSpawnIndex;

                            float ypos = -ymax + ystep*duckSpawnIndex;
                            Vector3 duckPos = new Vector3(xpos, ypos, 0);
                            Instantiate(regDuck, duckPos, transform.rotation, duckHolder);
                        }
                        break;
                    case 3:
                        if (smallSpawned < group.smallDucks)
                        {
                            // SMALL DUCKS
                            levelBread += 1;

                            ++smallSpawned;
                            ++duckSpawnIndex;

                            float ypos = -ymax + ystep*duckSpawnIndex;
                            Vector3 duckPos = new Vector3(xpos, ypos, 0);
                            Instantiate(smallDuck, duckPos, transform.rotation, duckHolder);
                        }
                        break;
                }
            }

            ApplyPuzzleLogic(totalDucksInGroup, group.smallDucks, group.bigDucks);
        }
    }

    private void RandomizeLevel()
    {
        int numGroups = UnityEngine.Random.Range(1,4);
        randomLevel.groups = new DuckGroup[numGroups];

        for (int i = 0; i < numGroups; i++)
        {
            int numDucks = UnityEngine.Random.Range(1,5);
            for (int i2 = 0; i2 < numDucks; i2++)
            {
                int duck = UnityEngine.Random.Range(1,4);
                switch (duck)
                {
                    case 1:
                        randomLevel.groups[i].bigDucks += 1;
                        break;
                    case 2:
                        randomLevel.groups[i].regularDucks += 1;
                        break;
                    case 3:
                        randomLevel.groups[i].smallDucks += 1;
                        break;
                }
            }
        }
    }
}
