using System;
using System.Text.Json.Serialization;

namespace Cryville.EEW.MangxuProjectAPI.Model {
	public record CeicRaw(
		[property: JsonPropertyName("depth")] int Depth,
		[property: JsonPropertyName("determination_type")] string DeterminationType,
		[property: JsonPropertyName("event_id")] string EventId,
		[property: JsonPropertyName("intensity")] string Intensity,
		[property: JsonPropertyName("latitude")] float Latitude,
		[property: JsonPropertyName("loc_name")] string LocName,
		[property: JsonPropertyName("longitude")] float Longitude,
		[property: JsonPropertyName("mag")] float Mag,
		[property: JsonPropertyName("otime")] DateTime Otime,
		[property: JsonPropertyName("report_time")] DateTime ReportTime,
		[property: JsonPropertyName("source")] string Source
	);
}
