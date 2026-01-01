using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BibleJonsobj
{
    public int chapter;
    public int pk;
    public Book book;
    public List<Verses> verses;

    [System.Serializable]
    public class Book
    {
        public int id;
        public string name;
        public string abbrev;
        public string web_name;
        public string testament;
    }

    [System.Serializable]
    public class Verses
    {
        public int id;
        public int verse;
        public string kjv;
        public List<Places> places;
    }
    
    [System.Serializable]
    public class Places
    {
        public int id;
        public string name;
        public string root;
        public float latitude;
        public float longitude;
        public string comment;
    }
}

[System.Serializable]
public class Showresult
{
    public List<ShowresultData> searchList;

    [System.Serializable]
    public class ShowresultData
    {
        //public string book__name;
        //public string book__abbrev;
        //public int chapter;
        //public int verse;
        //public string kjv;

        public string id;
        public string b;
        public string c;
        public string v;
        public string t;
    }
}
