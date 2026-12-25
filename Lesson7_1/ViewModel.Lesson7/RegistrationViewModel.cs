using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ViewModel.Lesson7;

public partial class RegistrationViewModel : ObservableValidator
{
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Имя обязательно")]
    [MinLength(2, ErrorMessage = "Имя должно быть не короче 2 символов")]
    [CustomValidation(typeof(RegistrationViewModel), nameof(ValidateUsername))]
    private string _name = "";

    // Кастомный метод валидации
    public static ValidationResult ValidateUsername(string? value, ValidationContext context)
    {
        // Пример бизнес-правила: имя не должно содержать цифры
        if (value != null && value.Any(char.IsDigit))
        {
            return new ValidationResult("Имя не должно содержать цифры");
        }

        return ValidationResult.Success!;
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Email обязателен")]
    private string _email = "";

    [ObservableProperty]
    private string _statusMessage = "";

    [RelayCommand]
    private void Submit()
    {
        // Перепроверяем ВСЕ свойства (не только изменённые)
        ValidateAllProperties();

        if (HasErrors)
        {
            StatusMessage = "Форма содержит ошибки. Исправьте и попробуйте снова.";
            return;
        }

        StatusMessage = $"Данные приняты: {Name}, {Email}";
    }
}