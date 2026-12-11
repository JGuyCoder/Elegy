using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Scroll : MonoBehaviour
{
    public GameObject post, currentPost;
    public RectTransform parent;
    public bool[] likes;
    public bool[] correctLikes;
    public bool[] firstOpened;
    public string[] postNames;
    public Sprite[] images;
    public bool firstTime = true;
    public int currentPostIndex;
    public static bool isWin = true;
    public AudioSource source;
    public AudioClip clipD, clipG;
    public Animation cutscene;
    
    void Start()
    {
        ah();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void D(InputAction.CallbackContext context)
    {
        isWin = true;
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
                // cutscene.Play();
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                return;
            }

            //Generate random index for what to pick in the thing
            int i = Random.Range(0, 19);
            if (!firstOpened[i])
            {
                while (likes[i] == correctLikes[i])
                {
                    if (firstOpened[i])
                    {
                        break;
                    }
                    i = Random.Range(0, 19);
                }
            }
            
            currentPostIndex = i;
            firstOpened[currentPostIndex] = false;
            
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

    public void ah()
    {
        isWin = true;
        source.PlayOneShot(clipD);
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
            // cutscene.Play();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            return;
        }

        //Generate random index for what to pick in the thing
        int i = Random.Range(0, 19);
        if (!firstOpened[i])
        {
            while (likes[i] == correctLikes[i])
            {
                if (firstOpened[i])
                {
                    break;
                }
                i = Random.Range(0, 19);
            }
        }
        
        currentPostIndex = i;
        firstOpened[currentPostIndex] = false;
        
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
