using AutoMapper;
using CF.TransactionServer.Domain.Entities;
using TestPlugin.PickUP;

namespace CF.TransactionServer.Api.Models.Mapping
{
    /// <summary>
    /// The mapping profile.
    /// </summary>
    public class MappingProfile : Profile
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="MappingProfile"/> class.
        /// </summary>
        public MappingProfile() 
        {
            // Orders Model
            CreateMap<OrderEntity, OrderModel>();
            CreateMap<OrderModel, OrderEntity>();

            // Orders Model
            CreateMap<TransactionsReportRowModel, CardPaymentTransactionsReportRowModel>()
                .ForMember(dest => dest.DeliveredTransactions, opt => opt.MapFrom(
                    src => src.TotalDeliveredTransactions))
                .ForMember(dest => dest.CollectedByCardInTotal, opt => opt.MapFrom(
                    src => src.CollectedByCard));
            CreateMap<CardPaymentTransactionsReportRowModel, TransactionsReportRowModel>();

            // Orders cash out Model
            CreateMap<OrderImbalanceEntity, OrderImbalance>();
            CreateMap<OrderImbalance, OrderImbalanceEntity>();

            // Orders cash in Model
            CreateMap<CashInEntity, CashInModel>();
            CreateMap<CashInModel, CashInEntity>();

            // Orders imbalance Model
            CreateMap<CashOutEntity, CashOutModel>();
            CreateMap<CashOutModel, CashOutEntity>();

            // Orders payment type Model
            CreateMap<OrderPaymentTypeEntity, OrderPaymentTypeModel>();
            CreateMap<OrderPaymentTypeModel, OrderPaymentTypeEntity>();
        }
    }
}
