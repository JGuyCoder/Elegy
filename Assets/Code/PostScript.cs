using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class PostScript : MonoBehaviour
{
    public Image picture;
    public TextMeshProUGUI postTitle;
    public bool isLiked, shouldBeLiked;
    public GameObject innerHeart;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void instantialize(Sprite pih, string poh, bool shouh)
    {
        picture.sprite = pih;
        postTitle.text = poh;
        shouldBeLiked = shouh;
    }


}
