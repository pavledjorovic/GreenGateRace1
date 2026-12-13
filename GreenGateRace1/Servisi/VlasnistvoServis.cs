using PristupPodacima.JedinicaPosla;
using System.Security.Claims;

namespace GreenGateRace1.Servisi
{
    public class VlasnistvoServis
    {
        private readonly IJedinicaPosla jedinicaPosla;
        public VlasnistvoServis(IJedinicaPosla jedinicaPosla)
        {
            this.jedinicaPosla = jedinicaPosla;
        }
        public bool MozeUpravljati(int dogadjajId, ClaimsPrincipal korisnik)
        {
            //admin sme 
            if (korisnik.IsInRole("Admin"))
                return true;

            //Id prijavljenog korisnika iz kolacica 
            string? korisnikId = korisnik.FindFirstValue(ClaimTypes.NameIdentifier);
            if (korisnikId == null)
                return false;

            //organizator sme događaje koje je on kreirao
            return jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Any(d => d.DogadjajID == dogadjajId && d.OrganizatorID == korisnikId);
        }
    }
}
