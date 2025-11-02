namespace isgasoir
{
    public class UnitOfWork : IUnitOfWork
    {
        public readonly ApplicationContext context;

        public IBaseRepository<Studant, long> studantRepository { get; private set; }

        public IBaseRepository<Product, long> productRepository { get; private set; }
        public IBaseRepository<Module, long> moduleRepository { get; private set; }
        public IBaseRepository<Semestre, long> semestreRepository { get; private set; }
        public IBaseRepository<Filiere, long> filiereRepository { get; private set; }
        public IBaseRepository<Chapitre, long> chapitreRepository { get; private set; }

        // Properly cased properties
        public IBaseRepository<Studant, long> StudantRepository => studantRepository;
        public IBaseRepository<Product, long> ProductRepository => productRepository;
        public IBaseRepository<Module, long> ModuleRepository => moduleRepository;
        public IBaseRepository<Semestre, long> SemestreRepository => semestreRepository;
        public IBaseRepository<Filiere, long> FiliereRepository => filiereRepository;
        public IBaseRepository<Chapitre, long> ChapitreRepository => chapitreRepository;

        public UnitOfWork(ApplicationContext context)
        {
            this.context = context;
    
            studantRepository= new BaseRepository<Studant,long>(context);
            productRepository = new BaseRepository<Product,long>(context);
            moduleRepository = new BaseRepository<Module, long>(context);
            semestreRepository = new BaseRepository<Semestre, long>(context);
            filiereRepository = new BaseRepository<Filiere, long>(context);
            chapitreRepository = new BaseRepository<Chapitre, long>(context);
        }

        public int complete()
        {
            return context.SaveChanges();
        }

        public async Task<int> SaveAsync()
        {
            return await context.SaveChangesAsync();
        }

        public  void Dispose()
        {
            context.Dispose();
        }
    }
}
