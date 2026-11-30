using System.Collections.Generic;
using WinFormsApp1.Entities;
using WinFormsApp1.Entities.Enums;

namespace WinFormsApp1.Repositories.Implementations
{
    public class MaterialRepositoryStub : IMaterialRepository
    {
        public void Add(Material material) { }
        public void Delete(int id) { }
        public IEnumerable<Material> GetAll() => System.Array.Empty<Material>();
        public Material GetById(int id) => Material.CreateEntity(0, string.Empty, string.Empty, 0, 0, MaterialStatus.None);
        public void Update(Material material) { }
    }
}
