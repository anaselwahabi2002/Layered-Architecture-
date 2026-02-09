using MediatR;

namespace LayeredArchitecture.Application.Commands
{
    public class DeleteGradeCommand : IRequest<bool>
    {
        public int GradeId { get; set; }
    }
}