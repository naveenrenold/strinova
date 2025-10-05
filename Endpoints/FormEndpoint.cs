using Strinova.DataLayer.Interface;
using Strinova.Model;
using Strinova.Validator.Model;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Strinova.Endpoints
{
    public static class FormEndpoint
    {
        public static void AddFormEndpoints(this WebApplication app)
        {
            app.MapGet("/form", GetForm).DisableAntiforgery();
            app.MapPost("/dps", GetDps).DisableAntiforgery();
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
        public static IResult GetDps([FromBody] DspRequest[] request, [FromQuery] double stringifiedMultiplier)
        {
            if (request == null || request.Length == 0)
            {
                return Results.BadRequest();
            }
            var stringBuilder = new StringBuilder();
            foreach (var agentDetail in request)
            {
                var dps = new DPS(agentDetail.Damage, agentDetail.ROF, stringifiedMultiplier);
                stringBuilder = stringBuilder.Append(agentDetail.Agent + ":\n" + dps.ToString() + "\n");
            }
            using (var fileReader = new StreamWriter("output.txt"))
            {
                fileReader.Write(stringBuilder.ToString());
            }
            return Results.Ok(stringBuilder.ToString());
        }
    }
}
