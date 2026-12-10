using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Quartz;

namespace Application.Background;

public class SenderEmail(
    DataBase database,
    IEmailSender emailSender) : IJob
{
    private readonly DataBase data = database;
    private readonly IEmailSender email = emailSender;
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        var users = await data.Users
            .Where(u => u.Email != null)
            .ToListAsync(cancellationToken);

        foreach (var user in users)
        {
            await emailSender.SendEmailAsync(
                user.Email!,
                "Yalla - Эълонҳои нав!",
                $"Салом {user.UserName}! Ба Yalla ташриф биёред. Эълонҳои нав интизори шумоянд. Мол ё хизматрасонии худро ҷойгир кунед ва хариду фурӯшро осон намоед!"
            );
        }
    }
}