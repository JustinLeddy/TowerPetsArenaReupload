using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendButton : MonoBehaviour
{
    // Start is called before the first frame update
    private GameObject interactionPanel; 
    void Start()
    {
        interactionPanel = GameObject.Find("FriendInteractionPanel");
    }

    public void onClick()
    {
        //interactionPanel.transform.position = transform.localToWorldMatrix.GetPosition();
        interactionPanel.transform.position = new Vector3(transform.position.x + 
            interactionPanel.GetComponent<RectTransform>().rect.width, 
            transform.position.y, transform.position.z);
         
        interactionPanel.SetActive(true);
    }
}
