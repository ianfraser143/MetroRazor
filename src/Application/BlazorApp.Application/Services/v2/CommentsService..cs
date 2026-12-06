#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2
{
    public class CommentsService : ICommentsService
    {
        private readonly IApplicationDbContext _context;

        public CommentsService(IApplicationDbContext context)
        {
            _context = context;
        }

        public List<Comments> Get()
        {
            return _context.Comments.Find(FilterDefinition<Comments>.Empty).ToList();
        }

        public Comments? Get(string id)
        {
            return _context.Comments.Find(x => x.Id == id).FirstOrDefault();
        }

        public Comments Create(Comments comments)
        {
            _context.Comments.InsertOne(comments);
            return comments;
        }

        public void Update(string id, Comments updatedComments)
        {
            _context.Comments.ReplaceOne(x => x.Id == id, updatedComments);
        }

        public void Delete(Comments commentsForDeletion)
        {
            if (commentsForDeletion.Id != null)
            {
                Delete(commentsForDeletion.Id);
            }
        }

        public void Delete(string id)
        {
            _context.Comments.DeleteOne(x => x.Id == id);
        }
    }
}