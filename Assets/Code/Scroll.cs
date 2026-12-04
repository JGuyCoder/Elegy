using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Scroll : MonoBehaviour
{
    public GameObject post, currentPost;
    public RectTransform parent;
    public bool[] likes;
    public bool[] correctLikes;
    public string[] postNames;
    public Sprite[] images;
    public bool firstTime = true;
    public int currentPostIndex;
    public static bool isWin = true;
    public AudioSource source;
    public AudioClip clipD, clipG;
    
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void D(InputAction.CallbackContext context)
    {
        
        if (context.performed)
        {source.PlayOneShot(clipD);
            //Sets final like for each post
            if (!firstTime)
            {
                likes[currentPostIndex] = currentPost.GetComponent<PostScript>().isLiked;
            }
            //Checks if every like is correct
            for (int j = 0; j < likes.Length; j++)
            {
                if (likes[j] != correctLikes[j])
                {
                    isWin = false;
                }
            }

            if (isWin)
            {
                Debug.Log("win");
                return;
            }

            //Generate random index for what to pick in the thing
            int i = Random.Range(0, 29);
            while (likes[i] == correctLikes[i])
            {
                i = Random.Range(0, 29);
            }
            currentPostIndex = i;
            
            //Make post with new stuff
            GameObject newPost = Instantiate(post, parent, false);
            newPost.GetComponent<PostScript>().instantialize(images[currentPostIndex], postNames[currentPostIndex], correctLikes[currentPostIndex]);

            //Animations
            newPost.GetComponent<Animation>().Play("SlideInto");
            if (firstTime)
            {
                firstTime = false;
            } else
            {
                currentPost.GetComponent<Animation>().Play("SlideAway");
                StartCoroutine(DestroyAfterAnimation(currentPost, currentPost.GetComponent<Animation>()));
            }
            currentPost = newPost;
        }
        
    }

    IEnumerator DestroyAfterAnimation(GameObject obj, Animation anim)
    {
        AnimationState state = anim["SlideAway"];

        yield return new WaitForSeconds(state.length);

        Destroy(obj);
    }

    public void G(InputAction.CallbackContext context)
    {
        if (context.performed)
        {source.PlayOneShot(clipG);
            Debug.Log("Ran");
            currentPost.GetComponent<PostScript>().innerHeart.SetActive(!currentPost.GetComponent<PostScript>().isLiked);
            currentPost.GetComponent<PostScript>().isLiked = !currentPost.GetComponent<PostScript>().isLiked;
        }
    }

}
