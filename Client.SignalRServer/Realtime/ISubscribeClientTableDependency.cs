using System;
using System.Collections.Generic;
using System.Text;

namespace Client.SignalRServer.Realtime
{
    public interface ISubscribeClientTableDependency
    {
        void SubscribeTableDependency(string connectionString);
    }
}
