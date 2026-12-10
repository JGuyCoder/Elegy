using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public float flowSpeed, otherFlowSpeed, bottomFlowSpeed, rotateSpeed;
    private Vector2 offset, otherOffset, bottomOffset;
    public Material material, otherMaterial, bottomMaterial;
    public GameObject hourHand, minuteHand, clock;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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

    public void goToFirstPuzzle(){
        SceneManager.LoadScene("WakingUp");
    }
}
