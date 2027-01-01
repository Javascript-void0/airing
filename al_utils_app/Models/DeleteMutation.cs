using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace al_utils_app.Models
{
    internal class DeleteMutation
    {
        [JsonPropertyName("deleted")]
        public bool Deleted { get; set; }
    }
}
