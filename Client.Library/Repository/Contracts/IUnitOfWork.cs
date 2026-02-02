using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Repository.Contracts
{
    public interface IUnitOfWork
    {
        int Complete();
        void Dispose();
    }
}
