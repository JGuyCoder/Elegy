using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public float flowSpeed, otherFlowSpeed, bottomFlowSpeed;
    private Vector2 offset, otherOffset, bottomOffset;
    public Material material, otherMaterial, bottomMaterial;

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

    }

    public void goToFirstPuzzle(){
        SceneManager.LoadScene("WakingUp");
    }
}
