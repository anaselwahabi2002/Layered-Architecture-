using LayeredArchitecture.Application.ViewModels.Read;
using MediatR;

namespace LayeredArchitecture.Application.Commands.Update.Grade
{
    public class UpdateGradeCommand : IRequest<GradeVM>
    {
        public int GradeId { get; set; }
        public string GradeName { get; set; }
    }
}
    