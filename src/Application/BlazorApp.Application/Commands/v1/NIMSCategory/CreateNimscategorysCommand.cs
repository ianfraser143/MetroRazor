using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateNimscategorysCommand : ICommand
    {
        public Nimscategorys Nimscategories { get; }
        public CreateNimscategorysCommand(Nimscategorys nimscategories) => Nimscategories = nimscategories;
    }
}



