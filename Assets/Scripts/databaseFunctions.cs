using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
public class databaseFunctions : MonoBehaviour
{

    private string API_KEY = "5K0zRX7RoKrWr0P7UtsSANqrhMbzWG1zN07atgn4nNBVQjkd8wYc8K5PtZnQIRuj";

    public IEnumerator getUser(string username, System.Action<UnityWebRequest> callback)
    {
        using (UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/findOne", "POST"))
        {
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("api-key", API_KEY);
            string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\" }" + "} ";
            byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
            //Debug.Log(body);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            yield return request.SendWebRequest();
            callback(request);
            /* if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.Log(request.error);
            }
            else
            {
                
                Debug.Log(request.downloadHandler.text);
            } */
        }
    }
    public void testGetUser()
    {
        StartCoroutine(getUser("gamer1", (UnityWebRequest req) =>
    {
        if (req.isNetworkError || req.isHttpError)
        {
            Debug.Log($"{req.error}: {req.downloadHandler.text}");
        }
        else
        {
            Debug.Log(req.downloadHandler.text);
        }
    }));
    }
    public IEnumerator createUser(string username, string password, System.Action<UnityWebRequest> callback)
    {
        byte[] data = System.Text.Encoding.ASCII.GetBytes(password);
        string hash = new System.Security.Cryptography.SHA256Managed().ComputeHash(data).ToHexString();
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/insertOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"document\": {" + "\"Username\": \"" + username + "\",\"Password\": \"" + hash + "\",\"Friends\": [],\"Blocked\": []}" + "} ";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();
        callback(request);
    }

    public void testCreateUser()
    {
        StartCoroutine(createUser("gamer1", "pass1", (UnityWebRequest req) =>
    {
        if (req.isNetworkError || req.isHttpError)
        {
            Debug.Log($"{req.error}: {req.downloadHandler.text}");
        }
        else
        {
            Debug.Log(req.downloadHandler.text);
        }
    }));
    }
    public IEnumerator deleteUser(string username, System.Action<UnityWebRequest> callback)
    {
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/deleteOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\"}" + "} ";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();
        callback(request);
    }

    public void testDeleteUser()
    {
        StartCoroutine(deleteUser("gamer1", (UnityWebRequest req) =>
    {
        if (req.isNetworkError || req.isHttpError)
        {
            Debug.Log($"{req.error}: {req.downloadHandler.text}");
        }
        else
        {
            Debug.Log(req.downloadHandler.text);
        }
    }));
    }
    public IEnumerator addFriend(string username, string friendName)
    {
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/updateOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string updateDocument = "{ \"$push\": { \"Friends\": \"" + friendName + "\"} }";
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\" }," + "\"update\": " + updateDocument + " }";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(request.error);
        }
        else
        {
            Debug.Log(request.downloadHandler.text);
        }
    }
    public void testAddFriend()
    {
        StartCoroutine(addFriend("gamer1", "gamer2"));
    }
    public IEnumerator addBlockedUser(string username, string blockedName)
    {
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/updateOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string updateDocument = "{ \"$push\": { \"Blocked\": \"" + blockedName + "\"} }";
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\" }," + "\"update\": " + updateDocument + " }";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(request.error);
        }
        else
        {
            Debug.Log(request.downloadHandler.text);
        }
    }
    public void testAddBlockedUser()
    {
        StartCoroutine(addBlockedUser("gamer1", "gamer2"));
    }
    public IEnumerator removeFriend(string username, string friendName)
    {
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/updateOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string updateDocument = "{ \"$pull\": { \"Friends\": \"" + friendName + "\"} }";
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\" }," + "\"update\": " + updateDocument + " }";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(request.error);
        }
        else
        {
            Debug.Log(request.downloadHandler.text);
        }
    }
    public void testRemoveFriend()
    {
        StartCoroutine(removeFriend("gamer1", "gamer2"));
    }
    public IEnumerator removeBlockedUser(string username, string blockedName)
    {
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/updateOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string updateDocument = "{ \"$pull\": { \"Blocked\": \"" + blockedName + "\"} }";
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\" }," + "\"update\": " + updateDocument + " }";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(request.error);
        }
        else
        {
            Debug.Log(request.downloadHandler.text);
        }
    }
    public void testRemoveBlockedUser()
    {
        StartCoroutine(removeBlockedUser("gamer1", "gamer2"));
    }
    public IEnumerator changePassword(string username, string newPass)
    {
        byte[] data = System.Text.Encoding.ASCII.GetBytes(newPass);
        string hash = new System.Security.Cryptography.SHA256Managed().ComputeHash(data).ToHexString();
        UnityWebRequest request = new UnityWebRequest("https://us-east-2.aws.data.mongodb-api.com/app/data-zznfg/endpoint/data/v1/action/updateOne", "POST");
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("api-key", API_KEY);
        string updateDocument = "{ \"$set\": { \"Password\": \"" + hash + "\"} }";
        string body = " {\"dataSource\": \"Cluster0\"," + "\"database\": \"tpa\"," + "\"collection\": \"Accounts\"," + "\"filter\": {" + "\"Username\": \"" + username + "\" }," + "\"update\": " + updateDocument + " }";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
        Debug.Log(body);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(request.error);
        }
        else
        {
            Debug.Log(request.downloadHandler.text);
        }
    }
    public void testChangePassword()
    {
        StartCoroutine(changePassword("gamer1", "newPass"));
    }
}

