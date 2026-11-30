using UnityEngine;
using MyLibrary;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float lookXLimit = 45f;

    private float rotationX;

    private void Update()
    {
        MouseLook.CursorHandle(
            playerCamera,
            transform,
            ref rotationX,
            mouseSensitivity,
            lookXLimit
        );
    }
}
