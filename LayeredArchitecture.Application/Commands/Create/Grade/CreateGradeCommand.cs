using MediatR;
using LayeredArchitecture.Application.ViewModels.Read;

namespace LayeredArchitecture.Application.Commands.Grade
{
    public class CreateGradeCommand : IRequest<GradeVM>
    {
        public string GradeName { get; set; }
    }
}
