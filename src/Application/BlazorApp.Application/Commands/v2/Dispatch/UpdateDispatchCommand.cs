using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateDispatchCommand : ICommand
    {
        public Dispatch Dispatch { get; }
        public UpdateDispatchCommand(Dispatch dispatch) => Dispatch = dispatch;
    }
}
