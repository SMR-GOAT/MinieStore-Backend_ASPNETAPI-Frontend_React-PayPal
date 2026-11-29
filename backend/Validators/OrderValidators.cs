using FluentValidation;
using MiniStore.Api.DTOs;

namespace MiniStore.Api.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequestDto>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("يجب أن يحتوي الطلب على منتج واحد على الأقل");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .GreaterThan(0).WithMessage("معرف المنتج غير صحيح");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("يجب أن تكون الكمية أكبر من صفر");
        });
    }
}