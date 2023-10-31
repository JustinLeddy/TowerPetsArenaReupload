using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] GameObject friendInteractionPanel;

    // Start is called before the first frame update
    void Start()
    {
        friendInteractionPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
