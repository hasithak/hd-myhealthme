using System;
using HdMyHealthMe.Application.Common.Interfaces;

namespace HdMyHealthMe.Infrastructure.Services;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
}
