using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleHandler : MonoBehaviour
{
    [SerializeField] private GameObject phaseText;
    bool battling = false;
    float lastPlaced;
    [SerializeField] public PlayerVariables playerVariables;
    [SerializeField] public GameObject cowTroop;
    [SerializeField] public GameObject pigTroop;
    private ArrayList remainingArmy;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        lastPlaced += Time.deltaTime;
        if (phaseText.GetComponent<TextMeshProUGUI>().text.Equals("Battle"))
        {
            battling = true;
            if (remainingArmy.Count > 0 && lastPlaced > 1)
            {
                lastPlaced = 0;
                object[] array = remainingArmy.ToArray();
                GameObject g = (GameObject)array[0];
                Debug.Log(g.gameObject.name);
                if (g.gameObject.name.Equals("Cow"))
                {
                    Debug.Log("cow spawned");
                    Instantiate(cowTroop);

                }
                else
                {
                    Debug.Log("pig spawned");
                    Instantiate(pigTroop);
                }
                remainingArmy.RemoveAt(0);
                playerVariables.playerArmy.RemoveAt(0);
                Destroy(g);
            }

        }
        else
        {
            battling = false;
            remainingArmy = (ArrayList)playerVariables.playerArmy.Clone();
        }
    }
}
