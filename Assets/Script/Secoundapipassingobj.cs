using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class Secoundapipassingobj : MonoBehaviour
{
    public InputField inputField;
    public Dropdown dropdown;

    //public void Setsecoundapl()
    //{
    //    if (inputField.text != "")
    //    {
    //        StartCoroutine(SecoundapiCall());
    //        CanvasManager.instance.SearchPanel.SetActive(false);
    //        CanvasManager.instance.SearchListPanel.SetActive(true);
    //    }
    //    else
    //    {
    //        CanvasManager.instance.ErrorDialog.SetActive(true);
    //    }
    //}

    //public  string DummyData = "";
    //public IEnumerator SecoundapiCall()
    //{
    //    print("Url-------------->>" + "https://complete-study-bible.p.rapidapi.com/search-exact/" + inputField.text + "/");
    //    using (UnityWebRequest webRequest = UnityWebRequest.Get("https://complete-study-bible.p.rapidapi.com/search-exact/"+ inputField.text+"/"))//In%20the%20beginning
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
                    
    //                //print("ss----------->>" + ss);
    //                string ss = "{" + DummyData + ":" + webRequest.downloadHandler.text + "}";
    //                Showresult bibleJonsobj = JsonUtility.FromJson<Showresult>(ss);
    //                //print("==========" + bibleJonsobj.searchList.Count);
    //                //string generaldata = "";
    //                for (int i = 0; i < bibleJonsobj.searchList.Count -1; i++)
    //                {
    //                    //generaldata += bibleJonsobj.searchList[i];
    //                    GameObject Ins = Instantiate(CanvasManager.instance.SearchListIns_obj_Prefab);
    //                    Ins.transform.SetParent(CanvasManager.instance.SearchListContent.transform);
    //                    Ins.transform.localScale = Vector3.one;
    //                    Ins.GetComponent<BegningQuoteItems>().BegningQuotes.text = bibleJonsobj.searchList[i].book__name;
    //                    Ins.GetComponent<BegningQuoteItems>().ReleventBook.text = bibleJonsobj.searchList[i].book__abbrev;
    //                    Ins.GetComponent<BegningQuoteItems>().Chapter.text = bibleJonsobj.searchList[i].chapter.ToString();
    //                }
    //                break;
    //        }
    //    }
    //}
}
