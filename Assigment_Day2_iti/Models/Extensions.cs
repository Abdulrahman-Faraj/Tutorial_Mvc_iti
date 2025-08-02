using System.Drawing;
using System.Threading.Tasks;

namespace Assigment_Day2_iti.Models
{
    public static class Extensions
    {
        public static async Task<IEnumerable<T>> Paginate<T>(this IEnumerable<T> source, int page = 1, int pageSize = 10) where T : class
        {
            if (page <= 0)
            {
                page = 1;
            }
            if (pageSize <= 0)
            {
                pageSize = 10;
            }
            var total = source.Count();
            var pages = (int)Math.Ceiling((decimal)total / pageSize);
            var result =  source.Skip((page - 1) * 10).Take(pageSize).ToList();
            return result;
        }
    }
}
