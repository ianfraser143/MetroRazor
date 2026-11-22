using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateNimscategorysCommand : ICommand
    {
        public Nimscategorys Nimscategories { get; }
        public CreateNimscategorysCommand(Nimscategorys nimscategories) => Nimscategories = nimscategories;
    }
}



