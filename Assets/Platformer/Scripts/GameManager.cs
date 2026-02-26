using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{

    public Camera mainCamera;
    public float cameraSpeed = 10f;
    public Transform debugSphere;
    public int coinCount = 0;
    public TextMeshProUGUI coinDisplay;
    public int playerPoints = 0;
    public TextMeshProUGUI pointDisplay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        //Grab input info to move camera
        float cameraDirection = 0f;
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            cameraDirection -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            cameraDirection += 1f;
        }

        //Use direction information to move camera left and right using arrow keys
        if(cameraDirection != 0){
            mainCamera.transform.position = new Vector3(mainCamera.transform.position.x + (cameraDirection*Time.deltaTime*cameraSpeed),
                                                        mainCamera.transform.position.y,
                                                        mainCamera.transform.position.z);
        }
        



        //Cast Ray from camera into scene
        Vector3 mousePosition = Mouse.current.position.value;
        Ray screenRay = mainCamera.ScreenPointToRay(mousePosition);
        if(Physics.Raycast(screenRay, out RaycastHit screenHitInfo))
        {
            //Debug.DrawLine(screenRay.origin, screenHitInfo.point, Color.blueViolet);
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                //display sphere where mouse has clicked
                debugSphere.position = screenHitInfo.point;

                //Grab collider information and take appropriate action
                if (screenHitInfo.collider.CompareTag("Brick"))
                {
                    Debug.Log("Brick hit");
                    Destroy(screenHitInfo.collider.gameObject);
                }
                if (screenHitInfo.collider.CompareTag("Question Box"))
                {
                    Debug.Log("Question hit");
                    coinCount++;
                    coinDisplay.SetText($"x{coinCount}");
                }
            }
        }
    }

    public void CharacterCollision(GameObject _object)
    {
        //Grab collider information and take appropriate action
                if (_object.CompareTag("Brick"))
                {
                    Debug.Log("Brick hit");
                    playerPoints += 100;
                    pointDisplay.SetText($"Mario\n{playerPoints}");
                    Destroy(_object);
                }
                if (_object.CompareTag("Question Box"))
                {
                    Debug.Log("Question hit");
                    coinCount++;
                    playerPoints += 100;
                    coinDisplay.SetText($"x{coinCount}");
                    pointDisplay.SetText($"Mario\n{playerPoints}");
                }
                if (_object.CompareTag("Chest"))
                {
                    Debug.Log("Big WIN!");
                    Destroy(_object);
                }
                if (_object.CompareTag("Lava"))
                {
                    Debug.Log("Lava Bad, life lost");
                }
    }
}
