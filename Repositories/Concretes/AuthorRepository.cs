using CoreCQRS_0.Models.ContextClasses;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;

namespace CoreCQRS_0.Repositories.Concretes
{
    public class AuthorRepository(MyContext context) : BaseRepository<Author>(context), IAuthorRepository
    {
    }
}
