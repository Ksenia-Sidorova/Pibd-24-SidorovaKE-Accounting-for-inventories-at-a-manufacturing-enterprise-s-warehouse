using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class ZaavkaNaZakupkyRepositoryStub : IZaavkaNaZakupkyRepository
    {
        public void Add(ZaavkaNaZakupky request) { }
        public IEnumerable<ZaavkaNaZakupky> GetAll() => System.Array.Empty<ZaavkaNaZakupky>();
    }
}
