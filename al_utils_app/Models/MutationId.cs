using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace al_utils_app.Models
{
    internal class MutationId
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }
}
