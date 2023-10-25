using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
public class databaseFunctions : MonoBehaviour
{
    private string API_KEY = "5K0zRX7RoKrWr0P7UtsSANqrhMbzWG1zN07atgn4nNBVQjkd8wYc8K5PtZnQIRuj";
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void testGetUser()
    {
        StartCoroutine(getUser("gamer1"));
    }
    public IEnumerator getUser(string username)
    {
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/findOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\" }" + "} ";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        //Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.isNetworkError || request.isHttpError)
        {
            Debug.Log(request.error);
        }
        else
        {
            Debug.Log(request.downloadHandler.text);
        }
    }
}

