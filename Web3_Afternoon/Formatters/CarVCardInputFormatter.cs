using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Text;
using Web3_Afternoon.Dtos;

namespace Web3_Afternoon.Formatters
{
    public class CarVCardInputFormatter : TextInputFormatter
    {
        public CarVCardInputFormatter()
        {
            SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/vcard"));

            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);
        }

        protected override bool CanReadType(Type? type)
        {
            if (typeof(CarAddDto).IsAssignableFrom(type))
                return true;

            return false;
        }

        public override async Task<InputFormatterResult> ReadRequestBodyAsync(
            InputFormatterContext context,
            Encoding encoding)
        {
            var request = context.HttpContext.Request;

            using var reader = new StreamReader(
                request.Body,
                encoding);

            var content = await reader.ReadToEndAsync();

            var lines = content
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            var dto = new CarAddDto();

            foreach (var line in lines)
            {
                if (line.StartsWith("MV:"))
                {
                    var value = line.Substring(3);

                    var parts = value.Split(" - ");

                    dto.Model = parts[0];

                    if (parts.Length > 1)
                        dto.Vendor = parts[1];
                }

                if (line.StartsWith("NOTE:Year ="))
                {
                    dto.Year = int.Parse(
                        line.Replace("NOTE:Year =", "").Trim());
                }

                if (line.StartsWith("NOTE:Engine ="))
                {
                    dto.Engine = double.Parse(
                        line.Replace("NOTE:Engine =", "").Trim());
                }
            }

            return await InputFormatterResult.SuccessAsync(dto);
        }
    }
}

