using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.ViewModels
{
    public class NewProductViewModel
    {

        [Required(ErrorMessage ="Deberias entrar el nombre del producto")]
        public required string Name { get; set; }

        public string? Description { get; set; }  //nullable

        [Required(ErrorMessage = "Deberias entrar el precio del producto")]
        public required double Price { get; set; }

        [Required(ErrorMessage = "Deberias entrar el tipo del producto")]
        public required int Type { get; set; }

    }
}
