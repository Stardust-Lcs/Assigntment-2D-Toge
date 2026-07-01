using UnityEngine;

public class InteractableDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null;
    public GameObject interactionIcon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionIcon.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            interactableInRange?.Interact();
        }
    }

   // public void OnInteract()
    //{
      //  if (Input.GetKeyDown(KeyCode.Space))
        //{
          //  interactableInRange?.Interact();
       // }
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interacable) && interacable.CanInteract())
        {
            interactableInRange = interacable;
            interactionIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interacable) && interacable == interactableInRange) 
        {
            interactableInRange = null;
            interactionIcon.SetActive(false);
        }
    }
}
