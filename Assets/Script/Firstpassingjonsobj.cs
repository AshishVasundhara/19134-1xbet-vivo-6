using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Firstpassingjonsobj : MonoBehaviour
{
   

    //void Start()
    //{
    //    Setfirstapl();
    //}

    //public void Setfirstapl()
    //{
    //    StartCoroutine(Firstapicall());
    //}

    //public IEnumerator Firstapicall()
    //{
    //    using (UnityWebRequest webRequest = UnityWebRequest.Get("https://complete-study-bible.p.rapidapi.com/John/1/KJV/?="))
    //    {
    //        //web
    //        webRequest.SetRequestHeader("X-RapidAPI-Key", "897ba01addmsh6a4a1f70b7ed527p185cc4jsn8fabcf7cba2a");
    //        // Request and wait for the desired page.
    //        yield return webRequest.SendWebRequest();

    //        switch (webRequest.result)
    //        {
    //            case UnityWebRequest.Result.ConnectionError:
    //            case UnityWebRequest.Result.DataProcessingError:
    //                Debug.LogError(": Error: " + webRequest.error);
    //                break;
    //            case UnityWebRequest.Result.ProtocolError:
    //                Debug.LogError(": HTTP Error: " + webRequest.error);
    //                break;
    //            case UnityWebRequest.Result.Success:
    //                Debug.Log(":\nReceived: " + webRequest.downloadHandler.text);

    //                BibleJonsobj bibleJonsobj = JsonUtility.FromJson<BibleJonsobj>(webRequest.downloadHandler.text);
    //                string generaldata = "";
    //                for (int i = 0; i < bibleJonsobj.verses.Count; i++)
    //                {
    //                    generaldata += bibleJonsobj.verses[i];
    //                }
    //                break;
    //        }
    //    }
    //}
}


