using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BegningQuoteItems : MonoBehaviour
{
    public Text BegningQuotes;
    public Text ReleventBook;
    public Text Chapter;
    public Text VerseTxt;
    public Text kjvText;

    public string BegningQuote;
    public string TempReleventBook;
    public string TempChapter;
    public string Verse;
    public string Kjv;

    public void BtnClk()
    {
        CanvasManager.instance.SetLastPnlData(TempReleventBook, TempChapter, Verse, Kjv);
    }
}
