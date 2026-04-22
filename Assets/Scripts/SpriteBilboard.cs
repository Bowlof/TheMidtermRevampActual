using UnityEngine;

public class SpriteBilboard : MonoBehaviour
{
    [SerializeField] bool freezeXZAxis = true; //controlls if the camera follows the XZ as well as the y or not
    private void LateUpdate()
    {
        if (freezeXZAxis)
        {
            transform.rotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f); //controlling the rotation so the object always faces camera
        }
        else
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}
