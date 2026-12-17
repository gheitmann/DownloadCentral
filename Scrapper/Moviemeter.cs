using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CookComputing.XmlRpc;
using System.Collections;
using System.Net;
using dlCentral.PluginHandlers;

namespace dlCentral.Scrapper
{
    class Moviemeter
      {

        private IMMApi apiProxy;
//        private string url = "http://www.moviemeter.nl/ws";

        // NOTE: To other developers creating other applications, using this code as a base
        // or as a reference. PLEASE get your own API key. Do not reuse the one listed here
        // it is intended for download central use ONLY. API keys are free and easy to apply
        // for. Visit this url: http://wiki.moviemeter.nl/index.php/API


        private string apiKey = "4pq4h88v1yz92ya0svrr11y1na9fktpd";

        private string sessionKey = "";
        private int sessionValidTill = 0;


        private void testMethod()
        {
            // Some examples (using 'Lord of the Rings'):

            // Start with a connection
            apiProxy = (IMMApi)XmlRpcProxyGen.Create(typeof(IMMApi));

            // Retrieve the moviemeter-id from a known imdb-id:
            string mmid = apiProxy.RetrieveByImdb(getSessionKey(), "0120737");

            // Or search moviemeter
            Film[] filmlist = apiProxy.Search(getSessionKey(), "Lord of the Rings");
            foreach(Film f in filmlist)
            {
                //loop trough the filmlist and use the result for something
                string tmpTitle = f.title;
                string tmpId = f.filmId;
            }

            // Get the filmdetails with the known moviemeter-id
            FilmDetail detail = apiProxy.RetrieveDetails(getSessionKey(), Int32.Parse(mmid)); // retrieved this id before
            foreach(FilmDetail.Actor a in detail.actors)
            {
                //loop trough the actorlist 
                string tmpActorName = a.name;
            }
            foreach(string g in detail.genres)
            {
                //loop trought the genres
                string tmpGenre = g;
            }
            string directorId = detail.directors[0].id;

            // Some other movies from this director 
            DirectorFilm[] dirfilmlist = apiProxy.DirectorRetrieveFilms(getSessionKey(), Int32.Parse(directorId));
            foreach(DirectorFilm df in dirfilmlist)
            {
                int filmid = Int32.Parse(df.filmId);
                // and get the details of this specific movie
                FilmDetail detail2 = apiProxy.RetrieveDetails(getSessionKey(), filmid);
            }
        }

        /// <summary>
        /// Requests for a new sessionkey of it's not initialized yet or not valid anymore
        /// otherwise the known sessionkey will be used
        /// </summary>
        /// <returns>String with a valid sessionkey</returns>

        private string getSessionKey()
        {
            //sessionValidTill: Seconds since the Unix Epoch, can be used for about 30 minutes 
            if ( (new DateTime(1970,1,1)).AddSeconds(sessionValidTill) < DateTime.Now.ToUniversalTime() )
            {
                apiProxy = (IMMApi)XmlRpcProxyGen.Create(typeof(IMMApi));
                ApiStartSession s = apiProxy.StartSession(apiKey);
                sessionKey = s.session_key;
                sessionValidTill = s.valid_till;
            }
            return sessionKey;
        }
        public MediaDetail GetMovieDetailFromIMDBID(string IMDBId)
        {
            MediaDetail d1 = new MediaDetail();
            d1.ImdbID = IMDBId;
            // Start with a connection
            apiProxy = (IMMApi)XmlRpcProxyGen.Create(typeof(IMMApi));

            // Retrieve the moviemeter-id from a known imdb-id:
            string mmid = apiProxy.RetrieveByImdb(getSessionKey(), d1.ImdbID);
            // Get the filmdetails with the known moviemeter-id
            if (mmid != "")
            {
                FilmDetail detail = apiProxy.RetrieveDetails(getSessionKey(), Int32.Parse(mmid)); // retrieved this id before
                d1.Title = detail.title;
                d1.Plot = detail.plot;
                d1.Year = Convert.ToInt32(detail.year);
                d1.Thumb = detail.thumbnail;
            }
            return d1;
        }


    }






/// <summary>
/// The XmlRpcMethod representation of the available methods
/// </summary>

[XmlRpcUrl("http://www.moviemeter.nl/ws")]
public interface IMMApi : IXmlRpcProxy
{
    /* The following methods are currently (19-06-2009) available:
    system.listMethods() 
    system.methodHelp(string method_name) 
    system.methodSignature(string method_name)

    api.startSession(string apikey), returns array with sessionkey and unix timestamp for session's expiration date 
    api.closeSession(string sessionkey), returns boolean 
    film.search(string sessionkey, string search), returns array with films 
    film.retrieveScore(string sessionkey, int filmId), returns array with information about the current score (average, total, amount of votes) 
    film.retrieveImdb(string sessionkey, int filmId), returns array with imdb code, url, score and votes for this film 
    film.retrieveByImdb(string sessionkey, string imdb code), returns filmId corresponding to the imdb code supplied 
    film.retrieveDetails(string sessionkey, int filmId), returns array with information about the film 
    director.search(string sessionkey, string search), returns array with directors 
    director.retrieveDetails(string sessionkey, int directorId), returns array with director's information 
    director.retrieveFilms(string sessionkey, int directorId), returns array with director's films 
     */

    [XmlRpcMethod("api.startSession")]
    ApiStartSession StartSession(string apikey);

    [XmlRpcMethod("api.closeSession")]
    bool CloseSession(string sessionkey);

    [XmlRpcMethod("film.search")]
    Film[] Search(string sessionkey, string search);

    [XmlRpcMethod("film.retrieveScore")]
    FilmScore RetrieveScore(string sessionkey, int filmId);

    [XmlRpcMethod("film.retrieveImdb")]
    FilmImdb RetrieveImdb(string sessionkey, int filmId);

    [XmlRpcMethod("film.retrieveByImdb")]
    string RetrieveByImdb(string sessionkey, string imdb_code);

    [XmlRpcMethod("film.retrieveDetails")]
    FilmDetail RetrieveDetails(string sessionkey, int filmId);

    [XmlRpcMethod("director.search")]
    Director[] DirectorSearch(string sessionkey, string search);

    [XmlRpcMethod("director.retrieveDetails")]
    DirectorDetail DirectorRetrieveDetails(string sessionkey, int directorId);

    [XmlRpcMethod("director.retrieveFilms")]
    DirectorFilm[] DirectorRetrieveFilms(string sessionkey, int directorId);



}


/// <summary>
/// Definitions for the method-results
/// In these classes more functionality can be added (like conversion to int or date)
/// </summary>

public class ApiStartSession
{
    public string session_key;
    public int valid_till;
    public string disclaimer;

}

public class ApiError
{
    public string faultCode;
    public string faultString;
}

public class Film
{
    public string filmId;
    public string url;
    public string title;
    public string alternative_title;
    public string year;
    public string average;
    public string votes_count;
    public string similarity;

}

public class FilmScore
{
    public string votes;
    public string total;
    public string average;
}

public class FilmImdb
{
    public string code;
    public string url;
    public string score;
    public int votes;
}

public class FilmDetail
{
    public string url;
    public string thumbnail;
    public string title;
    public Title[] alternative_titles;
    public string year;
    public string imdb;
    public string plot;
    public string duration;
    public Duration[] durations;
    public Actor[] actors;
    public string actors_text;
    public Director[] directors;
    public string directors_text;
    public Country[] countries;
    public string countries_text;
    public string[] genres;
    public string genres_text;
    public Date[] dates_cinema;
    public Date[] dates_video;
    public string average;
    public string votes_count;
    public int filmId;

    public class Duration
    {
        public string duration;
        public string description;
    }

    public class Actor
    {
        public string name;
        public string voice;
    }
    public class Director
    {
        public string id;
        public string name;
    }
    public class Country
    {
        public string iso_3166_1;
        public string name;
    }
    public class Date
    {
        public string date;
    }
    public class Title
    {
        public string title;
    }
}

public class Director
{
    public string directorId;
    public string url;
    public string name;
    public string similarity;
}

public class DirectorDetail
{
    public string url;
    public string thumbnail;
    public string name;
    public string born;
    public string deceased;
}

public class DirectorFilm
{
    public string filmId;
    public string url;
    public string title;
    public string alternative_title;
    public string year;
}



}
