using al_utils_app.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xamarin.Forms;

namespace al_utils_app.Models
{
    internal class ResponseData
    {
        //[JsonPropertyName("page0")]
        [JsonExtensionData]
        public Dictionary<string, object> Pages { get; set; }
        [JsonPropertyName("Page")] // single page
        public ResponsePage Page { get; set; }

        [JsonPropertyName("User")]
        public User User { get; set; }
        public override string ToString()
        {
            return "data";
        }

        [JsonPropertyName("Media")]
        public MediaDetails Media { get; set; }

        [JsonPropertyName("Viewer")]
        public Viewer Viewer { get; set; }

        [JsonPropertyName("DeleteActivity")]
        public DeleteMutation DeleteActivity { get; set; }

        [JsonPropertyName("DeleteMediaListEntry")]
        public DeleteMutation DeleteMediaListEntry { get; set; }

        [JsonPropertyName("SaveMediaListEntry")]
        public MutationId SaveMediaListEntry { get; set; }

        [JsonPropertyName("Character")]
        public Character Character { get; set; }

        [JsonPropertyName("MediaListCollection")]
        public MediaListCollection MediaListCollection { get; set; }
    }
}