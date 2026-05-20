using System;
using System.Collections.Generic;

namespace MFPS.Addon.AntiCheat
{
    [Serializable]
    public class UserReportModel
    {
        public int id;
        public int user_id;
        public string user_nick;
        public int reports;
    }

    [Serializable]
    public class UserReportsList
    {
        public List<UserReportModel> reports;
    }

    [Serializable]
    public class UserReportMetaModel
    {
        public int id;
        public int user_reported_id;
        public int submitter_user_id;
        public int report_type;
        public string date;
    }

    [Serializable]
    public class UserReportMetaList
    {
        public List<UserReportMetaModel> reports;
    }

    [Serializable]
    public class UserData
    {
        public int id;
        public string nick;
        public string name;
        public int kills;
        public int deaths;
        public int score;
        public string coins;
        public string ip;
        public int status;
        public int playtime;
        public string user_date;
    }
}