using UnityEngine;
[System.Serializable]
public class document
{
    public string Username;
    public string Password;
    public string[] Friends;
    public string[] Blocked;
}
[System.Serializable]
public class DBUser
{
    public document document;
    public static DBUser CreateFromJSON(string jsonString)
    {
        return JsonUtility.FromJson<DBUser>(jsonString);
    }
}