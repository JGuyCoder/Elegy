using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DuckControls : MonoBehaviour
{
    public PlayerInput playerInput;
    public DuckPuzzleManager duckPuzzleManager;
    [SerializeField] private TextMeshProUGUI incrementText;
    [SerializeField] private string enterKey;
    [SerializeField] private string showRules;
    [SerializeField] private string[] viableIncrementKeys;
    [SerializeField] private string[] keyboardMapping;
    [SerializeField] private string incrementKey;

    private void Awake()
    {
        RandomizeKey();
    }

    private void OnEnable()
    {
        playerInput = GetComponent<PlayerInput>();
        duckPuzzleManager = GetComponent<DuckPuzzleManager>();
        playerInput.ActivateInput();
        playerInput.onActionTriggered += InputTriggered;
    }

    private void OnDisable()
    {
        playerInput.onActionTriggered -= InputTriggered;
    }


    // This function handles recieves all inputs, filters them down to useful ones, then compares them to the keys.
    private void InputTriggered(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && ctx.action.type == InputActionType.Button && ctx.action.actionMap.name == "Player")
        {
            string name = ctx.action.name;

            if (name.Equals(enterKey))
            {
                duckPuzzleManager.Enter();
            }
            else if (name.Equals(showRules))
            {
                duckPuzzleManager.ShowRules();
            }
            else if (name.Equals(incrementKey))
            {
                duckPuzzleManager.IncrementCounter();
                RandomizeKey();
            }
        }

    }

    // Randomize increment key from viable keys
    private void RandomizeKey()
    {
        int keyInt = Random.Range(0,viableIncrementKeys.Length-2);
        incrementKey = viableIncrementKeys[keyInt];
        incrementText.text = "[" + keyboardMapping[keyInt] + "]";
    }
}
