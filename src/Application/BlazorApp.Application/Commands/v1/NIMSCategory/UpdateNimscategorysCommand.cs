using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateNimscategorysCommand : ICommand
    {
        public Nimscategorys Nimscategories { get; }
        public UpdateNimscategorysCommand(Nimscategorys nimscategories) => Nimscategories = nimscategories;
    }
}



