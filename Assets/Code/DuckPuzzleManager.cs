using System;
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
        public DuckGroup[] groups;
    }
    [SerializeField] TextMeshProUGUI counterText;
    [SerializeField] SpriteRenderer results;
    [SerializeField] Sprite toLittle;
    [SerializeField] Sprite justRight;
    [SerializeField] Sprite toMuch;
    [SerializeField] GameObject borderLine;
    [SerializeField] GameObject duckHolderTemplate;
    [SerializeField] GameObject bigDuck;
    [SerializeField] GameObject regDuck;
    [SerializeField] GameObject smallDuck;
    public DuckLevel[] levels;
    public int count;
    public int level;
    public int levelBread;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = 0;
        placeDucks(levels[0]);
        results.gameObject.SetActive(false);
    }

    public void IncrementCounter(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) {
            ++count;
            counterText.text = "Bread: " + count;
        }
    }

    public void Enter(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.performed) {
            if (count == levelBread)
            {
                // The bread number is correct
                Debug.Log("The duck(s) are happy!");
                ++level;
                results.sprite = justRight;
                if (levels.Length > level) {
                    placeDucks(levels[level]);
                    results.gameObject.SetActive(false);
                } else
                {
                    // ===============================
                    // WIN CONDITION -> TODO Endscreen
                    // ===============================
                    Debug.Log("YOU BEAT ALL THE LEVELS!");
                    counterText.text = "YOU BEAT ALL THE LEVELS!";
                    Destroy(gameObject);
                }
            } else if (count > levelBread)
            {
                // The ducks are overfed
                Debug.Log("You are wasting bread.");
                results.sprite = toMuch;
                results.gameObject.SetActive(true);
                placeDucks(levels[level]);
            } else
            {
                // The ducks are underfed
                Debug.Log("The duck(s) are still hungry.");
                results.sprite = toLittle;
                results.gameObject.SetActive(true);
                placeDucks(levels[level]);
            }

            count = 0;
        }
    }

    // HELPER FUNCTIONS

    private void placeDucks(DuckLevel m_level)
    {
        // Remove all old ducks before instantiating new ones
        Transform duckholder = transform.GetChild(0);
        Destroy(duckholder.gameObject);

        duckholder = Instantiate(duckHolderTemplate, transform).transform;



        // Set up next level (init variables, instantiate ducks)
        count = 0;
        counterText.text = "Bread: " + count;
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
            int bigSpawned = 0;
            int regSpawned = 0;
            int smallSpawned = 0;

            float xpos = -xmax + xstep*groupNum;
            float ystep = 2*ymax/(totalDucksInGroup + 1);

            // Gen Group Wall
            Vector3 linePos = new Vector3(xpos-borderstep, 0, 0);
            Instantiate(borderLine, linePos, transform.rotation, duckholder);
            linePos = new Vector3(xpos+borderstep, 0, 0);
            Instantiate(borderLine, linePos, transform.rotation, duckholder);


            //Debug.Log("Big: " + group.bigDucks + " Reg: " + group.regularDucks + " Little: " + group.smallDucks);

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
                            Instantiate(bigDuck, duckPos, transform.rotation, duckholder);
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
                            Instantiate(regDuck, duckPos, transform.rotation, duckholder);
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
                            Instantiate(smallDuck, duckPos, transform.rotation, duckholder);
                        }
                        break;
                }
            }

            // If 3+ ducks in group, each duck consumes 1 more bread
            if (totalDucksInGroup > 2)
            {
                levelBread += totalDucksInGroup;
            }

            // If small duck with another duck, small duck eats 1 more bread (total 2)
            if (group.smallDucks > 0 && totalDucksInGroup > 1)
            {
                levelBread += group.smallDucks;
            }

            // If big duck with another duck, big duck eats 2 less bread (total 3)
            if (group.bigDucks > 0 && totalDucksInGroup > 1)
            {
                levelBread -= group.bigDucks * 2;
            }
        }
    }

    private int CalculateBreads(int level)
    {
        return 0;
    }
}
