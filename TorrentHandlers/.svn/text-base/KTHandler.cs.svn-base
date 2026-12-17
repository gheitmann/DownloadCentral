using System;
using System.Reflection;
using System.Collections.Generic;
using NLog;
using dlCentral.Utils;
using dlCentral.PluginHandlers;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace dlCentral.TorrentHandlers {
    internal class KTHandler : TorrentHandler {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        

        // The torrent ID for the plugin this handler implements support for.
        public override TorrentId ID
        {
            get { return TorrentId.KT; }
            set { }
        }

        // Should return the name of the source Torrent providing the data.
        public override string TorrentName {
            get { return "KickassTorrent"; }
            set { }
        }

        public override void GetDetails(List<MediaDetail> Results)
        {
            url = "http://www.kickasstorrents.com/json.php?q={0}";
            if (DLSType == SiteSearchType.IMDb) Category = "Movies";
            if (DLSType == SiteSearchType.TVSHOW) Category = "TV";

            JObject jobject = new JObject();
            string size = "";
            string seeds = "";
            int peers = 0;
            string files = "0";
            string date = "";
            url = string.Format(url, SearchTerm); 
            string json = get(url);
            try
            {
                jobject = JObject.Parse(json);
            }
            catch
            {
                return;
            }

            JArray ja = (JArray)jobject.SelectToken("list");
            if (ja != null)
            foreach (JObject jo in ja)
            {
                string cat = (string)(jo.SelectToken("category"));
                if (Category != null) if (cat != Category) continue;
                MediaDetail item = new MediaDetail();
                item.Name = (string)(jo.SelectToken("title"));
                item.TorrentURL = (string)(jo.SelectToken("torrentLink"));
                                            
                size = (string)(jo.SelectToken("size"));
                try
                {
                    seeds = (string)(jo.SelectToken("seeds"));
                }
                catch { seeds = "0"; }
                try
                {
                    files = (string)(jo.SelectToken("files"));
                }
                catch { files = "0"; }
                try
                {
                    peers = (int)(jo.SelectToken("peers"));
                }
                catch { peers = 0; }

                date = (string)(jo.SelectToken("pubDate"));
                item.Date = DateTime.Parse(date);
                size = dlCentralUtils.FormatByteSize(Convert.ToInt64(size));
                item.TorrentInfo = "NrOfFiles : " + files + "   " + size + " S/P : " + seeds + "/" + Convert.ToString(peers);
                item.SearchType = DLSType;
                item.Site = Site;
                if (DLSType == SiteSearchType.TVSHOW) item.IsInfoChecked = true;
                Results.Add(item);
            }
        }

        protected override bool IsAvailable()
        {
            return true;
        }


    }
}
