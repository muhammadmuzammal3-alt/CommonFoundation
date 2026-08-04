using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Services.AllMessages
{
    public interface IInCommingMessagesService
    {
        Shared.Models.PagedResult<InCommingMessagesModel> GetAll(QueryStringParams queryStringParams);

        List<MessageCommentModel> GetComments(long incommingMessageId);

        MessageCommentAddModel PostComments(MessageCommentAddModel model);
    }
}
