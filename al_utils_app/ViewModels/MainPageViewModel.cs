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
using Xamarin.Forms;

namespace al_utils_app.ViewModels
{
    internal class MainPageViewModel : INotifyPropertyChanged
    {
        private static List<MediaListEntry> mediaList = new List<MediaListEntry>();

        private ObservableCollection<MediaListEntry> _releasingList;
        public ObservableCollection<MediaListEntry> ReleasingList
        {
            get { return _releasingList; }
            set
            {
                if (_releasingList != value)
                {
                    _releasingList = value;
                    if (PropertyChanged != null)
                        PropertyChanged(this, new PropertyChangedEventArgs("ReleasingList"));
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
                    if (PropertyChanged != null)
                        PropertyChanged(this, new PropertyChangedEventArgs("NotYetReleasedList"));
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
                    if (PropertyChanged != null)
                        PropertyChanged(this, new PropertyChangedEventArgs("ActivityList"));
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
            (List<MediaListEntry> mediaList, List<Activity> activityList, User loadedUser) = await Query.GetData(user);
            ReleasingList = new ObservableCollection<MediaListEntry>(
                mediaList.Where(x => x.Details.Status == "RELEASING")
                         .Where(x => x.Details.Airing != null)
                         .Where(x => !Hidden.IsHidden(x.Details.Id))
                         .ToList());
            NotYetReleasedList = new ObservableCollection<MediaListEntry>(
                mediaList.Where(x => x.Details.Status == "NOT_YET_RELEASED")
                         .Where(x => x.Details.Airing != null)
                         .Where(x => !Hidden.IsHidden(x.Details.Id))
                         .ToList());
            ActivityList = new ObservableCollection<Activity>(activityList.ToList());
            instance.ForUser = loadedUser.Name;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
            ReleasingList.Remove(media);
            instance.ReleasingCount = ReleasingList.Count;
        }

        public void DeleteActivity(Activity activity)
        {
            ActivityList.Remove(activity);
        }
    }
}
