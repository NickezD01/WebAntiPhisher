//using AntiPhisher.Application.Request.Auth;
//using AntiPhisher.Application.Request.Campaign;
//using AntiPhisher.Application.Request.Category;
//using AntiPhisher.Application.Request.Company;
//using AntiPhisher.Application.Request.Notification;
//using AntiPhisher.Application.Request.Payment;
//using AntiPhisher.Application.Request.Role;
//using AntiPhisher.Application.Request.Scenario;
//using AntiPhisher.Application.Request.Subscription;
//using AntiPhisher.Application.Request.Team;
using AntiPhisher.Application.Request.User;
using AntiPhisher.Application.Request.UserAccount;
using AntiPhisher.Application.Response.Role;

//using AntiPhisher.Application.Response.Auth;
//using AntiPhisher.Application.Response.Campaign;
//using AntiPhisher.Application.Response.Category;
//using AntiPhisher.Application.Response.Company;
//using AntiPhisher.Application.Response.Notification;
//using AntiPhisher.Application.Response.Payment;
//using AntiPhisher.Application.Response.Role;
//using AntiPhisher.Application.Response.Scenario;
//using AntiPhisher.Application.Response.Subscription;
//using AntiPhisher.Application.Response.Team;
//using AntiPhisher.Application.Response.User;
using AntiPhisher.Application.Response.UserAccount;
using AntiPhisher.Domain.Models;
using AutoMapper;

namespace AntiPhisher.Application.MyMapper
{
    public class MapperConfigurationsProfile : Profile
    {
        public MapperConfigurationsProfile()
        {
            // =========================================================
            // USER
            // =========================================================

            CreateMap<Role, RoleResponse>()
                .ForMember(dest => dest.RoleId,
                    opt => opt.MapFrom(src => src.RoleId))
                .ForMember(dest => dest.RoleName,
                    opt => opt.MapFrom(src => src.RoleName));

            CreateMap<User, UserProfileResponse>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Role,
                    opt => opt.MapFrom(src => src.Role));

            CreateMap<User, AccountResponse>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Role,
                    opt => opt.MapFrom(src => src.Role));

            //// =========================================================
            //// ROLE
            //// =========================================================

            //CreateMap<RoleRequest, Role>();

            //CreateMap<Role, RoleResponse>();

            //// =========================================================
            //// COMPANY
            //// =========================================================

            //CreateMap<CompanyRequest, Company>();

            //CreateMap<Company, CompanyResponse>();

            //// =========================================================
            //// CATEGORY
            //// =========================================================

            //CreateMap<CategoryRequest, Category>();

            //CreateMap<Category, CategoryResponse>();

            //// =========================================================
            //// DIFFICULTY LEVEL
            //// =========================================================

            //CreateMap<DifficultyLevel, DifficultyLevelResponse>();

            //// =========================================================
            //// PHISHING TYPE
            //// =========================================================

            //CreateMap<PhishingType, PhishingTypeResponse>();

            //// =========================================================
            //// SCENARIO
            //// =========================================================

            //CreateMap<ScenarioRequest, Scenario>();

            //CreateMap<Scenario, ScenarioResponse>()
            //    .ForMember(
            //        dest => dest.Category,
            //        opt => opt.MapFrom(src => src.Category)
            //    )
            //    .ForMember(
            //        dest => dest.Difficulty,
            //        opt => opt.MapFrom(src => src.Difficulty)
            //    )
            //    .ForMember(
            //        dest => dest.CreatedByUser,
            //        opt => opt.MapFrom(src => src.CreatedByUser)
            //    )
            //    .ForMember(
            //        dest => dest.PhishingTypes,
            //        opt => opt.MapFrom(src => src.PhishingTypes)
            //    );

            //// =========================================================
            //// CAMPAIGN
            //// =========================================================

            //CreateMap<CampaignRequest, Campaign>();

            //CreateMap<Campaign, CampaignResponse>()
            //    .ForMember(
            //        dest => dest.Company,
            //        opt => opt.MapFrom(src => src.Company)
            //    )
            //    .ForMember(
            //        dest => dest.CreatedByUser,
            //        opt => opt.MapFrom(src => src.CreatedByUser)
            //    )
            //    .ForMember(
            //        dest => dest.CampaignScenarios,
            //        opt => opt.MapFrom(src => src.CampaignScenarios)
            //    );

            //// =========================================================
            //// CAMPAIGN SCENARIO
            //// =========================================================

            //CreateMap<CampaignScenarioRequest, CampaignScenario>();

            //CreateMap<CampaignScenario, CampaignScenarioResponse>()
            //    .ForMember(
            //        dest => dest.Scenario,
            //        opt => opt.MapFrom(src => src.Scenario)
            //    );

            //// =========================================================
            //// CAMPAIGN USER ASSIGNMENT
            //// =========================================================

            //CreateMap<CampaignUserAssignmentRequest,
            //    CampaignUserAssignment>();

            //CreateMap<CampaignUserAssignment,
            //    CampaignUserAssignmentResponse>()
            //    .ForMember(
            //        dest => dest.User,
            //        opt => opt.MapFrom(src => src.User)
            //    )
            //    .ForMember(
            //        dest => dest.AssignedByUser,
            //        opt => opt.MapFrom(
            //            src => src.AssignedByNavigation
            //        )
            //    );

            //// =========================================================
            //// CAMPAIGN TEAM ASSIGNMENT
            //// =========================================================

            //CreateMap<CampaignTeamAssignmentRequest,
            //    CampaignTeamAssignment>();

            //CreateMap<CampaignTeamAssignment,
            //    CampaignTeamAssignmentResponse>()
            //    .ForMember(
            //        dest => dest.Team,
            //        opt => opt.MapFrom(src => src.Team)
            //    )
            //    .ForMember(
            //        dest => dest.AssignedByUser,
            //        opt => opt.MapFrom(
            //            src => src.AssignedByNavigation
            //        )
            //    );

            //// =========================================================
            //// TEAM
            //// =========================================================

            //CreateMap<TeamRequest, Team>();

            //CreateMap<Team, TeamResponse>()
            //    .ForMember(
            //        dest => dest.Company,
            //        opt => opt.MapFrom(src => src.Company)
            //    )
            //    .ForMember(
            //        dest => dest.Manager,
            //        opt => opt.MapFrom(src => src.Manager)
            //    );

            //// =========================================================
            //// TEAM MEMBER
            //// =========================================================

            //CreateMap<TeamMemberRequest, TeamMember>();

            //CreateMap<TeamMember, TeamMemberResponse>()
            //    .ForMember(
            //        dest => dest.User,
            //        opt => opt.MapFrom(src => src.User)
            //    )
            //    .ForMember(
            //        dest => dest.Team,
            //        opt => opt.MapFrom(src => src.Team)
            //    );

            //// =========================================================
            //// USER ATTEMPT
            //// =========================================================

            //CreateMap<UserAttemptRequest, UserAttempt>();

            //CreateMap<UserAttempt, UserAttemptResponse>()
            //    .ForMember(
            //        dest => dest.User,
            //        opt => opt.MapFrom(src => src.User)
            //    )
            //    .ForMember(
            //        dest => dest.Scenario,
            //        opt => opt.MapFrom(src => src.Scenario)
            //    )
            //    .ForMember(
            //        dest => dest.Campaign,
            //        opt => opt.MapFrom(src => src.Campaign)
            //    );

            //// =========================================================
            //// AI FEEDBACK
            //// =========================================================

            //CreateMap<AIFeedbackRequest, AIFeedback>();

            //CreateMap<AIFeedback, AIFeedbackResponse>();

            //// =========================================================
            //// NOTIFICATION
            //// =========================================================

            //CreateMap<NotificationRequest, Notification>();

            //CreateMap<Notification, NotificationResponse>()
            //    .ForMember(
            //        dest => dest.User,
            //        opt => opt.MapFrom(src => src.User)
            //    );

            //// =========================================================
            //// LOGIN HISTORY
            //// =========================================================

            //CreateMap<LoginHistory, LoginHistoryResponse>()
            //    .ForMember(
            //        dest => dest.User,
            //        opt => opt.MapFrom(src => src.User)
            //    );

            //// =========================================================
            //// REFRESH TOKEN
            //// =========================================================

            //CreateMap<RefreshToken, RefreshTokenResponse>();

            //// =========================================================
            //// EMAIL VERIFICATION
            //// =========================================================

            //CreateMap<EmailVerification, EmailVerificationResponse>();

            //// =========================================================
            //// SUBSCRIPTION PLAN
            //// =========================================================

            //CreateMap<SubscriptionPlanRequest, SubscriptionPlan>();

            //CreateMap<SubscriptionPlan,
            //    SubscriptionPlanResponse>();

            //// =========================================================
            //// SUBSCRIPTION
            //// =========================================================

            //CreateMap<SubscriptionRequest, Subscription>();

            //CreateMap<Subscription, SubscriptionResponse>()
            //    .ForMember(
            //        dest => dest.Account,
            //        opt => opt.MapFrom(src => src.Account)
            //    )
            //    .ForMember(
            //        dest => dest.SubscriptionPlan,
            //        opt => opt.MapFrom(
            //            src => src.SubscriptionPlans
            //        )
            //    );

            //// =========================================================
            //// ORDER
            //// =========================================================

            //CreateMap<OrderRequest, Order>();

            //CreateMap<Order, OrderResponse>()
            //    .ForMember(
            //        dest => dest.User,
            //        opt => opt.MapFrom(src => src.UserAccount)
            //    )
            //    .ForMember(
            //        dest => dest.Subscription,
            //        opt => opt.MapFrom(src => src.Subscription)
            //    )
            //    .ForMember(
            //        dest => dest.Payments,
            //        opt => opt.MapFrom(src => src.Payments)
            //    );

            //// =========================================================
            //// PAYMENT
            //// =========================================================

            //CreateMap<PaymentRequest, Payment>();

            //CreateMap<Payment, PaymentResponse>()
            //    .ForMember(
            //        dest => dest.Order,
            //        opt => opt.MapFrom(src => src.Order)
            //    );

            //// =========================================================
            //// VIEW
            //// =========================================================

            //CreateMap<vw_UserAttemptHistory,
            //    UserAttemptHistoryResponse>();
        }
    }
}