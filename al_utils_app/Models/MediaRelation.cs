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

        [JsonPropertyName("nodes")]
        public List<MediaDetails> Nodes
        {
            get { return Nodes; }
            set
            {
                // map so media and character use same view
                List<MediaEdge> x = new List<MediaEdge>();
                foreach (var v in value)
                {
                    var e = new MediaEdge();
                    e.Node = v;
                    x.Add(e);
                }
                Edge = x;
            }
        }
    }
}
