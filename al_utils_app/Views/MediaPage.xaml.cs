using al_utils_app.Models;
using al_utils_app.ViewModels;
using Rg.Plugins.Popup.Exceptions;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace al_utils_app.Views
{
    public partial class MediaPage : TabbedPage
    {
        private int mediaId;
        private MediaPageViewModel viewModel;
        private MediaListEntryPopup mediaListEntryPopup;

        internal MediaPage(int mediaId, TypeEnum.Type type)
        {
            this.mediaId = mediaId;
            InitializeComponent();
            viewModel = new MediaPageViewModel(mediaId);
            BindingContext = viewModel;

            backIcon.Source = ImageSource.FromResource("al_utils_app.Images.arrow-left.png");
            menuIcon.Source = ImageSource.FromResource("al_utils_app.Images.menu.png");

            switch (type)
            {
                case TypeEnum.Type.Anime:
                    viewModel.FillData(type);
                    mangaDiv.IsVisible = false;
                    mangaChapter.IsVisible = false;
                    mangaVolumes.IsVisible = false;
                    break;
                case TypeEnum.Type.Manga:
                    viewModel.FillData(type);
                    animeDuration.IsVisible = false;
                    animeEpisodes.IsVisible = false;
                    animeSeason.IsVisible = false;
                    break;
                case TypeEnum.Type.Character:
                    viewModel.FillCharacterData();
                    stats.IsVisible = false;
                    info.IsVisible = false;
                    characterInfo.IsVisible = true;
                    this.Children.Remove(charactersTab);
                    fab.IsVisible = false;
                    break;
                default:
                    viewModel.FillData(type);
                    break;
            }

            mediaListEntryPopup = new MediaListEntryPopup(viewModel);
        }
        private async void backIcon_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void cover_Clicked(object sender, EventArgs e)
        {
            ImageSource imageSource = ((ImageButton)sender).Source;
            await Navigation.PushAsync(new ImagePage(imageSource));
        }

        private void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            var title = ((Label)sender).Text;
            Clipboard.SetTextAsync(title);
        }

        private async void CharacterTapped(object sender, EventArgs e)
        {
            var id = (int)((TappedEventArgs)e).Parameter;
            await Navigation.PushAsync(new MediaPage(id, TypeEnum.Type.Character));
        }

        private async void RelatedTapped(object sender, EventArgs e)
        {
            var (id, type) = ((int,TypeEnum.Type))((TappedEventArgs)e).Parameter;
            await Navigation.PushAsync(new MediaPage(id, type));
        }

        private async void menuIcon_Clicked(object sender, EventArgs e)
        {
            var result = await DisplayActionSheet("Options", "Cancel", null, "Copy Link", "Open in WebView");
            switch (result)
            {
                case "Cancel":
                    break;
                case "Copy Link":
                    await Clipboard.SetTextAsync(viewModel.SiteUrl);
                    break;
                case "Open in WebView":
                    await Navigation.PushAsync(new WebViewPage(viewModel.SiteUrl));
                    break;
            }
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                //Navigation.PushAsync(new MediaListEntryPopup(viewModel)); // hot reload page
                await PopupNavigation.Instance.PushAsync(mediaListEntryPopup);
            }
            catch (RGPageInvalidException ex)
            {
                Debug.WriteLine(ex);
            }
        }
    }
}
