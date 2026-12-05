
using InventoryManagement.Repositories.Entities;
using InventoryManagement.Services.Models.Partner;

namespace InventoryManagement.Services.Mappings
{
    public static class PartnerMapping
    {
        public static Partner MapToPartner(this CreatePartnerRequest request)
        {
            return new Partner
            {
                CodParc = request.CodParc,
                NameParc = request.NameParc.ToUpper(),
                RazaoSocial = request.RazaoSocial?.ToUpper(),
                TypePerson = request.TypePerson.ToUpper(),
                Phone = request.Phone,
                CpfCnpj = request.CpfCnpj,
                Active = "S".ToUpper(),
                DhCad = DateTime.Now
            };
        }

        public static PartnerResult MapToPartnerResult(this Partner result)
        {
            return new PartnerResult
            {
                CodParc = result.CodParc,
                NameParc = result.NameParc,
                RazaoSocial = result.RazaoSocial,
                TypePerson = result.TypePerson,
                Phone = result.Phone,
                CpfCnpj = result.CpfCnpj,
                Active = result.Active,
                DhCad = result.DhCad,
                Dhalter = result.Dhalter
            };
        }

        public static Partner MaptToPartner(this EditPartnerRequest request)
        {
            return new Partner
            {
                CodParc = request.CodParc,
                NameParc = request.NameParc.ToUpper(),
                RazaoSocial = request.RazaoSocial?.ToUpper(),
                TypePerson = request.TypePerson,
                Phone = request.Phone,
                CpfCnpj = request.CpfCnpj,
                Active = request.Active,
                DhCad = DateTime.Now //(Não é utilizado na repository)
            };
        }
    }
}
