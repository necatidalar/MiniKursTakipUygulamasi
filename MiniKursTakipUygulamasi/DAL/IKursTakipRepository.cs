using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi.DAL
{
    public interface IKursTakipRepository
    {
        UygulamaVerisi Load();
        void Save(UygulamaVerisi veri);
    }
}
