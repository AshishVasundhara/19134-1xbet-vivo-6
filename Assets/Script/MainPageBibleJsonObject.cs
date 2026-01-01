using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MainPageBibleJsonObject 
{
    public List<QuotesList> quotesList;

    [System.Serializable]
    public class QuotesList
    {
        //public int id;
        //public List<VersesData> verses;
        //public string note;

        public int chapter;
        public int verse;
        public string text;
        public string translation_id;
        public string book_id;
        public string book_name;
        public List<string> tags;
    }

    [System.Serializable]
    public class VersesData
    {
        public int id;
        public int verse;
        public string kjv;
        public List<PlacesData> places;
    }

    [System.Serializable]
    public class PlacesData
    {

    }
}
