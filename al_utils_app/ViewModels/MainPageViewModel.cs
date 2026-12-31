using al_utils_app.Models;
using al_utils_app.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace al_utils_app.ViewModels
{
    public class MainPageViewModel : NotifyPropertyChanged
    {

        private static List<MediaListEntry> mediaList = new List<MediaListEntry>();

        private bool _releasingIsEmpty;
        public bool ReleasingIsEmpty
        {
            get { return _releasingIsEmpty; }
            set
            {
                if (_releasingIsEmpty != value)
                {
                    _releasingIsEmpty = value;
                    OnPropertyChanged(nameof(ReleasingIsEmpty));
                }
            }
        }
        private ObservableCollection<MediaListEntry> _releasingList;
        public ObservableCollection<MediaListEntry> ReleasingList
        {
            get { return _releasingList; }
            set
            {
                if (_releasingList != value)
                {
                    _releasingList = value;
                    OnPropertyChanged(nameof(ReleasingList));
                }
            }
        }
        private bool _notYetReleasedIsEmpty;
        public bool NotYetReleasedIsEmpty
        {
            get { return _notYetReleasedIsEmpty; }
            set
            {
                if (_notYetReleasedIsEmpty != value)
                {
                    _notYetReleasedIsEmpty = value;
                    OnPropertyChanged(nameof(NotYetReleasedIsEmpty));
                }
            }
        }
        private ObservableCollection<MediaListEntry> _notYetReleasedList;
        public ObservableCollection<MediaListEntry> NotYetReleasedList
        {
            get { return _notYetReleasedList; }
            set
            {
                if (_notYetReleasedList != value)
                {
                    _notYetReleasedList = value;
                    OnPropertyChanged(nameof(NotYetReleasedList));
                }
            }
        }
        private ObservableCollection<Activity> _activityList;
        public ObservableCollection<Activity> ActivityList
        {
            get { return _activityList; }
            set
            {
                if (_activityList != value)
                {
                    _activityList = value;
                    OnPropertyChanged(nameof(ActivityList));
                }
            }
        }

        private MainPage instance;
        private User user;
        public User getUser() { return user; }
        public MainPageViewModel(MainPage instance, User user = null)
        {
            this.instance = instance;
            this.user = user;
            LoadData(user);
        }

        public async Task LoadData(User user = null)
        {
            (List<MediaListEntry> mediaList, List<Activity> activityList, User loadedUser) = await GetData(user);

            await UpdateReleasingList(mediaList);
            await UpdateNotYetReleasedList(mediaList);
            await UpdateActivityList(activityList);

            ForUser = loadedUser.Name;
        }

        public async Task UpdateReleasingList(List<MediaListEntry>? mediaList = null)
        {
            if (mediaList == null)
                (mediaList, _, _) = await GetData(user);

            ReleasingList = new ObservableCollection<MediaListEntry>(
                mediaList.Where(x => x.Details.Status == "RELEASING")
                         .Where(x => x.Details.Airing != null)
                         .Where(x => !Hidden.IsHidden(x.Details.Id))
                         .ToList());
            ReleasingCount = ReleasingList.Count;
            ReleasingIsEmpty = ReleasingCount == 0;
        }

        public async Task UpdateNotYetReleasedList(List<MediaListEntry>? mediaList = null)
        {
            if (mediaList == null)
                (mediaList, _, _) = await GetData(user);

            NotYetReleasedList = new ObservableCollection<MediaListEntry>(
                mediaList.Where(x => x.Details.Status == "NOT_YET_RELEASED")
                         .Where(x => x.Details.Airing != null)
                         .Where(x => !Hidden.IsHidden(x.Details.Id))
                         .ToList());
            NotYetReleasedCount = NotYetReleasedList.Count;
            NotYetReleasedIsEmpty = NotYetReleasedCount == 0;
        }

        public async Task UpdateActivityList(List<Activity>? activityList = null)
        {
            if (activityList == null)
                (_, activityList, _) = await GetData(user);
            ActivityList = new ObservableCollection<Activity>(activityList);
        }

        public static async Task<(List<MediaListEntry>, List<Activity>, User)> GetData(User user = null)
        {
            string airing_query = $@"query UserAiringAnime($userName: String!) {{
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

            string activity_query = $@"query($userId: Int) {{
    Page(page: 1, perPage: 50) {{
        activities(userId: $userId, sort: ID_DESC) {{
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

            if (user == null)
            {
                var currentUser = Preferences.Get("currentUser", "");
                var userId = Preferences.Get("userId", -1);
                user = new User(currentUser, userId);
            }

            Response? data = await Request.RequestDataAsync(airing_query, Request.BuildVariables(userName: user.Name));

            if (data == null)
                return (new List<MediaListEntry>(), new List<Activity>(), user);

            var lists = data.Data.MediaListCollection.Lists;
            var entries = HandleList(lists);




            // load activities
            data = await Request.RequestDataAsync(activity_query, Request.BuildVariables(userId: user.ID));

            if (data == null)
                return (new List<MediaListEntry>(), new List<Activity>(), user);

            // only care about list updates, ignore other msg types
            List<Activity> activityList = data.Data.Page.Activities;

            activityList = activityList.Where(x => x.TypeName == "ListActivity").ToList();

            return (entries, activityList, user);
        }

        public async Task<bool> DeleteActivityMutation(Activity activity)
        {
            var query = $@"mutation {{
    DeleteActivity(id:{activity.Id}) {{
        deleted
    }}
}}";
            Response? r = await Request.RequestDataAsync(query, Request.EMPTY_VARS, needAuth: true);
            if (r != null)
            {
                var isDeleted = r.Data.DeleteActivity.Deleted;
                if (isDeleted)
                    return true;
                return false;
            }
            else
            {
                Debug.WriteLine("Error: Activity not deleted");
                DependencyService.Get<IToast>().Show("Error: Activity not deleted");
                return false;
            }
        }

        public static List<MediaListEntry> HandleList(List<MediaListGroup> lists)
        {
            // only care about planning and current lists; ignore custom lists
            lists = lists.Where(x => x.Name == "Planning" || x.Name == "Watching").ToList();

            // join both list entries into one
            var entries = lists[0].Entries;
            entries.AddRange(lists[1].Entries);

            // filter by releasing status, ensure data have date of releasing
            entries = entries.Where(x =>
                x.Details.Airing != null &&
                (
                    x.Details.Status == "RELEASING" ||
                    x.Details.Status == "NOT_YET_RELEASED"
                )
            ).ToList();

            // sort by next episode
            return entries.OrderBy(x => x.Details.Airing.TimeUntilAiring).ToList();
        }

        public async Task OnAppearing()
        {
            await LoadData(user);
        }

        public ICommand LongPressCommand
        {
            get
            {
                return new Command((x) =>
                {
                    MediaListEntry media = (MediaListEntry)x;
                    instance.LongPressMenu(media);
                });

            }
        }

        public ICommand LongPressActivityCommand
        {
            get
            {
                return new Command((x) =>
                {
                    Activity activity = (Activity)x;
                    instance.LongPressMenuActivity(activity);
                });

            }
        }

        public ICommand TapCommand
        {
            get
            {
                return new Command((x) =>
                {
                    MediaListEntry media = (MediaListEntry)x;
                    Application.Current.MainPage.Navigation.PushAsync(new MediaPage(media.Details.Id, TypeEnum.Type.Anime));
                });
            }
        }

        public ICommand TapActivityCommand
        {
            get
            {
                return new Command((x) =>
                {
                    Activity activity = (Activity)x;
                    Application.Current.MainPage.Navigation.PushAsync(new MediaPage(activity.Media.Id, TypeEnum.Type.Anime));
                });
            }
        }

        public void HideMedia(MediaListEntry media)
        {
            if (ReleasingList.Remove(media))
            {
                ReleasingCount = ReleasingList.Count;
                ReleasingIsEmpty = ReleasingList.Count == 0;
            }
            else if (NotYetReleasedList.Remove(media))
            {
                NotYetReleasedCount = NotYetReleasedList.Count;
                NotYetReleasedIsEmpty = NotYetReleasedList.Count == 0;
            }
        }

        public void DeleteActivity(Activity activity)
        {
            ActivityList.Remove(activity);
        }

        private string forUser;
        public string ForUser
        {
            get { return forUser; }
            set
            {
                forUser = value;
                OnPropertyChanged(nameof(ForUser));
            }
        }

        private int releasingCount;
        public int ReleasingCount
        {
            get { return releasingCount; }
            set
            {
                releasingCount = value;
                OnPropertyChanged(nameof(ReleasingCount));
            }
        }

        private int notYetReleasedCount;
        public int NotYetReleasedCount
        {
            get { return notYetReleasedCount; }
            set
            {
                notYetReleasedCount = value;
                OnPropertyChanged(nameof(NotYetReleasedCount));
            }
        }
    }
}
