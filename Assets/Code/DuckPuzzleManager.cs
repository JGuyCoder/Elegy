using TMPro;
using UnityEngine;

public class DuckPuzzleManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI counterText;
    public int count;
    public int level;
    [SerializeField] int[] levels;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = 0;
        count = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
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
            if (count == levels[level])
            {
                // The bread number is correct
                Debug.Log("The duck(s) are happy!");
            } else if (count > levels[level])
            {
                // The ducks are overfed
                Debug.Log("You are wasting bread.");
            } else
            {
                // The ducks are underfed
                Debug.Log("The duck(s) are still hungry.");
            }

            ++level;
            count = 0;
        }
    }
}
