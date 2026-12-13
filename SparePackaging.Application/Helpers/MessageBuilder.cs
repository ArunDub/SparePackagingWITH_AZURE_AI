//using Microsoft.AspNetCore.Http;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace SparePackaging.Application.Helpers
//{
    //public static class MessageBuilder
    //{
    //    public static string BuildExceptionMessage(HttpContext context, Exception ex)
    //    {
    //        var msgBuilder = new StringBuilder();
    //        msgBuilder.AppendLine($"<h1>Message:{ex.Message}</h1>");
    //        msgBuilder.AppendLine(context.User.Identity.IsAuthenticated==true
    //       ? $"Source:{ex.Source} User:{context.User.Identity.Name}<h1/>"
    //       : $"source{ex.Source}<h1/>");
    //        msgBuilder.AppendLine($"Request Path:{context.Request.Path}<h1/>");
    //        msgBuilder.AppendLine($"QueryString:{context.Request.QueryString}<h1/>");
    //        if (ex.StackTrace != null)
    //        {
    //            msgBuilder.AppendLine($"StackTrace:{ex.StackTrace.Replace(Environment.NewLine, "<br/>")}<hr/>");
    //        }
    //        if (ex.InnerException != null)
    //        {
    //            msgBuilder.AppendLine($"Inner Exception<hr/>:{ex.InnerException?.Message.Replace(Environment.NewLine, "<br/>")}");
    //        }
    //        if (context.Request.HasFormContentType && context.Request.Form != null && context.Request.Form.Count > 0)
    //        {
    //            msgBuilder.Append("<table border=\"1\"><tr><td></td></tr>)");
    //        }
    //        return msgBuilder.ToString();
    //    }

    using Microsoft.AspNetCore.Http;
    using System;
    using System.Text;
    using System.Text.Encodings.Web;

    namespace SparePackaging.WebAPI.Helpers
    {
        public static class MessageBuilder
        {
            public static string BuildExceptionMessage(HttpContext context, Exception ex)
            {
                var msgBuilder = new StringBuilder();

                var identity = context.User.Identity;

                // Exception Message
                msgBuilder.AppendLine($"<h1>Message: {Encode(ex.Message)}</h1>");

                // Source and User Information
                msgBuilder.AppendLine(identity?.IsAuthenticated == true ? $"<p>Source: {Encode(ex.Source)} " +$"User: {Encode(identity.Name)}</p>": $"<p>Source: {Encode(ex.Source)}</p>");

                // Request Path
                msgBuilder.AppendLine($"<p>Request Path: " + $"{Encode(context.Request.Path.Value)}</p>");

                // Request Method
                msgBuilder.AppendLine( $"<p>Request Method: " + $"{Encode(context.Request.Method)}</p>");

                // Trace Identifier
                msgBuilder.AppendLine($"<p>TraceId: " +$"{Encode(context.TraceIdentifier)}</p>");

                // Exception Date and Time
                msgBuilder.AppendLine($"<p>DateTime UTC: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}</p>");

                // Stack Trace
                if (!string.IsNullOrWhiteSpace(ex.StackTrace))
                {
                    msgBuilder.AppendLine($"<h3>Stack Trace</h3>" + $"<pre>{Encode(ex.StackTrace)}</pre><hr/>");
                }

                // Inner Exception
                if (ex.InnerException != null)
                {
                    msgBuilder.AppendLine($"<h3>Inner Exception</h3>" +$"<pre>{Encode(ex.InnerException.ToString())}</pre><hr/>");
                }

                return msgBuilder.ToString();
            }

            private static string Encode(string? value)
            {
                return HtmlEncoder.Default.Encode(value ?? string.Empty);
            }
        }
    }



