using System.Collections.Generic;
using System.Threading.Tasks;
using SoficoGestionDesEngagements.Models;


namespace SoficoGestionDesEngagements.Services
{
    public interface IDataService
    {
        Task<List<Engagement>> GetAllEngagementsAsync();
        Task<Engagement> GetEngagementAsync(string numero);
        Task AddEngagementAsync(Engagement engagement);
        Task UpdateEngagementAsync(Engagement engagement);
        Task DeleteEngagementAsync(string numero);
        Task<bool> HasFacturesAsync(string numeroEngagement);
        Task<List<string>> SearchFournisseursAsync(string searchTerm);
        //Task<Fournisseur> GetFournisseurAsync(string id);
        int GetNextEngagementNumber(int year);
    }
}
