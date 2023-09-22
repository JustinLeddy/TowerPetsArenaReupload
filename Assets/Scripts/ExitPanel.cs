using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitPanel : MonoBehaviour
{
    public GameObject panel;
    // Start is called before the first frame update
    public void buttonPressed()
    {
        panel.SetActiveRecursively(false);
    }
}
