using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class QuotesOfTheDayData : MonoBehaviour
{
    public Text tx;
    public string DummyData = "";

    private void OnEnable()
    {
        //StartCoroutine(GetBibleData());
    }

    private void Start()
    {
        StartCoroutine(GetBibleData());
    }

    public IEnumerator GetBibleData()
    {
        CanvasManager.instance.Loader.SetActive(true);
        using (UnityWebRequest webRequest = UnityWebRequest.Get("https://bible-search.p.rapidapi.com/random-verse"))////https://complete-study-bible.p.rapidapi.com/daily-passage/
        {
            //web
            webRequest.SetRequestHeader("X-RapidAPI-Key", "897ba01addmsh6a4a1f70b7ed527p185cc4jsn8fabcf7cba2a");
            //webRequest.SetRequestHeader("X-RapidAPI-Host", "complete-study-bible.p.rapidapi.com");
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    Debug.Log(":\nReceived: " + webRequest.downloadHandler.text);
                    CanvasManager.instance.Loader.SetActive(false);

                    string ss = "{" + DummyData + ":" + webRequest.downloadHandler.text + "}";
                    MainPageBibleJsonObject mainPageBibleJsonObject = JsonUtility.FromJson<MainPageBibleJsonObject>(ss);

                    if(mainPageBibleJsonObject.quotesList.Count > 0)
                    {
                        tx.text = mainPageBibleJsonObject.quotesList[0].text;
                    }
                    break;

            }

        }
    }
}
