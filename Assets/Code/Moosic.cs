using UnityEngine;
using UnityEngine.InputSystem;

public class Moosic : MonoBehaviour
{
    public AudioClip[] sfx;
    public AudioSource audioSource;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            audioSource.PlayOneShot(sfx[0]);
        }
    }
}
