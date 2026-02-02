using Client.Library.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ClientDatabaseContext _db;
        public IClientRepository _clientRepository { get; }

        public UnitOfWork(ClientDatabaseContext db,
            IClientRepository clientRepository)
        {
            this._db = db;
            this._clientRepository = clientRepository;
        }
        public int Complete()
        {
            return _db.SaveChanges();
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
        }
    }
}
