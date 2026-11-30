using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateCallerDetailsCommand : ICommand
    {
        public CallerDetails CallerDetails { get; }
        public UpdateCallerDetailsCommand(CallerDetails callerDetails) => CallerDetails = callerDetails;
    }
}


