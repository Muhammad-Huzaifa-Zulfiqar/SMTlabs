using FormForge.Web.Models;

namespace FormForge.Web.Repositories;

public interface IFormRepository : IRepository<Form>
{
    Task<IEnumerable<Form>> SearchByNameAsync(string term);
}
