using Application.ViewModels;
using Application.Dtos;
using Application.Repositories;
using Application.Enums;

namespace Application.Services
{
    public class ProductService
    {
    
    public void Add(ProductDto dto)//dto - data transfer objet
        {

            switch (dto.Type)
            {
                case (int)ProductType.FRUITS:
                    ProductRepository.Instance.ProductList.Fruits.Add(dto);
                    break;
                
                case (int)ProductType.VEGETABLES:
                    ProductRepository.Instance.ProductList.Vegetables.Add(dto);
                    break;
                
                case (int)ProductType.DAIRY_PRODUCTS:
                    ProductRepository.Instance.ProductList.DairyProducts.Add(dto);
                    break;

                default:
                   ProductRepository.Instance.ProductList.Fruits.Add(dto);
                    break;
            }
        }

        public ProductListDto GetAll()//dto - data transfer objet
        {
            return ProductRepository.Instance.ProductList;
        }
    }
}
