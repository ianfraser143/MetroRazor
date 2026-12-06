using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateDispatchCommand : ICommand
    {
        public Dispatch Dispatch { get; }
        public CreateDispatchCommand(Dispatch dispatch) => Dispatch = dispatch;
    }
}
