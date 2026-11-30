using UnityEngine;

namespace MyLibrary
{
    /// <summary>
    /// Stateless mouse-look helper. The calling MonoBehaviour owns configuration and state.
    /// </summary>
    public static class MouseLook
    {
        public static void CursorHandle(
            Transform playerCamera,
            Transform playerBody,
            ref float rotationX,
            float mouseSensitivity,
            float lookXLimit)
        {
            if (playerCamera == null || playerBody == null)
            {
                Debug.LogWarning("MouseLook: camera or player body is not assigned.");
                return;
            }

            rotationX += -Input.GetAxis("Mouse Y") * mouseSensitivity;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

            playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

            float rotationY = Input.GetAxis("Mouse X") * mouseSensitivity;
            playerBody.Rotate(0f, rotationY, 0f);
        }
    }
}
