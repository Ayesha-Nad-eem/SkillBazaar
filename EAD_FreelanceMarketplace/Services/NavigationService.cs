using System;

namespace EAD_FreelanceMarketplace.Services
{
    public static class NavigationService
    {
        public static Action<object> Navigate { get; set; }
    }
}
