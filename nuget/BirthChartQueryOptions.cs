using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.BirthChart
{
    /// <summary>
    /// Query options for the Birth Chart API
    /// </summary>
    public class BirthChartQueryOptions
    {
        /// <summary>
        /// The birth date (YYYY-MM-DD or MM-DD-YYYY; DD/MM/YYYY when the day is over 12 and month names such as June 15, 1990 also work), between 1700 and 2200
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// The local birth time: 24-hour HH:mm (09:05), H:mm (9:05), HH:mm:ss (seconds are ignored) or 12-hour (9:05 PM)
        /// </summary>
        [JsonProperty("time")]
        public string Time { get; set; }

        /// <summary>
        /// The latitude of the birthplace
        /// </summary>
        [JsonProperty("lat")]
        public double Lat { get; set; }

        /// <summary>
        /// The longitude of the birthplace (east positive)
        /// </summary>
        [JsonProperty("lon")]
        public double Lon { get; set; }

        /// <summary>
        /// An IANA timezone name (America/New_York) or a UTC offset (+05:30, -0400 or UTC+05:30). Looked up from the coordinates when omitted
        /// </summary>
        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        /// <summary>
        /// The house system to use
        /// </summary>
        [JsonProperty("houseSystem")]
        public string HouseSystem { get; set; }
    }
}
