using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagement.Application.Models.Categories;

public class CategoryCreateDto
{
    public List<CategoryCreateTranslationDto> Translations { get; set; } 
}
public class CategoryCreateTranslationDto
{

    public string Language { get; set; }

    public string CategoryName { get; set; }
}
