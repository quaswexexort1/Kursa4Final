using Kursa4API.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Services
{
    public class KnigiVNalichiiService : IService<KnigiVnalichii>
    {
        private readonly KursovayaaContext db;
        public KnigiVNalichiiService(KursovayaaContext _db) => this.db = _db;
        public async Task<IEnumerable<KnigiVnalichii>> GetAll()
        {
            return await db.KnigiVnalichiis.ToListAsync();
        }
        public async Task<KnigiVnalichii> GetById(int id)
        {
            return await db.KnigiVnalichiis.FindAsync(id);
        }
        public async Task Create(KnigiVnalichii entity)
        {
            db.KnigiVnalichiis.Add(entity);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var knig = await db.KnigiVnalichiis.FindAsync(id);
            if (knig != null)
            {
                db.KnigiVnalichiis.Remove(knig);
                await db.SaveChangesAsync();
            }
        }
        public async Task Update(KnigiVnalichii entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.KnigiVnalichiis.Update(entity);
            await db.SaveChangesAsync();
        }
    }
}