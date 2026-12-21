using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace al_utils_app.Models
{
    internal class MediaListGroup
    {
        // for MediaListCollection - name is user's list status (Planning, Watching)
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("entries")]
        public List<MediaListEntry> Entries { get; set; }
    }
}
