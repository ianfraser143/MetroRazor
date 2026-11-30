using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateCallerDetailsCommand : ICommand
    {
        public CallerDetails CallerDetails { get; }
        public CreateCallerDetailsCommand(CallerDetails callerDetails) => CallerDetails = callerDetails;
    }
}


