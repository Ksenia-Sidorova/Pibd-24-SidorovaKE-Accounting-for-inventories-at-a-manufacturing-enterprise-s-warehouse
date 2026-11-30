using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class SkladOperationRepositoryStub : ISkladOperationRepository
    {
        public void Add(SkladOperation operation) { }
        public IEnumerable<SkladOperation> GetAll() => System.Array.Empty<SkladOperation>();
    }
}
