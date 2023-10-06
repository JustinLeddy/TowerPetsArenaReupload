using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SupportTower : MonoBehaviour
{

    private int level = 1;
    private List<ISupportable> support_list = new List<ISupportable>();

    private void OnTriggerEnter(Collider other) {
        if(other.CompareTag("Tower")) {
            print("TowerFound");
            try {
                ISupportable tower = other.gameObject.GetComponent<ISupportable>();
                print(tower);
                tower.ReceiveSupport(level);
                support_list.Add(tower);
            } catch {
                print("missing support");
            }
        }
    }

    private void OnTriggerExit(Collider other) {
        if(other.CompareTag("Tower")) {
            ISupportable tower = other.gameObject.GetComponent<ISupportable>();
            tower.LoseSupport();
            support_list.Remove(tower);
        }
    }


    public void RemoveSupport() {
        foreach (ISupportable tower in support_list) {
            tower.LoseSupport();
            support_list.Remove(tower);
        }
    }
/**
    private void OnDestroy() {
        foreach (ISupportable tower in support_list) {
            tower.LoseSupport();
            support_list.Remove(tower);
        }
    }
*/
}
