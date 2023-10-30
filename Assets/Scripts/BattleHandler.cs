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
    [SerializeField] public GameObject elephantTroop;
    private ArrayList remainingArmy;

    private Dictionary<string, GameObject> troopTypes;
    // Start is called before the first frame update
    void Start()
    {
        troopTypes = new Dictionary<string, GameObject> { { "Cow", cowTroop }, { "Pig", pigTroop }, { "Elephant", elephantTroop } };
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
                GameObject toMake;
                troopTypes.TryGetValue(g.gameObject.name, out toMake);
                Instantiate(toMake);
                if (g.gameObject.name.Equals("Cow"))
                {
                    Debug.Log("cow spawned");
                    Instantiate(cowTroop);

                }
                else if (g.gameObject.name.Equals("Elephant"))
                {
                    Instantiate(elephantTroop);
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
