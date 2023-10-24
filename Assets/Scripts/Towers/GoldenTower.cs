using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GoldenTower : MonoBehaviour, IEffectTrigger, IUpgradable
{

    PlayerVariables player; 
    [SerializeField] int resource_gain = 80;

    public GameObject ResourceTextPrefab;

    public Camera mainCamera;


    //call at correct phase transition - Store all GoldenTowers a player owns to do this
    public void effect(){
         //ToDo: add resource
        

         // Instantiate the text object above the tower
       /*  Vector3 screenPoint = mainCamera.WorldToScreenPoint(transform.position);

        GameObject resourceTextObject = Instantiate(ResourceTextPrefab, screenPoint, Quaternion.identity);
        Text resourceText = resourceTextObject.GetComponent<Text>();
        resourceText.text = "+" + resource_gain; // Display the amount as a positive value

        // Destroy the text object after a brief duration
        Destroy(resourceTextObject, 2f); // Change 2f to the duration you desire */
    }

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0].GetComponent<PlayerVariables>();
        player.Add_Resource_Tower(this);
        player.income += resource_gain;
        player.UpdateIncome();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     //fields for Upgrades
    [SerializeField] int cost = 100;
    [SerializeField] int income_increase = 50;
    [SerializeField] float increase_effect_factor = .8f;
    [SerializeField] float increase_range_factor = .5f;

    public int incomeUpgradeLevel = 0;
    public int effectUpgradeLevel = 0;
    public int rangeUpgradeLevel = 0;
    
    public int Upgrade1(int upgrade_val) {
        int upCost = 0;
            if (incomeUpgradeLevel < 5)
            {
                incomeUpgradeLevel++;
                resource_gain += income_increase;
                upCost += incomeUpgradeLevel * 50;
                cost += upCost;
            }
            return upCost;
    }
    public string Upgrade1Type() {
        return "amount increase";
    }
    public int NextUpgrade1Cost(){
        return (incomeUpgradeLevel+1) * 50;
    }
    public int Upgrade1Level() {
        return incomeUpgradeLevel;
    }

        ///Could make additional income times as an upgrade
    public int Upgrade2(double upgrade_val){
        return 0;
    }
    public string Upgrade2Type(){
        return "";
    }
    public int NextUpgrade2Cost(){
        return -1;
    }
    public int Upgrade2Level() {
        return -1;    
    }

        //Could add random bonus as an upgrade
    public int Upgrade3(float upgrade_val){
        return 0;
    }
    public string Upgrade3Type(){
        return "";
    }
    public int NextUpgrade3Cost(){
        return -1;
    }
    public int Upgrade3Level() {
        return -1;    
    }

    
public int getSellValue() {
    return cost;
}


}
