using FluentValidation;
using MiniStore.Api.DTOs;

namespace MiniStore.Api.Validators;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("اسم المنتج مطلوب")
            .MaximumLength(150).WithMessage("اسم المنتج لا يتجاوز 150 حرفاً");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("سعر المنتج يجب أن يكون أكبر من صفر");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("كمية المخزون لا يمكن أن تكون بالسالب");

        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("رابط صورة المنتج مطلوب");
    }
}