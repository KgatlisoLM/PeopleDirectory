namespace PeopleDirectory.Services
{
    public interface IEmailService
    {
        Task SendRecordChangedEmailAsync(string subject, string body);
    }
}
