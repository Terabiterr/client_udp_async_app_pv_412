using client_udp_async_app.Models;
using System.Collections.Generic;

namespace client_udp_async_app.Services
{
    public interface IHistoryService
    {
        void CreateHistoryAsync(History history);
        History GetHistoryByIdAsync(int id);
        IEnumerable<History> GetHistoriesAsync();
        void UpdateHistoryAsync(int id, History history);
        void DeleteHistoryByIdAsync(int id);
    }
    public class HistoryService : IHistoryService
    {
        public void CreateHistoryAsync(History history)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteHistoryByIdAsync(int id)
        {
            throw new System.NotImplementedException();
        }

        public IEnumerable<History> GetHistoriesAsync()
        {
            throw new System.NotImplementedException();
        }

        public History GetHistoryByIdAsync(int id)
        {
            throw new System.NotImplementedException();
        }

        public void UpdateHistoryAsync(int id, History history)
        {
            throw new System.NotImplementedException();
        }
    }
}
