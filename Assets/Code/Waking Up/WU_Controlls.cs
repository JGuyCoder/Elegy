using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class WU_Controlls : MonoBehaviour
{
    private PlayerInput playerInput;
    private WU_Manager manager;
    [SerializeField] private TextMeshProUGUI selectText;
    [SerializeField] private TextMeshProUGUI enterText;
    [SerializeField] private string increment;
    [SerializeField] private string up;
    [SerializeField] private string down;
    [SerializeField] private string left;
    [SerializeField] private string right;
    [SerializeField] private string selectKey;
    [SerializeField] private string enterKey;
    [SerializeField] private string[] viableKeys;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        manager = GetComponent<WU_Manager>();
        //selectKey = RandomKey();
        //enterKey = RandomKey();
        //enterText.text = enterKey;
        //selectText.text = selectKey;
    }

    private void OnEnable()
    {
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
                manager.Enter();
                //enterKey = RandomKey();
                //enterText.text = enterKey;
            }
            else if (name.Equals(selectKey))
            {
                manager.Select();
                //selectKey = RandomKey();
                //selectText.text = selectKey;
            }
            else if (name.Equals(increment))
            {
                manager.increment();
            }
            
            // else if (name.Equals(up))
            // {
            //     manager.up();
            // }
            // else if (name.Equals(down))
            // {
            //     manager.down();
            // }
            // else if (name.Equals(left))
            // {
            //     manager.left();
            // }
            // else if (name.Equals(right))
            // {
            //     manager.right();
            // }
        }

    }

    // Randomize increment key from viable keys
    // private string RandomKey()
    // {
    //     string newKey = enterKey;
    //     while (newKey == enterKey || newKey == selectKey) {
    //        newKey = viableKeys[Random.Range(0,viableKeys.Length - 1)];
    //     }
    //     return newKey;
    // }
}
