using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface INormaRashodovRepository
    {
        void Add(NormaRashodov norma);
        IEnumerable<NormaRashodov> GetAll();
        IEnumerable<NormaRashodov> GetByProductId(int productId);
    }
}