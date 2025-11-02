namespace isgasoir
{
    public class Semestre
    {
        long id;
        string name;

        List<Module>? modules;
        Filiere? filiere;

        public long Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        
        public List<Module>? Modules { get => modules; set => modules = value; }
        public Filiere? Filiere { get => filiere; set => filiere = value; }
    }
}
