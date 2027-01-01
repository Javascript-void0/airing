using al_utils_app.Models;
using al_utils_app.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace al_utils_app.ViewModels
{
    public class MediaPageViewModel : NotifyPropertyChanged
    {

        public List<string> Statuses { get; } = new List<string>()
        {
            "CURRENT", "PLANNING", "COMPLETED", "DROPPED", "PAUSED", "REPEATING"
        };
        private int mediaId = 0;
        public MediaPageViewModel(int mediaId)
        {
            this.mediaId = mediaId;
        }

        string queryAnime = $@"query ($mediaId: Int) {{
  Media(id: $mediaId) {{ 
    id
    description
    startDate {{
      year
      month
      day
    }}
    endDate {{
      year
      month
      day
    }}
    season
    seasonYear
    status(version: 2)
    format
    episodes
    duration
    coverImage {{
      extraLarge
      color
    }}
    bannerImage
    genres
    tags {{
        name
        rank
    }}
    favourites
    averageScore
    popularity
    countryOfOrigin
    siteUrl
    title {{
      romaji
      english
      native
    }}
    relations {{
      edges {{
        relationType (version: 2)
        node {{
          id
          type
          format
          coverImage {{
            extraLarge
          }}
          title {{
            romaji
            english
			native
          }}
        }}
      }}
    }}
    characters(sort: ROLE) {{
      edges {{
        role
        node {{
          id
          name {{
            full
          }}
          image {{
            large
          }}
        }}
      }}
    }}
    mediaListEntry {{
      id
      status
      score
      progress
    }}
  }}
}}";

        string queryManga = $@"query ($mediaId: Int) {{
  Media(id: $mediaId) {{ 
    id
    description
    startDate {{
      year
      month
      day
    }}
    endDate {{
      year
      month
      day
    }}
    status(version: 2)
    format
    chapters
    volumes
    coverImage {{
      extraLarge
      color
    }}
    bannerImage
    genres
    tags {{
        name
        rank
    }}
    favourites
    averageScore
    popularity
    countryOfOrigin
    siteUrl
    title {{
      romaji
      english
      native
    }}
    relations {{
      edges {{
        relationType (version: 2)
        node {{
          id
          type
          format
          coverImage {{
            extraLarge
          }}
          title {{
            romaji
            english
			native
          }}
        }}
      }}
    }}
    characters(sort: ROLE) {{
      edges {{
        role
        node {{
          id
          name {{
            full
          }}
          image {{
            large
          }}
        }}
      }}
    }}
    mediaListEntry {{
      status
      score
      progress
    }}
  }}
}}";

        string queryCharacter = $@"query ($mediaId: Int) {{
  Character (id: $mediaId) {{
    id
    name {{
      full
      native
      alternative
    }}
    image {{
      large
    }}
    description
    gender
    dateOfBirth {{
      year
      month
      day
    }}
    age
    bloodType
    siteUrl
    media {{
      nodes {{
        id
        type
        format
        coverImage {{
          extraLarge
        }}
        title {{
          romaji
          english
          native
        }}
      }}
    }}
  }}
}}";

        private async Task<MediaDetails?> GetData(TypeEnum.Type type)
        {
            string query;
            bool needAuth;
            switch (type)
            {
                case TypeEnum.Type.Anime:
                    query = queryAnime;
                    needAuth = true;
                    break;
                case TypeEnum.Type.Manga:
                    query = queryManga;
                    needAuth = true;
                    break;
                case TypeEnum.Type.Character:
                    query = queryCharacter;
                    needAuth = false;
                    break;
                default:
                    query = queryAnime;
                    needAuth = false;
                    break;
            }

            Response? data = await Request.RequestDataAsync(query, Request.BuildVariables(mediaId: mediaId), needAuth: needAuth);

            if (data == null)
                return null;

            var dict = data.Data.Media;
            return dict;
        }

        private async Task<Character?> GetCharacterData()
        {
            Response? data = await Request.RequestDataAsync(queryCharacter, Request.BuildVariables(mediaId: mediaId));

            if (data == null)
                return null;

            var dict = data.Data.Character;
            return dict;
        }

        private ObservableCollection<MediaEdge> relatedMediaList { get; set; } = new ObservableCollection<MediaEdge>();
        public ObservableCollection<MediaEdge> RelatedMediaList
        {
            get { return relatedMediaList; }
            set
            {
                relatedMediaList = value;
                OnPropertyChanged(nameof(RelatedMediaList));
            }
        }

        private ObservableCollection<MediaEdge> relatedCharacterList = new ObservableCollection<MediaEdge>();
        public ObservableCollection<MediaEdge> RelatedCharacterList
        {
            get { return relatedCharacterList; }
            set
            {
                relatedCharacterList = value;
                OnPropertyChanged(nameof(RelatedCharacterList));
            }
        }
        private ObservableCollection<TagItem> tags { get; set; } = new ObservableCollection<TagItem>();
        public ObservableCollection<TagItem> Tags
        {
            get { return tags; }
            set
            {
                tags = value;
                OnPropertyChanged(nameof(Tags));
            }
        }

        public async Task FillData(TypeEnum.Type type)
        {
            MediaDetails? details = await GetData(type);
                        
            if (details == null)
            {
                DependencyService.Get<IToast>().Show("Error: API Request Failed");
                return;
            }

            Description = details.DescriptionFullFormat;
            if (details.BannerImage != null)
                BannerImageURL = details.BannerImage;
            else if (details.CoverImage.Color != null)
                BannerBackgroundColor = Color.FromHex(details.CoverImage.Color);
            CoverImageURL = details.CoverImage.ExtraLarge;
            if (details.CoverImage.Color != null)
                CoverImageColor = Color.FromHex(details.CoverImage.Color);
            else
                CoverImageColor = Color.FromHex("#262524");
            if (details.Title.English != null)
                Title = details.Title.English;
            else if (details.Title.Romaji != null)
                Title = details.Title.Romaji;
            else
                Title = details.Title.Native;

            Favorites = "" + details.Favorites;
            Id = details.Id;
            SiteUrl = details.SiteUrl;

            RegionInfo rg = new RegionInfo(details.CountryOfOrigin);
            switch (type)
            {
                case TypeEnum.Type.Anime:
                    Popularity = "" + details.Popularity;
                    AverageScore = "" + details.AverageScore;
                    Origin = rg.EnglishName;
                    StartDate = details.StartDate.ToString();
                    EndDate = details.EndDate.ToString();
                    Season = Utils.UpperToCapitalize(details.Season) + " " + details.SeasonYear;
                    Format = details.GetFormat;
                    Status = details.GetStatus;

                    Episodes = "" + details.Episodes;
                    Duration = "" + details.Duration;

                    TitleRomaji = details.Title.Romaji;
                    TitleEnglish = details.Title.English;
                    TitleNative = details.Title.Native;
                    break;
                case TypeEnum.Type.Manga:
                    Popularity = "" + details.Popularity;
                    AverageScore = "" + details.AverageScore;
                    Origin = rg.EnglishName;
                    StartDate = details.StartDate.ToString();
                    EndDate = details.EndDate.ToString();
                    Format = details.GetFormat;
                    Status = details.GetStatus;

                    Chapters = "" + details.Chapters;
                    Volumes = "" + details.Volumes;

                    TitleRomaji = details.Title.Romaji;
                    TitleEnglish = details.Title.English;
                    TitleNative = details.Title.Native;
                    break;
            }



            // create genres
            foreach (var genre in details.Genres)
                Tags.Add(new TagItem { Text = genre, IsGenre = true });

            // create tags
            foreach (var tag in details.Tags)
                Tags.Add(new TagItem { Text = "" + tag.Name + " " + tag.Rank + "%", IsGenre = false });

            // relations list
            RelatedMediaList = new ObservableCollection<MediaEdge>(details.Relations.Edge);
            RelatedCharacterList = new ObservableCollection<MediaEdge>(details.Characters.Edge);


            // if in user's library, add progress
            if (details.MediaListEntry != null)
            {
                Progress = details.MediaListEntry.Progress;
                Score = details.MediaListEntry.Score;
                ListStatus = details.MediaListEntry.Status;
                SelectedProgress = Progress;
                SelectedScore = Score;
                SelectedListStatus = ListStatus;
                MediaListEntryId = details.MediaListEntry.Id;
                InLibrary = true;
            }
        }

        public async Task FillCharacterData()
        {
            Character? details = await GetCharacterData();

            if (details == null) return;

            Description = details.Description;
            CoverImageURL = details.Image.Large;
            CoverImageColor = Color.FromHex("#262524");
            Title = details.Name.Full;
            SiteUrl = details.SiteUrl;

            Id = details.Id;
            Age = details.Age;
            Gender = details.Gender;
            DateOfBirth = details.DateOfBirth.ToString();
            BloodType = details.BloodType;

            RelatedMediaList = new ObservableCollection<MediaEdge>(details.Media.Edge);
        }

        private Color bannerBackgroundColor = Color.FromHex("#262524");
        public Color BannerBackgroundColor
        {
            get { return bannerBackgroundColor; }
            set
            {
                bannerBackgroundColor = value;
                OnPropertyChanged(nameof(BannerBackgroundColor));
            }
        }

        private FormattedString description;
        public FormattedString Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        private string bannerImageURL;
        public string BannerImageURL
        {
            get { return bannerImageURL; }
            set
            {
                bannerImageURL = value;
                OnPropertyChanged(nameof(BannerImageURL));
            }
        }

        private string coverImageURL;
        public string CoverImageURL
        {
            get { return coverImageURL; }
            set
            {
                coverImageURL = value;
                OnPropertyChanged(nameof(CoverImageURL));
            }
        }

        private Color coverImageColor;
        public Color CoverImageColor
        {
            get { return coverImageColor; }
            set
            {
                coverImageColor = value;
                OnPropertyChanged(nameof(CoverImageColor));
            }
        }

        private string title;
        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        private string favorites;
        public string Favorites
        {
            get { return favorites; }
            set
            {
                favorites = value;
                OnPropertyChanged(nameof(Favorites));
            }
        }

        private string popularity;
        public string Popularity
        {
            get { return popularity; }
            set
            {
                popularity = value;
                OnPropertyChanged(nameof(Popularity));
            }
        }

        private string averageScore;
        public string AverageScore
        {
            get { return averageScore; }
            set
            {
                if (value == "")
                    averageScore = "0";
                else
                    averageScore = value;
                OnPropertyChanged(nameof(AverageScore));
            }
        }

        private string origin;
        public string Origin
        {
            get { return origin; }
            set
            {
                origin = value;
                OnPropertyChanged(nameof(Origin));
            }
        }

        private int id = 0;
        public int Id
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        private string startDate;
        public string StartDate
        {
            get { return startDate; }
            set
            {
                startDate = value;
                OnPropertyChanged(nameof(StartDate));
            }
        }

        private string endDate;
        public string EndDate
        {
            get { return endDate; }
            set
            {
                endDate = value;
                OnPropertyChanged(nameof(EndDate));
            }
        }

        private string season;
        public string Season
        {
            get { return season; }
            set
            {
                season = value;
                OnPropertyChanged(nameof(Season));
            }
        }

        private string format;
        public string Format
        {
            get { return format; }
            set
            {
                format = value;
                OnPropertyChanged(nameof(Format));
            }
        }

        private string status;
        public string Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        private string episodes;
        public string Episodes
        {
            get { return episodes; }
            set
            {
                episodes = value;
                OnPropertyChanged(nameof(Episodes));
            }
        }

        private string duration;
        public string Duration
        {
            get { return duration; }
            set
            {
                duration = value;
                OnPropertyChanged(nameof(Duration));
            }
        }

        private string siteUrl;
        public string SiteUrl
        {
            get { return siteUrl; }
            set
            {
                siteUrl = value;
                OnPropertyChanged(nameof(SiteUrl));
            }
        }

        private string chapters;
        public string Chapters
        {
            get { return chapters; }
            set
            {
                chapters = value;
                OnPropertyChanged(nameof(Chapters));
            }
        }

        private string volumes;
        public string Volumes
        {
            get { return volumes; }
            set
            {
                volumes = value;
                OnPropertyChanged(nameof(Volumes));
            }
        }

        private string titleRomaji;
        public string TitleRomaji
        {
            get { return titleRomaji; }
            set
            {
                titleRomaji = value;
                OnPropertyChanged(nameof(TitleRomaji));
            }
        }

        private string titleEnglish;
        public string TitleEnglish
        {
            get { return titleEnglish; }
            set
            {
                titleEnglish = value;
                OnPropertyChanged(nameof(TitleEnglish));
            }
        }

        private string titleNative;
        public string TitleNative
        {
            get { return titleNative; }
            set
            {
                titleNative = value;
                OnPropertyChanged(nameof(TitleNative));
            }
        }

        private string gender;
        public string Gender
        {
            get { return gender; }
            set
            {
                gender = value;
                OnPropertyChanged(nameof(Gender));
            }
        }

        private string dateOfBirth;
        public string DateOfBirth
        {
            get { return dateOfBirth; }
            set
            {
                dateOfBirth = value;
                OnPropertyChanged(nameof(DateOfBirth));
            }
        }

        private string age;
        public string Age
        {
            get { return age; }
            set
            {
                age = value;
                OnPropertyChanged(nameof(Age));
            }
        }

        private string bloodType;
        public string BloodType
        {
            get { return bloodType; }
            set
            {
                bloodType = value;
                OnPropertyChanged(nameof(BloodType));
            }
        }






        private bool inLibrary = false;
        public bool InLibrary
        {
            get { return inLibrary; }
            set
            {
                inLibrary = value;
                OnPropertyChanged(nameof(InLibrary));
            }
        }

        private string? listStatus;
        public string? ListStatus
        {
            get { return listStatus; }
            set
            {
                listStatus = value;
                OnPropertyChanged(nameof(ListStatus));
            }
        }

        private string? selectedListStatus;
        public string? SelectedListStatus
        {
            get { return selectedListStatus; }
            set
            {
                selectedListStatus = value;
                OnPropertyChanged(nameof(SelectedListStatus));
            }
        }

        private int progress = 0;
        public int Progress
        {
            get { return progress; }
            set
            {
                progress = value;
                OnPropertyChanged(nameof(Progress));
            }
        }
        private int selectedProgress = 0;
        public int SelectedProgress
        {
            get { return selectedProgress; }
            set
            {
                selectedProgress = value;
                OnPropertyChanged(nameof(SelectedProgress));
            }
        }


        private double score = 0;
        public double Score
        {
            get { return score; }
            set
            {
                score = value;
                OnPropertyChanged(nameof(Score));
            }
        }

        private double selectedScore = 0;
        public double SelectedScore
        {
            get { return selectedScore; }
            set
            {
                selectedScore = value;
                OnPropertyChanged(nameof(SelectedScore));
            }
        }

        private int? mediaListEntryId = 0;
        public int? MediaListEntryId
        {
            get { return mediaListEntryId; }
            set
            {
                mediaListEntryId = value;
                OnPropertyChanged(nameof(MediaListEntryId));
            }
        }
    }
}
