using System.Collections;
using UnityEditor;
using UnityEngine;

public class Scroll : MonoBehaviour
{
    public GameObject post, currentPost;
    public Vector3 startPosition;
    void Start()
    {
        Enter();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Enter()
    {
            GameObject newPost = Instantiate(post, startPosition, Quaternion.identity);
            newPost.GetComponent<Animation>().Play("SlideInto");
            currentPost.GetComponent<Animation>().Play("SlideAway");
            StartCoroutine(DestroyAfterAnimation(currentPost, currentPost.GetComponent<Animation>()));
            currentPost = newPost;
    }

    IEnumerator DestroyAfterAnimation(GameObject obj, Animation anim)
    {
        yield return new WaitForSeconds(anim.clip.length);
        Destroy(obj);
    }
}
