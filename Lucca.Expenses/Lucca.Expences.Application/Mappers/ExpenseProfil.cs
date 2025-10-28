using AutoMapper;
using Lucca.Expences.Application.Dtos;
using Lucca.Expences.Domain.Entities;

namespace Lucca.Expences.Application.Mappers
{
    public class ExpenseProfil : Profile
    {
        public ExpenseProfil()
        {
            CreateMap<CreateExpenseDto, Expense>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CodeCurrency, opt => opt.MapFrom(src => src.CodeCurrency));

            CreateMap<Expense, ExpenseDto>()
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
                .ForMember(dest => dest.CodeCurrency, opt => opt.MapFrom(src => src.CodeCurrency));

            CreateMap<Expense, CreationExpenseResultDto>()
                .ForMember(dest => dest.ExpenseId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId));
        }
    }
}
