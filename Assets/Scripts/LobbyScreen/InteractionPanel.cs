using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionPanel : MonoBehaviour
{
    public void onClickExit()
    {
        this.gameObject.SetActive(false);
    }
}
