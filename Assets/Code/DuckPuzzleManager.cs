using System;
using TMPro;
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
        public DuckGroup[] level;
    }
    [SerializeField] TextMeshProUGUI counterText;
    [SerializeField] SpriteRenderer results;
    [SerializeField] Sprite toLittle;
    [SerializeField] Sprite justRight;
    [SerializeField] Sprite toMuch;
    public DuckLevel[] levels;
    public int count;
    public int level;
    public int levelBread;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = 0;
        count = 0;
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
                results.gameObject.SetActive(true);
            } else if (count > levelBread)
            {
                // The ducks are overfed
                Debug.Log("You are wasting bread.");
                results.sprite = toMuch;
                results.gameObject.SetActive(true);
            } else
            {
                // The ducks are underfed
                Debug.Log("The duck(s) are still hungry.");
                results.sprite = toLittle;
                results.gameObject.SetActive(true);
            }

            count = 0;
        }
    }

    // HELPER FUNCTIONS

    private int CalculateBreads(int level)
    {
        return 0;
    }
}
