using DelegateTask.Models;
using DelegateTask.Services;

CategoryService categoryService = new CategoryService();
ProductService productService = new ProductService();

categoryService.Add(new Category { Id = 1, Name = "Food" });
categoryService.Add(new Category { Id = 2, Name = "Drink" });

productService.Add(new Product { Id = 1, Name = "Cola", Color = "Black" });
productService.Add(new Product { Id = 2, Name = "Milk", Color = "White" });
productService.Add(new Product { Id = 3, Name = "Apple", Color = "Red" });

var found = productService.Search("White");


Console.WriteLine(found[0].Name);

