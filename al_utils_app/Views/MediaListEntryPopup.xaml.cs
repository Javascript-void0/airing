using al_utils_app.Models;
using al_utils_app.ViewModels;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace al_utils_app.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MediaListEntryPopup : Rg.Plugins.Popup.Pages.PopupPage
    {
        MediaPageViewModel viewModel;
        bool inLibrary;
        public MediaListEntryPopup(MediaPageViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = viewModel;

            inLibrary = viewModel.MediaListEntryId == 0;
            if (!inLibrary)
                heading.Text = "Add to Library";

            // initialize status to be current for entries not in library
            if (viewModel.SelectedListStatus == null)
                viewModel.SelectedListStatus = "CURRENT";
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            const double step = 0.5;
            scoreSlider.Value = Math.Round(e.NewValue / step) * step;
        }

        private async void saveButton_Clicked(object sender, EventArgs e)
        {
            var query = $@"mutation SaveMedia(
  $mediaId: Int,
  $status: MediaListStatus,
  $progress: Int,
  $score: Float){{
  SaveMediaListEntry(
    mediaId: $mediaId, 
    status: $status, 
    progress: $progress
    score: $score){{
    id
  }}
}}";

            var progress = viewModel.SelectedProgress;
            var status = viewModel.SelectedListStatus;
            var score = viewModel.SelectedScore;
            Response? r = await Request.RequestDataAsync(query, 
                Request.BuildVariables(
                    mediaId: viewModel.Id,
                    progress: progress,
                    status: status,
                    score: score
                ), needAuth: true);
            if (r == null)
            {
                Debug.WriteLine("Error: List Entry not saved");
                DependencyService.Get<IToast>().Show("Error: List Entry not saved");
                return;
            }

            viewModel.MediaListEntryId = r.Data.SaveMediaListEntry.Id;
            viewModel.Progress = viewModel.SelectedProgress;
            viewModel.Score = viewModel.SelectedScore;
            viewModel.Status = viewModel.SelectedListStatus;

            // update main menu
            await App.mainPageViewModel.LoadData();

            // close menu
            await PopupNavigation.Instance.PopAsync();
        }

        private async void deleteButton_Clicked(object sender, EventArgs e)
        {
            var query = $@"mutation ($id: Int) {{
  DeleteMediaListEntry (id: $id) {{
    deleted
  }}
}}";
            Response? r = await Request.RequestDataAsync(query, Request.BuildVariables(id: viewModel.MediaListEntryId), needAuth: true);
            if (r == null)
            {
                Debug.WriteLine("Error: List Entry not deleted");
                DependencyService.Get<IToast>().Show("Error: List Entry not deleted");
            }

            // update main menu
            await App.mainPageViewModel.LoadData();
            
            // close menu
            await PopupNavigation.Instance.PopAsync();
        }
    }
}