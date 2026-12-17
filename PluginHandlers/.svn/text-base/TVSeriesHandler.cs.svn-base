using System;
using System.Collections.Generic;
using System.IO;
using WindowPlugins.GUITVSeries;
using NLog;

namespace dlCentral.PluginHandlers {
    internal class TVSeriesHandler : PluginHandler {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        DBEpisode episode;
        DBSeries series;

        public override int ID {
            get { return 9811; }
            set { }
        }

        public override string PluginName {
            get { return "TVSeries"; }
            set { }
        }

        // The video file details we want to grab subtitles for.
        public override MediaDetail MediaDetail {
            get { return _mediaDetail; }
            set { }
        }
        private MediaDetail _mediaDetail;

        public override bool Modified {
            get { return false; }
            set { }
        }

        // retrieves info from Moving Pictures
        protected override bool GrabFileDetails() {
            try {
                episode = WindowPlugins.GUITVSeries.TVSeriesPlugin.m_SelectedEpisode;
                if (episode == null) return false;

                series = Helper.getCorrespondingSeries(episode[DBEpisode.cSeriesID]);
                if (series == null) return false;

                string seriesTitle = series[DBOnlineSeries.cOriginalName];
                
                string seasonIdx = episode[DBEpisode.cSeasonIndex];
                string episodeIdx = episode[DBEpisode.cEpisodeIndex];
                int seasonIdxInt = -1;
                int.TryParse(seasonIdx, out seasonIdxInt);
                int episodeIdxInt = -1;
                int.TryParse(episodeIdx, out episodeIdxInt);

                string thumb = ImageAllocator.GetSeriesPosterAsFilename(series);
                string fanart = Fanart.getFanart(episode[DBEpisode.cSeriesID]).FanartFilename;
                string episodeFileName = episode[DBEpisode.cFilename];

                _mediaDetail = new MediaDetail();

                _mediaDetail.Title = seriesTitle;

                _mediaDetail.Season = seasonIdxInt;
                _mediaDetail.Episode = episodeIdxInt;

                _mediaDetail.Thumb = thumb;
                _mediaDetail.FanArt = fanart;
                _mediaDetail.SearchType = SiteSearchType.TVSHOW;
                _mediaDetail.Files = new List<FileInfo>();
                if (!string.IsNullOrEmpty(episodeFileName))
                    _mediaDetail.Files.Add(new FileInfo(episodeFileName));

                return true;
            }
            catch (Exception e) {
                logger.ErrorException("Unexpected error when pulling data from TVSeries\n", e);
                return false;
            }

        }

        protected override bool IsAvailable() {
            if (!IsAssemblyAvailable("MP-TVSeries", new Version(2, 6, 0)))
                return false;

            return true;
        }
    }
}
