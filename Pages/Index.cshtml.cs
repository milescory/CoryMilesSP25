using CoryMilesSP25.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CoryMilesSP25.Pages
{
    public class IndexModel : PageModel
    {
        private readonly MyApplicationDbContext _myApplicationDbContext;
        //The following code injects out database context into our razor page model. 
        public IndexModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }




        public void OnGet()
        {

        }
    }
}
