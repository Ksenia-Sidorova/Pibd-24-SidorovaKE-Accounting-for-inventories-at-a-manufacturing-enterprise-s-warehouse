using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface IMaterialRepository
    {
        void Add(Material material);
        IEnumerable<Material> GetAll();
        Material GetById(int id);
        void Update(Material material);
        void Delete(int id);
    }
}