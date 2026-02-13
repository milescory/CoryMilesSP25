using CoryMilesSP25.data;
using CoryMilesSP25.data.entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CoryMilesSP25.Pages
{
    public class ProductPageModel : PageModel
    {
        [BindProperty]
        public int FilterTypeID { get; set; }
        [BindProperty]
        public int FilterColorID { get; set; }
        [BindProperty]
        public int FilterSizeID { get; set; }
        public SelectList ListOfClothingType { get; set; }
   
        public IList<ClothingColor> ListOfClothingColor { get; set; }
        public SelectList ListOfClothingSize { get; set; }

        public List<viewProduct> Products { get; set; } = new List<viewProduct>();

        


        //Nead a readonly variable to be the same name as whatever you called you DbContext class.
        private readonly MyApplicationDbContext _myApplicationDbContext;


        
        //The following code injects out database context into our razor page model. 
        public ProductPageModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }

        

        public MyApplicationDbContext Get_myApplicationDbContext()
        {
            return _myApplicationDbContext;
        }

        public IActionResult OnGet()
        {
            ListOfClothingType = new SelectList(_myApplicationDbContext.ClothingType, "TypeID", "ClothingTypeName");
            ListOfClothingColor = _myApplicationDbContext.ClothingColor.ToList();
            ListOfClothingSize = new SelectList(_myApplicationDbContext.ClothingSize, "SizeID", "SizeName");

            Products = _myApplicationDbContext.viewProduct.ToList();

            return Page();
        }

        public IActionResult OnPostFilter() 
        {
            ListOfClothingType = new SelectList(_myApplicationDbContext.ClothingType, "TypeID", "ClothingTypeName");
            ListOfClothingColor = _myApplicationDbContext.ClothingColor.ToList();
            ListOfClothingSize = new SelectList(_myApplicationDbContext.ClothingSize, "SizeID", "SizeName");


            //Determine if the user selected anything from filter and use a WHERE clause

            //Create variablee called query

            var query = _myApplicationDbContext.viewProduct.AsQueryable();

            if (FilterTypeID !=  0)
            {
                query = query.Where(x => x.TypeID == FilterTypeID);
            }

            if (FilterColorID != 0)
            {
                query = query.Where(x => x.ColorID == FilterColorID);
            }

            if (FilterSizeID != 0)
            {
                query = query.Where(x => x.SizeID == FilterSizeID);
            }


            Products = query.ToList();

            return Page();
        }
    }
}
