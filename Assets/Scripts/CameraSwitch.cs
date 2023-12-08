using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    [SerializeField] private int playerNum;
    [SerializeField] public Camera myCamera;
    // Start is called before the first frame update
    public void onClick()
    {
        Camera.current.enabled = false;
        myCamera.enabled = true;
    }
}
