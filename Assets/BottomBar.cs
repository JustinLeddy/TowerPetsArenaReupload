using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using Photon.Pun.UtilityScripts;

public class BottomBar : MonoBehaviour
{
    [SerializeField]
    private TMPro.TextMeshProUGUI username;

    [SerializeField]
    private TMPro.TextMeshProUGUI opponent;

    [SerializeField]
    private GameObject actualPlayerHealth;

    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private GameObject actualOpponentHealth;
    // Start is called before the first frame update
    void Start()
    {
        //set username
        username.SetText(PhotonNetwork.LocalPlayer.NickName);

        //set player health to 100
        updatePlayerHealth(100);
    }

    public void updatePlayerHealth(int new_health){
        Vector3 scale = actualPlayerHealth.transform.localScale;
        actualPlayerHealth.transform.localScale = new Vector3((float) new_health / 100, scale.y, scale.z); 
    }   

}
