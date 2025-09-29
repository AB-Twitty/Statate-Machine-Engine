using API.Models;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Imp.Handlers;
using Twitty.StateMachine.Imp.Handlers.Common;
using Twitty.StateMachine.Models.Builders;
using Twitty.StateMachine.Registrar;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Configuration.AddJsonFile("StateMachines_schemas/order_state_machine.json", optional: false, reloadOnChange: true);
builder.Configuration.AddJsonFile("StateMachines_schemas/payment_state_machine.json", optional: false, reloadOnChange: true);


builder.Services.AddBasedStateMachineServices();

builder.Services.AddTransitionWithRequestHandler<PendingToProcessingHandler, MyRequest>(
    opts =>
    {
        opts.RequestFactory = ctx => (MyRequest)ctx.Requests["pendingReq"];
    }
);

builder.Services.AddTransitionHandler<PaymentHandler, Payment>("payhandle");


builder.Services.AddTransitionWithRequestHandler<SendEmailHandler<IStateful>, IStateful, EmailRequest>(
    options => options.RequestFactory = ctx => new EmailRequest { From = "admin@company.com", To = "user@company.com", Subject = "Welcome", Body = "Hello!" },
    handlerKey: "SendWelcomeEmail"
);

builder.Services.AddTransitionWithRequestHandler<SendEmailHandler<IStateful>, IStateful, EmailRequest>(
    opts =>
    {
        opts.RequestFactory = ctx => new EmailRequest
        {
            From = "admin@company.com",
            To = ctx.Aggregate is Order user ? user.ShippingArea : "default@company.com",
            Subject = "Dynamic Subject",
            Body = "Dynamic Body"
        };
    },
    handlerKey: "SendDynamicEmail"
);

builder.Services.AddTransitionWithRequestHandler<SendEmailHandler<Payment>, Payment, EmailRequest>(
    opts =>
    {
        opts.RequestFactory = ctx => new EmailRequest
        {
            From = "pay@company.com",
            To = ctx.Aggregate.CustomerName,
            Subject = "Dynamic Subject",
            Body = "Dynamic Body"
        };
    },
    handlerKey: "SendDynamicEmail"
);

builder.Services.AddTransitionHandler<StateLogHandler>("LoggingHandler");


builder.Services.AddStateMachine<Order>(
    opts =>
    {
        opts.BuilderModel = new StateMachineFromConfigurationBuilderModel
        {
            SectionName = "OrderStateMachine"
        };
    }
);

builder.Services.AddStateMachine<Payment>(
    opts =>
    {
        opts.BuilderModel = new StateMachineFromConfigurationBuilderModel
        {
            SectionName = "PaymentStateMachine"
        };
    }
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
