using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class FriendsList : MonoBehaviour
{
    public void Start()
    {
        GameObject template = transform.GetChild(0).gameObject;
        GameObject g;

        for (int i = 0; i < 5; i++)
        {
            g = Instantiate(template, transform);
            //g.transform.GetChild(1).GetComponent<Text>().text = "hi";
        }

        Destroy(template);
    }
}