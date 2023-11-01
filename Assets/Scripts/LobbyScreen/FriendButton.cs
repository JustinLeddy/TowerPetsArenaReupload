using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendButton : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] public GameObject interactionPanel;
    [SerializeField] public LobbyManager lobbyManager;
    void Start()
    {
        //interactionPanel = GameObject.Find("FriendInteractionPanel");
        //lobbyManager = GameObject.Find("LobbyManager").GetComponent<LobbyManager>();
    }

    public void onClick()
    {
        //interactionPanel.transform.position = transform.localToWorldMatrix.GetPosition();
        interactionPanel.transform.position = new Vector3(transform.position.x + 
            interactionPanel.GetComponent<RectTransform>().rect.width, 
            transform.position.y, transform.position.z);

        lobbyManager.currSelectedFriend = this.GetComponentInChildren<TMPro.TextMeshProUGUI>().text;

        interactionPanel.SetActive(true);
    }
}
