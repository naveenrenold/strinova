using Strinova.DataLayer.Interface;
using Strinova.Model;
using Strinova.Validator.Model;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Strinova.Endpoints
{
    public static class FormEndpoint
    {
        public static void AddFormEndpoints(this WebApplication app)
        {
            app.MapGet("/form", GetForm).DisableAntiforgery();
            app.MapGet("/ttk", GetTTK).DisableAntiforgery();
        }
        public static async Task<IResult> GetForm(IFormDL formDL, [AsParameters] QueryFilter<FormResponse> filter)
        {
            var validationError = filter.Validate(typeof(FormResponse));
            if (validationError != null && validationError.Any())
            {
                return Results.BadRequest(validationError);
            }
            var response = await formDL.GetForm(filter);
            return Results.Ok(response);
        }

        public static string ValidatePostForm(Form? form, IFormFileCollection? attachments, IValidator<IFormFile> attachmentValidator)
        {
            if (form == null)
            {
                return "Form data is null";
            }
            var formValidator = new FormValidator();
            var error = formValidator.Validate(form).ToString().Split("\n")[0];
            if (error != "")
            {
                return error;
            }
            return string.Empty;
        }
        public static string GetTTK([AsParameters] Damage damage, [FromQuery] int rof, [FromQuery] string AgentName)
        {
            var timeToKill = new TimeToKill(damage, rof);
            return AgentName + ":\n" + timeToKill.ToString();

        }
    }
}
