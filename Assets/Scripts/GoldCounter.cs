using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GoldCounter : MonoBehaviour
{
    [SerializeField]
    public PlayerVariables playerVariables;

    private void Start()
    {
        UpdateDisplay();    
    }

    public void UpdateDisplay()
    {
        TMPro.TMP_Text tMPro = GetComponent<TMPro.TMP_Text>();
        tMPro.SetText("" + playerVariables.resources);
    }
}
