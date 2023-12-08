using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class LeftPanel : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Player[] playerlist = PhotonNetwork.PlayerList;
        string[] nicknames = new string[4];
        for(int i = 0; i < 4; i++) {
            if(i >= playerlist.Length) {
                nicknames[i] = "Bro" + i;
            } else {
                nicknames[i] = playerlist[i].NickName;
            }

        }
        UpdateLeftBar(nicknames, new int[] { 100, 100, 100, 100 }, 100);
    }

    // Update is called once per frame
    void Update()
    {
        //get player health values
    }

    public void UpdateLeftBar(string[] names, int[] healthVals, int maxHealth)
    {
        int numOpponents = gameObject.transform.childCount;
        for (int i = 0; i < numOpponents; i++)
        {
            if(healthVals[i] < 0) {
                healthVals[i] = 0;
            }

            gameObject.transform.GetChild(i).GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().SetText(names[i]);
            Vector3 scale = gameObject.transform.GetChild(i).GetChild(2).GetChild(1).transform.localScale;
            gameObject.transform.GetChild(i).GetChild(2).GetChild(1).transform.localScale= new Vector3((float) healthVals[i] / maxHealth, scale.y, scale.z);
            
            //DEBUG
            print("Updated Left Bar");
        }
    }
}
