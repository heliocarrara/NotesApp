using FluentValidation;

namespace NotesApp.Application.DTOs;

public class NoteValidator : AbstractValidator<NoteDto>
{
    public NoteValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Note text is required.")
            .MaximumLength(500).WithMessage("Note text must be at most 500 characters.");
    }
}
