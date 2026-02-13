using Microsoft.AspNetCore.Mvc;
using MVC_Practica.Services.Interfaces;
using MVC_Practica.ViewModels;
using Newtonsoft.Json;

namespace MVC_Practica.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly IlayoutService _layoutService;
        private readonly IHttpContextAccessor _httpContext;
        public HeaderViewComponent(IlayoutService layoutService,
                                   IHttpContextAccessor httpContext)
        {
            _layoutService = layoutService;
            _httpContext = httpContext;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await Task.FromResult(View(new HeaderVm
            {
                Settings = await _layoutService.GetAllSettingAsync(),
                BasketCount = GetBasketCount()
            }));
        }

        private int GetBasketCount()
        {
            List<BasketVm> basket;

            if (_httpContext.HttpContext.Request.Cookies["basket"] != null)
            {
                basket = JsonConvert.DeserializeObject<List<BasketVm>>(_httpContext.HttpContext.Request.Cookies["basket"]);
            }
            else
            {
                basket = new List<BasketVm>();
            }
            return basket.Sum(m=>m.WorkCount);
        }
    } 
}
