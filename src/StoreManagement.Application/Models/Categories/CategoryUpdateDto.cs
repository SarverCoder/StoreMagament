using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagement.Application.Models.Categories;

public class CategoryUpdateDto
{
    public List<CategoryUpdateTranslationDto> Translations { get; set; }
}
public class CategoryUpdateTranslationDto
{
    public string Language { get; set; }
    public string CategoryName { get; set; }
}
