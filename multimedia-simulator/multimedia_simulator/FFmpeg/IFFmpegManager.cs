using multimedia_simulator.DTOs;

namespace multimedia_simulator.Interfaces
{
    public interface IFFmpegManager
    {
        public Task<StreamTimesDTO> GetStreamTimesAsync(string streamId);
        public Task<int> StartStreamAsync(string streamId);
        public Task StopStreamAsync(string streamId);
        public bool IsStreamRunning(string streamId);
        public List<string> GetRunningStreams();
        public Task KillAllRunningStreams();
    }
}