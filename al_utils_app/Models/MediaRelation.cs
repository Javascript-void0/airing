using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace al_utils_app.Models
{
    public class MediaRelation
    {
        [JsonPropertyName("edges")]
        public List<MediaEdge> Edge { get; set; }
    }
}
