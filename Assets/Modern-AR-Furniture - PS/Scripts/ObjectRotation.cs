using UnityEngine;
using UnityEngine.EventSystems;

namespace ProjektSumperk
{
    public class ObjectRotation : MonoBehaviour
    {
        private bool isRotating = false;
        private Vector2 initialPosition;
        private float rotationSpeed = 0.01f;

        private void Update()
        {
            // Check for touch input on iOS devices or mouse input
            if (Input.touchCount > 0)
            {
                // Touch input
                Touch touch = Input.GetTouch(0);

                if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    return; // Ignore touch input on UI elements

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        // Store the initial touch position
                        initialPosition = touch.position;
                        isRotating = true;
                        break;

                    case TouchPhase.Moved:
                        // Calculate the horizontal delta movement
                        float deltaMovement = touch.position.x - initialPosition.x;

                        // Rotate the object around the Y-axis based on the delta movement
                        transform.Rotate(Vector3.up, -deltaMovement * rotationSpeed, Space.World);
                        break;

                    case TouchPhase.Ended:
                        isRotating = false;
                        break;
                }
            }
            else if (Input.GetMouseButtonDown(0))
            {
                // Mouse input
                if (EventSystem.current.IsPointerOverGameObject())
                    return; // Ignore mouse input on UI elements

                initialPosition = Input.mousePosition;
                isRotating = true;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isRotating = false;
            }
            else if (isRotating && Input.GetMouseButton(0))
            {
                // Calculate the horizontal delta movement
                float deltaMovement = Input.mousePosition.x - initialPosition.x;

                // Rotate the object around the Y-axis based on the delta movement
                transform.Rotate(Vector3.up, -deltaMovement * rotationSpeed, Space.World);
            }
        }
    }
}


