using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Application.Features.ShoppingCart.Commands
{
    public class AddItemToCartCommandValidator : AbstractValidator<AddItemToCartCommand>
    {
        public AddItemToCartCommandValidator()
        {
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0 !")
                .LessThanOrEqualTo(10)
                .WithMessage("Quantity can not be greater than 10 !");

            RuleFor(x => x)
                .Must(c => c.UserId.HasValue || c.GuestId.HasValue)
                .WithMessage("You should enter UserId or GuestId !");

            RuleFor(x => x.MenuItemId)
                .NotEmpty()
                .WithMessage("Menu item id can not be empty !");
        }
    }
}
