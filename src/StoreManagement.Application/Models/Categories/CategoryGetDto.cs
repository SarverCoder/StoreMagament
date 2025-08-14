using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagement.Application.Models.Categories;

public class CategoryGetDto
{
    public long CategoryId { get; set; }
    public List<CategoryGetTranslationDto> Translations { get; set; } 
}
public class CategoryGetTranslationDto
{
    public long Id { get; set; }
    public string Language { get; set; }
    public string CategoryName { get; set; }
}
