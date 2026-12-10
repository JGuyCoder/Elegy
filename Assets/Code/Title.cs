using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public float flowSpeed, otherFlowSpeed, bottomFlowSpeed;
    private Vector2 offset, otherOffset, bottomOffset;
    public Material material, otherMaterial, bottomMaterial;
    [SerializeField] private Animation fader;

    void Update()
    {
        offset.x -= flowSpeed * Time.deltaTime;
        material.mainTextureOffset = offset;

        otherOffset.x -= otherFlowSpeed * Time.deltaTime;
        otherMaterial.mainTextureOffset = otherOffset;

        bottomOffset.x -= bottomFlowSpeed * Time.deltaTime;
        bottomMaterial.mainTextureOffset = bottomOffset;

    }
    public void StartGame()
    {
        fader.Play();
        Invoke("goToFirstPuzzle", 3);
    }

    private void goToFirstPuzzle(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
    }
}
