using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField] private Sprite openDoorSprite;

    [SerializeField] private BoxCollider2D boxCollider;


    private SpriteRenderer spriteRenderer;
    private bool isOpen = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OpenDoor()
    {
        isOpen = true;

        if (openDoorSprite != null)
        {
            boxCollider.isTrigger = true;
            spriteRenderer.sprite = openDoorSprite;
        }
        Debug.Log("The Door has been Opened");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isOpen && collision.CompareTag("Player"))
        {
            SceneManager.LoadScene("TitleScreen");
        }
    }
}
