using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public float flowSpeed, otherFlowSpeed, bottomFlowSpeed, rotateSpeed;
    private Vector2 offset, otherOffset, bottomOffset;
    public Material material, otherMaterial, bottomMaterial;
    [SerializeField] private Animation fader;
    public GameObject hourHand, minuteHand, clock;
    public AudioSource source;
    public AudioClip loop, ending;


    void Start()
    {
        source.Play();
    }
    void Update()
    {
        offset.x -= flowSpeed * Time.deltaTime;
        material.mainTextureOffset = offset;

        otherOffset.x -= otherFlowSpeed * Time.deltaTime;
        otherMaterial.mainTextureOffset = otherOffset;

        bottomOffset.x -= bottomFlowSpeed * Time.deltaTime;
        bottomMaterial.mainTextureOffset = bottomOffset;
        minuteHand.transform.RotateAround(clock.transform.position, Vector3.forward, rotateSpeed * Time.deltaTime);
        hourHand.transform.RotateAround(clock.transform.position, Vector3.forward, rotateSpeed/12 * Time.deltaTime);


    }
    public void StartGame()
    {
        fader.Play();
        source.Stop();
        source.PlayOneShot(ending);
        Invoke("goToFirstPuzzle", 3);
    }

    private void goToFirstPuzzle(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
    }
}
