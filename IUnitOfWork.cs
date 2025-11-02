namespace isgasoir
{
    public interface IUnitOfWork:IDisposable
    {
        IBaseRepository<Studant,long> studantRepository { get; }
        IBaseRepository<Product,long> productRepository { get; }
        IBaseRepository<Semestre, long> semestreRepository { get; }
        IBaseRepository<Module, long> moduleRepository { get; }
        IBaseRepository<Filiere, long> filiereRepository { get; }
        IBaseRepository<Chapitre, long> chapitreRepository { get; }

        // Property names with proper casing for consistency
        IBaseRepository<Studant, long> StudantRepository { get; }
        IBaseRepository<Product, long> ProductRepository { get; }
        IBaseRepository<Semestre, long> SemestreRepository { get; }
        IBaseRepository<Module, long> ModuleRepository { get; }
        IBaseRepository<Filiere, long> FiliereRepository { get; }
        IBaseRepository<Chapitre, long> ChapitreRepository { get; }

        int complete();
        Task<int> SaveAsync();
    }
}
