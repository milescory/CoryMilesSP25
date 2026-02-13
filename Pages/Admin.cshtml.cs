using CoryMilesSP25.data;
using CoryMilesSP25.data.entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CoryMilesSP25.Pages
{
    public class AdminModel : PageModel
    {

        [BindProperty]
        public Product NewProduct { get; set; }
        
        [BindProperty]
        [Display(Name = "Product Name")]
        [Required(ErrorMessage = "Please Insert Product Name")]
        public string ProductName { get; set; } = string.Empty;
        
        [BindProperty]
        [Display(Name = "Product Description")]
        [Required(ErrorMessage = "Please Insert Product Description")]
        public string ProductDesc { get; set; } = string.Empty;
        
        [BindProperty]
        [Display(Name = "Clothing Price")]
        [Required(ErrorMessage = "Please Insert Product Price")]
        public decimal ClothingPrice { get; set; }
        
        [BindProperty]
        [Display(Name = "Product Image")]
        [Required(ErrorMessage = "Please Insert Product Image Path")]
        public string ImagePath { get; set; }
        
        [BindProperty]
        [Display(Name = "Product Size")]
        [Required(ErrorMessage = "Please Select Product Size")]
        public int SizeID { get; set; }
        
        [BindProperty]
        [Display(Name = "Product Type")]
        [Required(ErrorMessage = "Please Select Product Type")]
        public int TypeID { get; set; }
        
        [BindProperty]
        [Display(Name = "Product Color")]
        [Required(ErrorMessage = "Please Select Product Color")]
        public int ColorID { get; set; }
        
        public SelectList ListOfClothingColor { get; set; }
        
        public SelectList ListOfClothingType { get; set; }
        
        public IList<ClothingSize> ListOfClothingSize { get; set; } = new List<ClothingSize>();

        public string ClothingTypeError { get; set; }

        public string ClothingColorError { get; set; }

        public string ClothingSizeError { get; set; }

        public string SuccessMessage { get; set; }






        //Add a readonly variable with the same name as your DbContext class previously created
        private readonly MyApplicationDbContext _myApplicationDbContext;
        
        
        //The following code injects out database context into our razor page model. 
        public AdminModel(MyApplicationDbContext myApplicationDbContext)
        {
            _myApplicationDbContext = myApplicationDbContext;
        }


        public IActionResult OnGet()
        {
            //OnGet method is executed prior to the page being displayed to the user

            //Populate dropdown list with all possible chair types from out database

            ListOfClothingType = new SelectList(items: _myApplicationDbContext.ClothingType, "TypeID", "ClothingTypeName");

            ListOfClothingColor = new SelectList(items: _myApplicationDbContext.ClothingColor, "ColorID", "ColorName");


            //Populate radiobuttons with all clothing sizes from database
            ListOfClothingSize = _myApplicationDbContext.ClothingSize.ToList();


            return Page();
        }

       
        public  IActionResult OnPostClear()
        {
            

            
            ProductName = string.Empty;
            ProductDesc = string.Empty;
            ClothingPrice = 0;
            ImagePath = string.Empty;
            SizeID = 0;
            TypeID = 0;
            ColorID = 0;
            

            ModelState.Clear();


            ListOfClothingType = new SelectList(_myApplicationDbContext.ClothingType, "TypeID", "ClothingTypeName");
            ListOfClothingColor = new SelectList(_myApplicationDbContext.ClothingColor, "ColorID", "ColorName");
            ListOfClothingSize = _myApplicationDbContext.ClothingSize.ToList();

            ModelState.Clear();

            return Page();

            
        }

        public async  Task<IActionResult> OnPostSave()
        {
            


            ListOfClothingType = new SelectList(_myApplicationDbContext.ClothingType, "TypeID", "ClothingTypeName");
            ListOfClothingColor = new SelectList(_myApplicationDbContext.ClothingColor, "ColorID", "ColorName");
            ListOfClothingSize = _myApplicationDbContext.ClothingSize.ToList();



            bool HaveError = false;

            if (string.IsNullOrWhiteSpace(ProductName))
            {
                HaveError = true;
                ClothingTypeError = "Please Select a Clothing Type";
            }

            if (string.IsNullOrWhiteSpace(ImagePath))
            {
                HaveError = true;
                ClothingTypeError = "Please Select a Clothing Type";
            }


            if (TypeID == 0)
            {
                HaveError = true;
                ClothingTypeError = "Please Select a Clothing Type";
            }

            if (SizeID == 0)
            {
                HaveError = true;
                ClothingSizeError = "Please Select a Clothing Size";
            }

            if (ColorID == 0)
            {
                HaveError = true;
                ClothingColorError = "Please Select a Clothing Color";
            }

            if (HaveError)
            {
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var newProduct = new Product
            {
                ProductName = ProductName,
                ProductDesc = ProductDesc,
                ClothingPrice = ClothingPrice,
                ImagePath = ImagePath,
                SizeID = SizeID,
                TypeID = TypeID,
                ColorID = ColorID
            };


            _myApplicationDbContext.Product.Add(NewProduct);

            await _myApplicationDbContext.SaveChangesAsync();


            SuccessMessage = "Product Successfully Added.";

            return Page();
        }




    }
}
