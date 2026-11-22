using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateNimscategorysCommand : ICommand
    {
        public Nimscategorys Nimscategories { get; }
        public UpdateNimscategorysCommand(Nimscategorys nimscategories) => Nimscategories = nimscategories;
    }
}



