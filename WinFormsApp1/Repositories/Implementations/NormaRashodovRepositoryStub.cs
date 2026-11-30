using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class NormaRashodovRepositoryStub : INormaRashodovRepository
    {
        public void Add(NormaRashodov norma) { }
        public IEnumerable<NormaRashodov> GetAll() => System.Array.Empty<NormaRashodov>();
        public IEnumerable<NormaRashodov> GetByProductId(int productId) => System.Array.Empty<NormaRashodov>();
    }
}
