using InventoryManagement.Services.Models.Partner;
using InventoryManagement.Web.Models.Partner;

namespace InventoryManagement.Web.Mappings
{
    public static class PartnerMapping
    {
        public static CreatePartnerRequest MaptToPartnerRequest(this CreateViewModel request)
        {
            return new CreatePartnerRequest
            {
                CodParc = request.CodParc,
                NameParc = request.NameParc,
                RazaoSocial = request.RazaoSocial,
                TypePerson = request.TypePerson,
                Phone = request.Phone,
                CpfCnpj = request.CpfCnpj,
                Active = "S",
                DhCad = DateTime.Now
            };
        }

        public static ListViewModel MapToListViewModel(this PartnerResult result)
        {
            return new ListViewModel
            {
                CodParc = result.CodParc,
                NameParc = result.NameParc,
                RazaoSocial = result.RazaoSocial,
                TypePerson = result.TypePerson!,
                Phone = result.Phone,
                CpfCnpj = result.CpfCnpj,
                Active = result.Active!,
                DhCad = result.DhCad,
                Dhalter = result.Dhalter
            };
        }

        public static EditViewModel MapToEditViewModel(this PartnerResult result)
        {
            return new EditViewModel
            {
                CodParc = result.CodParc,
                NameParc = result.NameParc,
                RazaoSocial = result.RazaoSocial,
                TypePerson = result.TypePerson!,
                Phone = result.Phone,
                CpfCnpj = result.CpfCnpj,
                Active = result.Active!,
                DhCad = result.DhCad,
                Dhalter = result.Dhalter
            };
        }

        public static EditPartnerRequest MapToEditPartnerRequest(this EditViewModel request)
        {
            return new EditPartnerRequest
            {
                CodParc = request.CodParc,
                NameParc = request.NameParc,
                RazaoSocial = request.RazaoSocial,
                TypePerson = request.TypePerson,
                Phone = request.Phone,
                CpfCnpj = request.CpfCnpj,
                Active = request.Active
            };
        }
    }
}
