using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    [SerializeField] private int playerNum;
    [SerializeField] public Camera myCamera;
    [SerializeField] public GameObject topBarText;

    private string[] nicknames;
    // Start is called before the first frame update
    public void Start()
    {
        Player[] playerlist = PhotonNetwork.PlayerList;
        nicknames = new string[4];
        for (int i = 0; i < 4; i++)
        {
            if (i >= playerlist.Length)
            {
                nicknames[i] = "Bro" + i;
            }
            else
            {
                nicknames[i] = playerlist[i].NickName;
            }
        }
    }
    public void onClick()
    {
        Camera.current.enabled = false;
        myCamera.enabled = true;
        Debug.Log("Switching camera to: " + playerNum);
        topBarText.GetComponent<TextMeshProUGUI>().text = nicknames[playerNum - 1];
    }
}
