using Finrix.Common.Definitions.Finance.DTO;
using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.Abstract
{
    public interface IMessagingClient: IInitializable
    {
        Task InitializeConnection();
        Task InvokeAsync(string MethodName, object Args);
        Task InvokeAsync(string MethodName, object Args1, object Args2);
        Task InvokeAsync(string MethodName, object Args1, object Args2, object Args3);
        Task UpdateWebDataTable(WebDataTableDto table);
        void printName(string name);
        Task ResetConnection();
        Task SendWarningAsync(string Title, string Text);
        Task SendNotificationAsync(string Title, string Text);
        Task SendErrorAsync(string Title, string Text);
        Task SendMessageToUser(string connectionId, string message);
        Task SendMessageToGroup(SignalRClientGroups clientGroup, string message);
        Task SendMessageToGroups(SignalRClientGroups[] clientGroups, string message);
        Task PlaySoundAsync(string path);
        Task PlayToneAsync(string whatever = "C4", string type = "sine", decimal duration = 1.3m);
        Task JoinGroup(SignalRClientGroups groupName);
        //void Send(string message);
        Task UpdateConnectionIdOnServer(string oldConnId, string newConnId);
        Task SendClientName();
        //HubConnectionState GetConnectionState();
        Task CheckConnection();
        void Subscribe<T>(string methodName, Action<T> action);
        //void Subscribe(string methodName, Action<string, List<string>> action);
        Task UpdateSimpleCounterAsync(string counterId, string counterValue, string className);
        Task AddRowsToTop(WebDataTableDto table);
        Task AddRowToTopAndRemoveFromBottom(WebDataTableDto table, int rowLimit = 50);
        Task AddRowsToBottom(WebDataTableDto table);
        void Subscribe(string methodName, object instance, Action<string, List<string>> action2Param = null, Action<List<DatabaseUpdateDto>> action1Param = null);
        Task<bool> IsConnected();
    }
}