using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Scanning : MonoBehaviour
{

    // speed for the player to follow the mouse
    [SerializeField] float followSpeed = 1.0f;
    Vector2 followPosition;
    InputAction mouseClick;
    public TextUpdate textScript;
    public Transform targetPosition;
  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mouseClick = InputSystem.actions.FindAction("MouseClick");
        
    }

    // Update is called once per frame
    void Update()
    {
        FollowMouse();
        
        if (mouseClick.WasPressedThisFrame())
        {
            Vector3 forward = new Vector3(0, 0, 1);
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()), forward);
            Debug.Log("Clicked");

            if (hit.collider != null)
            {
                textScript.UpdateText(hit.collider.tag);                 
                Debug.Log("Target Position: " + hit.collider.gameObject.transform.position);
            }
        }


    }


    private void FixedUpdate()
    {



    }

    private void FollowMouse()
    {
         followPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        transform.position = followPosition;
    }
}

