using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{
    public GameObject QuotesPanel;
    public GameObject SearchPanel;
    public GameObject SearchListPanel;
    public GameObject BookDetailsPanel;
    public GameObject ErrorDialog;
    public GameObject ExitDialog;
    public GameObject SearchListContent;
    public GameObject SearchListIns_obj_Prefab;
    public InputField inputField;
    public Dropdown dropdown;

    public Text ErrorText;
    public Text RelevantText;
    public Text ChapterText;
    public Text VerseText;
    public Text KjvText;
    public GameObject Loader;

    public static CanvasManager instance;

    private void Awake()
    {
        instance = this;
    }

    public void QuotesCloseBtn()
    {
        QuotesPanel.SetActive(false);
        SearchPanel.SetActive(true);
    }

    public void ExitYesBtnClk()
    {
        Application.Quit();
    }

    public void SetLastPnlData(string relv, string chap, string verse, string kjv)
    {
        RelevantText.text = "Relevant Book : " + relv;
        ChapterText.text = "Chapter : " + chap;
        VerseText.text = "Verse : " + verse;
        KjvText.text = "Kjv : " + kjv;
        BookDetailsPanel.SetActive(true);
    }

    public void SearchListBackBtn()
    {
        SearchListPanel.SetActive(false);
        SearchPanel.SetActive(true);
        DestroyData();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (BookDetailsPanel.activeSelf)
            {
                BookDetailsPanel.SetActive(false);
            }
            else if (SearchListPanel.activeSelf)
            {
                SearchListBackBtn();
            }
            else if (SearchPanel.activeSelf)
            {
                ExitDialog.SetActive(true);
            }
        }
    }

    public void OpenErrorDialog(string txt)
    {
        ErrorText.text = txt;
        ErrorDialog.SetActive(true);
    }

    public void Setsecoundapl()
    {
        if (inputField.text != "")
        {
            StartCoroutine(SecoundapiCall());//dropdown.options[dropdown.value].text
            SearchPanel.SetActive(false);
            SearchListPanel.SetActive(true);
        }
        else
        {
            //ErrorDialog.SetActive(true);
            OpenErrorDialog("Please enter search verse.");
        }
    }

    public void DestroyData()
    {
        for (int j = 0; j < SearchListContent.transform.childCount; j++)
        {
            Destroy(SearchListContent.transform.GetChild(j).gameObject);
        }
    }


    public string SearchDummyData = "";
    public IEnumerator SecoundapiCall()
    {
        Loader.SetActive(true);

        print("Url-------------->>" + "https://iq-bible.p.rapidapi.com/GetSearch?query=" + inputField.text + "&versionId=kjv");
        using (UnityWebRequest webRequest = UnityWebRequest.Get("https://iq-bible.p.rapidapi.com/GetSearch?query=" + inputField.text.ToLower() + "&versionId=kjv"))//In%20the%20beginning//https://complete-study-bible.p.rapidapi.com/search-exact/
        {
            //web
            webRequest.SetRequestHeader("X-RapidAPI-Key", "897ba01addmsh6a4a1f70b7ed527p185cc4jsn8fabcf7cba2a");
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();


            if(webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(": Error: " + webRequest.error);
                Loader.SetActive(false);
                OpenErrorDialog("Data not found.");
            }
            else
            {
                Debug.Log("Received: " + webRequest.downloadHandler.text);
                Loader.SetActive(false);
                //print("ss----------->>" + ss);
                string ss = "{" + SearchDummyData + ":" + webRequest.downloadHandler.text + "}";
                Showresult bibleJonsobj = JsonUtility.FromJson<Showresult>(ss);

                print("==========" + bibleJonsobj.searchList.Count);
                //string generaldata = "";

                if (bibleJonsobj.searchList.Count > 0)
                {
                    for (int i = 0; i < bibleJonsobj.searchList.Count; i++)
                    {
                        //generaldata += bibleJonsobj.searchList[i];
                        GameObject Ins = Instantiate(SearchListIns_obj_Prefab);
                        Ins.transform.SetParent(SearchListContent.transform);
                        Ins.transform.localScale = Vector3.one;
                        Ins.GetComponent<BegningQuoteItems>().BegningQuotes.text = bibleJonsobj.searchList[i].b;
                        Ins.GetComponent<BegningQuoteItems>().ReleventBook.text = "Relevant book : " + bibleJonsobj.searchList[i].b;
                        Ins.GetComponent<BegningQuoteItems>().Chapter.text = "Chapter : " + bibleJonsobj.searchList[i].c.ToString();
                        Ins.GetComponent<BegningQuoteItems>().VerseTxt.text = "Verse : " + bibleJonsobj.searchList[i].v.ToString();
                        Ins.GetComponent<BegningQuoteItems>().kjvText.text = "Kjv : " + bibleJonsobj.searchList[i].t.ToString();
                        Ins.GetComponent<BegningQuoteItems>().BegningQuote = bibleJonsobj.searchList[i].b;
                        Ins.GetComponent<BegningQuoteItems>().TempReleventBook = bibleJonsobj.searchList[i].b;
                        Ins.GetComponent<BegningQuoteItems>().TempChapter = bibleJonsobj.searchList[i].c.ToString();
                        Ins.GetComponent<BegningQuoteItems>().Verse = bibleJonsobj.searchList[i].v.ToString();
                        Ins.GetComponent<BegningQuoteItems>().Kjv = bibleJonsobj.searchList[i].t;
                    }
                }
                else
                {
                    OpenErrorDialog("Data not found.");
                }
            }

            //switch (webRequest.result)
            //{
            //    case UnityWebRequest.Result.ConnectionError:
            //    case UnityWebRequest.Result.DataProcessingError:
            //        break;
            //    case UnityWebRequest.Result.Success:
            //        break;
            //}
            dropdown.value = 0;
            inputField.text = "";
        }
    }
}
