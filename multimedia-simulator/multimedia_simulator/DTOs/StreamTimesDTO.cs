using System.Text.Json.Serialization;

namespace multimedia_simulator.DTOs
{
    public class StreamTimesDTO
    {
        public double? VideoSeconds { get; init; }

        // relative to the first video frame, negative when the telemetry starts before it
        public double? FirstTelemetrySeconds { get; init; }
    }

    public class FFprobeOutputDTO
    {
        [JsonPropertyName("streams")]
        public List<FFprobeStreamDTO> Streams { get; init; } = [];
    }

    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public class FFprobeStreamDTO
    {
        [JsonPropertyName("codec_type")]
        public string? CodecType { get; init; }

        [JsonPropertyName("codec_name")]
        public string? CodecName { get; init; }

        [JsonPropertyName("start_time")]
        public double? StartTime { get; init; }

        [JsonPropertyName("duration")]
        public double? Duration { get; init; }
    }
}
