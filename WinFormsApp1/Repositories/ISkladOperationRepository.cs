using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface ISkladOperationRepository
    {
        void Add(SkladOperation operation);
        IEnumerable<SkladOperation> GetAll();
    }
}