using al_utils_app.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace al_utils_app.ViewModels
{
    internal class Query
    {
        private const int maxPages = 10; // idk

        static string query = $@"query UserAiringAnime($userName: String!) {{
    MediaListCollection(userName: $userName,type: ANIME, status_in: [PLANNING, CURRENT]) {{
        lists {{
            name
            entries {{
                progress
                media {{
                    id
                    title {{
                        romaji
                        english
                    }}
                    episodes
                    status
                    coverImage {{
                        extraLarge
                    }}
                    nextAiringEpisode {{
                        id
                        episode
                        airingAt
                        timeUntilAiring
                    }}
                }}
            }}
        }}
    }}
}}
";

        public static string BuildActivityQuery(int page, int userId)
        {
            var s = $@"query {{
  Page(page: {page}, perPage: 50) {{
    activities(userId: {userId}, sort: ID_DESC) {{
      __typename
      ... on ListActivity{{
        id
        status
        progress
        createdAt
        media {{
          id
          coverImage {{
            extraLarge
          }}
          title {{
            romaji
            english
            native
          }}
        }}
        likes {{
          id
        }}
      }}
    }}
  }}
}}
";
            return s;
        }
        private static string currentUser = Preferences.Get("currentUser", "");
        private static int userId = Preferences.Get("userId", -1);
        private static Dictionary<string, object> BuildVariables(string user)
        {
            Dictionary<string, object> variables = new Dictionary<string, object>();
            variables.Add("userName", user);
            return variables;
        }


        private static readonly int activityPageNum = 1;
        public static async Task<(List<MediaListEntry>, List<Activity>, User)> GetData(User user = null)
        {
            if (user == null)
                user = new User(currentUser, userId);

            Debug.WriteLine("aowiefjaowiejfoaiwjef");

            Response data = await Request.RequestDataAsync(query, BuildVariables(user.Name));

            Debug.WriteLine(data);
            Debug.WriteLine("www");
            var lists = data.Data.MediaListCollection.Lists;

            Debug.WriteLine("aowiefjaowiejfoaiwjef3");
            // only care about planning and current lists; ignore custom lists
            lists = lists.Where(x => x.Name == "Planning" || x.Name == "Watching").ToList();

            // join both list entries into one
            var entries = lists[0].Entries;
            entries.AddRange(lists[1].Entries);

            Debug.WriteLine(entries);

            // filter by releasing status, ensure data have date of releasing
            entries = entries.Where(x =>
                x.Details.Airing != null &&
                (
                    x.Details.Status == "RELEASING" ||
                    x.Details.Status == "NOT_YET_RELEASED"
                )
            ).ToList();

            // sort by next episode
            entries.OrderBy(x => x.Details.Airing.TimeUntilAiring).ToList();

            // load activities
            data = await Request.RequestDataAsync(Query.BuildActivityQuery(activityPageNum, user.ID), new Dictionary<string, object>());
            // only care about list updates, ignore other msg types
            List<Activity> activityList = data.Data.Page.Activities;

            activityList = activityList.Where(x => x.TypeName == "ListActivity").ToList();

            Debug.WriteLine(activityList.Count);

            return (entries, activityList, user);
        }
    }
}
