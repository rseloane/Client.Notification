using Client.Library.Entities;
using TableDependency.SqlClient;
using TableDependency.SqlClient.Base.Enums;
namespace Client.SignalRServer.Realtime
{
    internal class SubscribeClientTableDependency : ISubscribeClientTableDependency
    {
        SqlTableDependency<Users> tableDependency;
        UpdateFeedsHub _updateFeedsHub;
        ILogger<SubscribeClientTableDependency> _logger;
        public SubscribeClientTableDependency(ILogger<SubscribeClientTableDependency> logger,
            UpdateFeedsHub updateFeedsHub)
        {
            _logger = logger;
            _updateFeedsHub = updateFeedsHub;
        }
        public void SubscribeTableDependency(string connectionString)
        {
            tableDependency = new SqlTableDependency<Users>(connectionString);
            tableDependency.OnChanged += TableDependency_OnChanged;
            tableDependency.OnError += TableDependency_OnError;
            tableDependency.Start();
        }

        private async void TableDependency_OnChanged(object sender, TableDependency.SqlClient.Base.EventArgs.RecordChangedEventArgs<Users> e)
        {
            try
            {
                if (e.ChangeType != ChangeType.None)
                {
                    await _updateFeedsHub.SendClients();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "informations error from db envent");
            }

        }

        private void TableDependency_OnError(object sender, TableDependency.SqlClient.Base.EventArgs.ErrorEventArgs e)
        {
            Console.WriteLine($"{nameof(Users)} SqlTableDependency error: {e.Error.Message}");
        }
    }
}
