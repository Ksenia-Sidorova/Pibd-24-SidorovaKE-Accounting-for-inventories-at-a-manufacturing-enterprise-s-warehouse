using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface IZaavkaNaZakupkyRepository
    {
        void Add(ZaavkaNaZakupky request);
        IEnumerable<ZaavkaNaZakupky> GetAll();
    }
}
