using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.USBVendorLookup
{
    /// <summary>
    /// Query options for the USB Vendor Lookup API
    /// </summary>
    public class USBVendorLookupQueryOptions
    {
        /// <summary>
        /// The USB vendor ID in hex (e.g., 05AC for Apple). 0x046D, VID_046D, the Windows USB\VID_046D&PID_C52B form and lsusb 046d:c52b are accepted, and short hex is zero-padded
        /// </summary>
        [JsonProperty("vendorid")]
        public string Vendorid { get; set; }

        /// <summary>
        /// The USB product ID in hex (optional). 0xC52B and PID_C52B are accepted; a product ID inside vendorid is used when this is omitted
        /// </summary>
        [JsonProperty("productid")]
        public string Productid { get; set; }
    }
}
